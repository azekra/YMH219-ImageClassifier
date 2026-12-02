namespace YMH219_ImageClassifier.Models;

/// <summary>
/// Represents the classification output for a single image.
/// </summary>
public class PredictionResult
{
    /// <summary>
    /// Path to the classified image file.
    /// </summary>
    public string ImagePath { get; set; } = string.Empty;

    /// <summary>
    /// Highest-scoring predicted category label.
    /// </summary>
    public string PredictedLabel { get; set; } = string.Empty;

    /// <summary>
    /// Confidence score (0.0 to 1.0) for the predicted label.
    /// </summary>
    public float Confidence { get; set; }

    /// <summary>
    /// Confidence scores mapped across all known category labels.
    /// </summary>
    public Dictionary<string, float> AllClassScores { get; set; } = new();
}
