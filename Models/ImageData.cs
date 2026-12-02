namespace YMH219_ImageClassifier.Models;

/// <summary>
/// Represents an input image record for ML.NET image classification training and prediction.
/// </summary>
public class ImageData
{
    /// <summary>
    /// Full or relative file path to the image.
    /// </summary>
    public string ImagePath { get; set; } = string.Empty;

    /// <summary>
    /// Ground-truth category label (directory name during training).
    /// </summary>
    public string Label { get; set; } = string.Empty;
}
