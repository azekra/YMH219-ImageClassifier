using YMH219_ImageClassifier.Models;

namespace YMH219_ImageClassifier.Services;

/// <summary>
/// Defines operations for loading a trained ML.NET image classification model and running predictions.
/// </summary>
public interface IImageClassifierService
{
    /// <summary>
    /// Explicitly loads (or reloads) a trained ML.NET model from the specified path.
    /// </summary>
    /// <param name="modelPath">Path to the trained .zip model file. Defaults to <c>Models/imageModel.zip</c>.</param>
    void LoadModel(string? modelPath = null);

    /// <summary>
    /// Predicts the category of a single image file.
    /// </summary>
    /// <param name="imagePath">Path to the image file.</param>
    /// <returns>A <see cref="PredictionResult"/> containing the predicted label, confidence, and all class scores.</returns>
    PredictionResult PredictSingle(string imagePath);

    /// <summary>
    /// Predicts categories for all supported image files in a folder.
    /// </summary>
    /// <param name="folderPath">Path to the folder containing images.</param>
    /// <returns>A read-only list of <see cref="PredictionResult"/> items.</returns>
    IReadOnlyList<PredictionResult> PredictFolder(string folderPath);
}
