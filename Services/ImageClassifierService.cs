using System.Drawing;
using Microsoft.ML;
using Microsoft.ML.Data;
using YMH219_ImageClassifier.Models;

namespace YMH219_ImageClassifier.Services;

/// <summary>
/// ML.NET-backed image classification service supporting lazy/explicit model loading,
/// single-image prediction, and batch folder prediction.
/// </summary>
public sealed class ImageClassifierService : IImageClassifierService, IDisposable
{
    public const string DefaultModelRelativePath = @"Models\imageModel.zip";

    private static readonly HashSet<string> SupportedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".bmp"
    };

    private readonly MLContext _mlContext;
    private readonly string _defaultModelPath;
    private readonly object _syncLock = new();

    private ITransformer? _trainedModel;
    private PredictionEngine<ImageData, ModelOutput>? _predictionEngine;
    private string[] _classLabels = Array.Empty<string>();
    private string? _loadedModelPath;

    public ImageClassifierService(string? defaultModelPath = null)
    {
        _mlContext = new MLContext(seed: 1);
        _defaultModelPath = string.IsNullOrWhiteSpace(defaultModelPath)
            ? DefaultModelRelativePath
            : defaultModelPath;
    }

    /// <inheritdoc />
    public void LoadModel(string? modelPath = null)
    {
        string resolvedPath = ResolvePath(string.IsNullOrWhiteSpace(modelPath) ? _defaultModelPath : modelPath);

        if (!File.Exists(resolvedPath))
        {
            throw new FileNotFoundException(
                $"Trained ML.NET model file was not found at '{resolvedPath}'. Train or provide a valid .zip model first.",
                resolvedPath);
        }

        lock (_syncLock)
        {
            _predictionEngine?.Dispose();
            _predictionEngine = null;
            _trainedModel = null;
            _classLabels = Array.Empty<string>();

            try
            {
                using FileStream stream = File.OpenRead(resolvedPath);
                _trainedModel = _mlContext.Model.Load(stream, out _);
                _predictionEngine = _mlContext.Model.CreatePredictionEngine<ImageData, ModelOutput>(_trainedModel);
                _classLabels = ExtractClassLabels(_predictionEngine.OutputSchema);
                _loadedModelPath = resolvedPath;
            }
            catch (Exception ex) when (ex is not FileNotFoundException)
            {
                throw new InvalidDataException($"Failed to load ML.NET model from '{resolvedPath}': {ex.Message}", ex);
            }
        }
    }

    /// <inheritdoc />
    public PredictionResult PredictSingle(string imagePath)
    {
        if (string.IsNullOrWhiteSpace(imagePath))
        {
            throw new ArgumentException("Image path cannot be null or empty.", nameof(imagePath));
        }

        string fullImagePath = Path.GetFullPath(imagePath);
        ValidateImageFile(fullImagePath);
        EnsureModelLoaded();

        ModelOutput output;
        lock (_syncLock)
        {
            if (_predictionEngine is null)
            {
                throw new InvalidOperationException("Prediction engine is not initialized.");
            }

            try
            {
                output = _predictionEngine.Predict(new ImageData { ImagePath = fullImagePath });
            }
            catch (Exception ex)
            {
                throw new InvalidDataException($"Unable to classify image '{fullImagePath}': {ex.Message}", ex);
            }
        }

        Dictionary<string, float> allScores = MapScores(output.Score);
        float topConfidence = output.Score.Length > 0 ? output.Score.Max() : 0f;

        if (!string.IsNullOrEmpty(output.PredictedLabel) &&
            allScores.TryGetValue(output.PredictedLabel, out float labelScore))
        {
            topConfidence = labelScore;
        }

        return new PredictionResult
        {
            ImagePath = fullImagePath,
            PredictedLabel = output.PredictedLabel ?? string.Empty,
            Confidence = topConfidence,
            AllClassScores = allScores
        };
    }

    /// <inheritdoc />
    public IReadOnlyList<PredictionResult> PredictFolder(string folderPath)
    {
        if (string.IsNullOrWhiteSpace(folderPath))
        {
            throw new ArgumentException("Folder path cannot be null or empty.", nameof(folderPath));
        }

        string fullFolderPath = Path.GetFullPath(folderPath);
        if (!Directory.Exists(fullFolderPath))
        {
            throw new DirectoryNotFoundException($"Image folder not found: '{fullFolderPath}'.");
        }

        EnsureModelLoaded();

        string[] imageFiles = Directory
            .EnumerateFiles(fullFolderPath, "*.*", SearchOption.TopDirectoryOnly)
            .Where(file => SupportedExtensions.Contains(Path.GetExtension(file)))
            .OrderBy(file => file, StringComparer.OrdinalIgnoreCase)
            .ToArray();

        if (imageFiles.Length == 0)
        {
            throw new InvalidDataException(
                $"No supported image files ({string.Join(", ", SupportedExtensions)}) were found in '{fullFolderPath}'.");
        }

        var results = new List<PredictionResult>(imageFiles.Length);
        foreach (string file in imageFiles)
        {
            results.Add(PredictSingle(file));
        }

        return results;
    }

    private void EnsureModelLoaded()
    {
        if (_predictionEngine is null || string.IsNullOrEmpty(_loadedModelPath))
        {
            LoadModel(_defaultModelPath);
        }
    }

    private static string ResolvePath(string path)
    {
        return Path.IsPathRooted(path)
            ? Path.GetFullPath(path)
            : Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, path));
    }

    private static void ValidateImageFile(string fullImagePath)
    {
        if (!File.Exists(fullImagePath))
        {
            throw new FileNotFoundException($"Image file not found: '{fullImagePath}'.", fullImagePath);
        }

        string extension = Path.GetExtension(fullImagePath);
        if (!SupportedExtensions.Contains(extension))
        {
            throw new NotSupportedException(
                $"Unsupported image format '{extension}'. Supported formats: {string.Join(", ", SupportedExtensions)}.");
        }

        var fileInfo = new FileInfo(fullImagePath);
        if (fileInfo.Length == 0)
        {
            throw new InvalidDataException($"Image file '{fullImagePath}' is empty (0 bytes).");
        }

        try
        {
            using var image = Image.FromFile(fullImagePath);
            if (image.Width <= 0 || image.Height <= 0)
            {
                throw new InvalidDataException($"Image '{fullImagePath}' has invalid dimensions.");
            }
        }
        catch (Exception ex) when (ex is not InvalidDataException)
        {
            throw new InvalidDataException($"Image file '{fullImagePath}' is unreadable or corrupted.", ex);
        }
    }

    private Dictionary<string, float> MapScores(float[]? scores)
    {
        var result = new Dictionary<string, float>(StringComparer.OrdinalIgnoreCase);
        if (scores is null || scores.Length == 0)
        {
            return result;
        }

        for (int i = 0; i < scores.Length; i++)
        {
            string label = i < _classLabels.Length && !string.IsNullOrWhiteSpace(_classLabels[i])
                ? _classLabels[i]
                : $"Class_{i}";
            result[label] = scores[i];
        }

        return result;
    }

    private static string[] ExtractClassLabels(DataViewSchema schema)
    {
        DataViewSchema.Column? scoreColumn = schema.GetColumnOrNull("Score");
        if (scoreColumn is null)
        {
            return Array.Empty<string>();
        }

        VBuffer<ReadOnlyMemory<char>> slotNames = default;
        scoreColumn.Value.GetSlotNames(ref slotNames);

        return slotNames.DenseValues()
            .Select(v => v.ToString())
            .ToArray();
    }

    public void Dispose()
    {
        lock (_syncLock)
        {
            _predictionEngine?.Dispose();
            _predictionEngine = null;
            _trainedModel = null;
        }
    }

    private sealed class ModelOutput
    {
        [ColumnName("PredictedLabel")]
        public string? PredictedLabel { get; set; }

        [ColumnName("Score")]
        public float[] Score { get; set; } = Array.Empty<float>();
    }
}
