using Microsoft.ML;
using Microsoft.ML.Vision;
using YMH219_ImageClassifier.Models;

namespace YMH219_ImageClassifier.Services;

/// <summary>
/// Trains an ML.NET image classification model using transfer learning
/// from a folder-per-category dataset (<c>datasetFolder/&lt;CategoryName&gt;/*</c>).
/// </summary>
public sealed class ModelTrainerService
{
    private static readonly HashSet<string> SupportedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".bmp"
    };

    /// <summary>
    /// Trains an image classification model and saves it to <paramref name="outputModelPath"/>.
    /// </summary>
    /// <param name="datasetFolder">Root folder containing one subfolder per category.</param>
    /// <param name="outputModelPath">Destination .zip model path. Defaults to <c>Models/imageModel.zip</c>.</param>
    /// <param name="architecture">Pre-trained transfer-learning backbone (MobilenetV2 or ResnetV250).</param>
    /// <param name="progress">Optional progress reporter for status updates.</param>
    /// <returns>The full path to the saved model file.</returns>
    public string TrainAndSaveModel(
        string datasetFolder,
        string? outputModelPath = null,
        ImageClassificationTrainer.Architecture architecture = ImageClassificationTrainer.Architecture.MobilenetV2,
        IProgress<string>? progress = null)
    {
        if (string.IsNullOrWhiteSpace(datasetFolder))
        {
            throw new ArgumentException("Dataset folder path cannot be null or empty.", nameof(datasetFolder));
        }

        string fullDatasetPath = Path.GetFullPath(datasetFolder);
        if (!Directory.Exists(fullDatasetPath))
        {
            throw new DirectoryNotFoundException($"Dataset folder not found: '{fullDatasetPath}'.");
        }

        List<ImageData> images = LoadDatasetImages(fullDatasetPath, out int categoryCount);
        progress?.Report($"Found {images.Count} images across {categoryCount} categories.");

        string targetModelPath = string.IsNullOrWhiteSpace(outputModelPath)
            ? ImageClassifierService.DefaultModelRelativePath
            : outputModelPath;

        string fullModelPath = Path.IsPathRooted(targetModelPath)
            ? Path.GetFullPath(targetModelPath)
            : Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, targetModelPath));

        string? modelDirectory = Path.GetDirectoryName(fullModelPath);
        if (!string.IsNullOrEmpty(modelDirectory))
        {
            Directory.CreateDirectory(modelDirectory);
        }

        var mlContext = new MLContext(seed: 1);

        progress?.Report("Loading and shuffling dataset...");
        IDataView fullData = mlContext.Data.LoadFromEnumerable(images);
        IDataView shuffledData = mlContext.Data.ShuffleRows(fullData, seed: 1);

        // Pre-map string labels to keys and load raw image bytes for ImageClassificationTrainer.
        var preprocessingPipeline = mlContext.Transforms.Conversion.MapValueToKey(
                outputColumnName: "LabelAsKey",
                inputColumnName: nameof(ImageData.Label))
            .Append(mlContext.Transforms.LoadRawImageBytes(
                outputColumnName: "Image",
                imageFolder: fullDatasetPath,
                inputColumnName: nameof(ImageData.ImagePath)));

        ITransformer preprocessingTransformer = preprocessingPipeline.Fit(shuffledData);
        IDataView preprocessedData = preprocessingTransformer.Transform(shuffledData);

        var trainTestSplit = mlContext.Data.TrainTestSplit(preprocessedData, testFraction: 0.2, seed: 1);

        var classifierOptions = new ImageClassificationTrainer.Options
        {
            FeatureColumnName = "Image",
            LabelColumnName = "LabelAsKey",
            Arch = architecture,
            Epoch = 20,
            BatchSize = 10,
            LearningRate = 0.01f,
            ValidationSet = trainTestSplit.TestSet,
            MetricsCallback = metrics =>
            {
                if (metrics.Train is not null)
                {
                    progress?.Report(
                        $"Epoch {metrics.Train.Epoch}: Accuracy={metrics.Train.Accuracy:P1}, CrossEntropy={metrics.Train.CrossEntropy:F4}");
                }
            }
        };

        var trainingPipeline = mlContext.MulticlassClassification.Trainers
            .ImageClassification(classifierOptions)
            .Append(mlContext.Transforms.Conversion.MapKeyToValue(
                outputColumnName: "PredictedLabel",
                inputColumnName: "PredictedLabel"));

        progress?.Report($"Training model using {architecture}...");
        ITransformer trainedModel = trainingPipeline.Fit(trainTestSplit.TrainSet);

        progress?.Report("Evaluating model on validation split...");
        IDataView predictions = trainedModel.Transform(trainTestSplit.TestSet);
        var metrics = mlContext.MulticlassClassification.Evaluate(predictions, labelColumnName: "LabelAsKey");
        progress?.Report($"Validation MicroAccuracy={metrics.MicroAccuracy:P2}, MacroAccuracy={metrics.MacroAccuracy:P2}");

        // Compose full inference pipeline so callers can pass ImageData.ImagePath directly.
        ITransformer fullInferencePipeline = preprocessingTransformer.Append(trainedModel);

        progress?.Report($"Saving model to '{fullModelPath}'...");
        mlContext.Model.Save(fullInferencePipeline, shuffledData.Schema, fullModelPath);
        progress?.Report("Model training complete.");

        return fullModelPath;
    }

    private static List<ImageData> LoadDatasetImages(string datasetFolder, out int categoryCount)
    {
        string[] categoryDirs = Directory
            .GetDirectories(datasetFolder, "*", SearchOption.TopDirectoryOnly)
            .OrderBy(d => d, StringComparer.OrdinalIgnoreCase)
            .ToArray();

        var images = new List<ImageData>();
        int nonEmptyCategories = 0;

        foreach (string categoryDir in categoryDirs)
        {
            string categoryName = Path.GetFileName(categoryDir);
            string[] files = Directory
                .EnumerateFiles(categoryDir, "*.*", SearchOption.TopDirectoryOnly)
                .Where(f => SupportedExtensions.Contains(Path.GetExtension(f)))
                .ToArray();

            if (files.Length == 0)
            {
                continue;
            }

            nonEmptyCategories++;
            foreach (string file in files)
            {
                images.Add(new ImageData
                {
                    ImagePath = file,
                    Label = categoryName
                });
            }
        }

        if (nonEmptyCategories < 2)
        {
            throw new InvalidOperationException(
                $"At least 2 non-empty category folders are required in '{datasetFolder}', but found {nonEmptyCategories}.");
        }

        categoryCount = nonEmptyCategories;
        return images;
    }
}
