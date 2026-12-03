using System.Text;
using YMH219_ImageClassifier.Models;
using YMH219_ImageClassifier.Services;

namespace YMH219_ImageClassifier
{
    public partial class Form1 : Form
    {
        private readonly ImageClassifierService _classifierService = new();
        private readonly ModelTrainerService _trainerService = new();

        private PredictionResult? _lastSingleResult;
        private IReadOnlyList<PredictionResult> _lastBatchResults = Array.Empty<PredictionResult>();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            string defaultModelPath = Path.GetFullPath(
                Path.Combine(AppContext.BaseDirectory, ImageClassifierService.DefaultModelRelativePath));

            if (File.Exists(defaultModelPath))
            {
                try
                {
                    _classifierService.LoadModel(defaultModelPath);
                    lblStatus.Text = $"Model yüklendi: {ImageClassifierService.DefaultModelRelativePath}";
                }
                catch (Exception ex)
                {
                    lblStatus.Text = "Model yüklenemedi.";
                    MessageBox.Show(
                        $"Mevcut model yüklenirken bir hata oluştu:\n{ex.Message}",
                        "Model Yükleme Hatası",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            else
            {
                lblStatus.Text = "Model bulunamadı. Lütfen önce 'Model Eğit (Klasör Seç)' ile model eğitin.";
            }
        }

        private async void btnTrainModel_Click(object? sender, EventArgs e)
        {
            using var dialog = new FolderBrowserDialog
            {
                Description = "Her kategori için alt klasör içeren eğitim veri seti klasörünü seçin."
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            string datasetFolder = dialog.SelectedPath;
            var progress = new Progress<string>(message => lblStatus.Text = message);

            SetBusyState(true, "Model eğitimi başlatılıyor...");
            try
            {
                string savedModelPath = await Task.Run(() =>
                    _trainerService.TrainAndSaveModel(datasetFolder, progress: progress));

                _classifierService.LoadModel(savedModelPath);
                lblStatus.Text = $"Model eğitildi ve yüklendi: {Path.GetFileName(savedModelPath)}";

                MessageBox.Show(
                    $"Model başarıyla eğitildi ve kaydedildi:\n{savedModelPath}",
                    "Eğitim Tamamlandı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Model eğitimi başarısız oldu.";
                MessageBox.Show(
                    $"Model eğitimi sırasında hata oluştu:\n{ex.Message}",
                    "Eğitim Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                SetBusyState(false);
            }
        }

        private void btnSelectImage_Click(object? sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Title = "Sınıflandırılacak Görüntüyü Seçin",
                Filter = "Görüntü Dosyaları (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp"
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            string imagePath = dialog.FileName;

            try
            {
                PredictionResult result = _classifierService.PredictSingle(imagePath);
                _lastSingleResult = result;

                LoadPreviewImage(imagePath);
                DisplaySinglePrediction(result);

                tabResults.SelectedTab = tabClassScores;
                lblStatus.Text = $"Tahmin tamamlandı: {Path.GetFileName(imagePath)}";
            }
            catch (FileNotFoundException ex) when (ex.FileName?.EndsWith(".zip", StringComparison.OrdinalIgnoreCase) == true)
            {
                lblStatus.Text = "Eğitilmiş model bulunamadı.";
                MessageBox.Show(
                    "Eğitilmiş model dosyası bulunamadı. Lütfen önce 'Model Eğit (Klasör Seç)' butonunu kullanarak bir model eğitin.",
                    "Model Bulunamadı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex) when (ex is InvalidDataException or NotSupportedException or FileNotFoundException)
            {
                lblStatus.Text = "Geçersiz veya okunamayan görüntü dosyası.";
                MessageBox.Show(
                    $"Seçilen görüntü işlenemedi:\n{ex.Message}",
                    "Görüntü Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Tahmin sırasında hata oluştu.";
                MessageBox.Show(
                    $"Tahmin sırasında beklenmeyen bir hata oluştu:\n{ex.Message}",
                    "Tahmin Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void btnPredictFolder_Click(object? sender, EventArgs e)
        {
            using var dialog = new FolderBrowserDialog
            {
                Description = "Toplu tahmin yapılacak görüntü klasörünü seçin."
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            string folderPath = dialog.SelectedPath;
            SetBusyState(true, "Klasördeki görüntüler analiz ediliyor...");

            try
            {
                IReadOnlyList<PredictionResult> results = await Task.Run(() =>
                    _classifierService.PredictFolder(folderPath));

                _lastBatchResults = results;
                DisplayBatchPredictions(results);

                tabResults.SelectedTab = tabBatchResults;
                lblStatus.Text = $"Toplu tahmin tamamlandı: {results.Count} görüntü işlendi.";
            }
            catch (FileNotFoundException ex) when (ex.FileName?.EndsWith(".zip", StringComparison.OrdinalIgnoreCase) == true)
            {
                lblStatus.Text = "Eğitilmiş model bulunamadı.";
                MessageBox.Show(
                    "Eğitilmiş model dosyası bulunamadı. Lütfen önce 'Model Eğit (Klasör Seç)' butonunu kullanarak bir model eğitin.",
                    "Model Bulunamadı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex) when (ex is InvalidDataException or DirectoryNotFoundException)
            {
                lblStatus.Text = "Klasör tahmininde hata oluştu.";
                MessageBox.Show(
                    $"Klasör işlenemedi:\n{ex.Message}",
                    "Klasör Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Toplu tahmin başarısız oldu.";
                MessageBox.Show(
                    $"Toplu tahmin sırasında hata oluştu:\n{ex.Message}",
                    "Toplu Tahmin Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                SetBusyState(false);
            }
        }

        private void btnExportResults_Click(object? sender, EventArgs e)
        {
            bool exportBatch = tabResults.SelectedTab == tabBatchResults && _lastBatchResults.Count > 0;
            if (!exportBatch && _lastSingleResult is null && _lastBatchResults.Count == 0)
            {
                MessageBox.Show(
                    "Kaydedilecek tahmin sonucu bulunamadı. Lütfen önce tekli veya toplu tahmin yapın.",
                    "Sonuç Yok",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Title = "Tahmin Sonuçlarını Kaydet",
                Filter = "CSV Dosyası (*.csv)|*.csv|Metin Dosyası (*.txt)|*.txt",
                FileName = exportBatch ? "toplu_tahmin_sonuclari.csv" : "tekli_tahmin_sonucu.csv"
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                string content = exportBatch || _lastSingleResult is null
                    ? BuildBatchExportContent(_lastBatchResults)
                    : BuildSingleExportContent(_lastSingleResult);

                File.WriteAllText(dialog.FileName, content, Encoding.UTF8);
                lblStatus.Text = $"Sonuçlar kaydedildi: {Path.GetFileName(dialog.FileName)}";

                MessageBox.Show(
                    $"Sonuçlar başarıyla kaydedildi:\n{dialog.FileName}",
                    "Kayıt Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Sonuçlar kaydedilirken hata oluştu:\n{ex.Message}",
                    "Kayıt Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void LoadPreviewImage(string imagePath)
        {
            byte[] imageBytes = File.ReadAllBytes(imagePath);
            using var ms = new MemoryStream(imageBytes);
            using var tempImage = Image.FromStream(ms);

            Image? previousImage = picPreview.Image;
            picPreview.Image = new Bitmap(tempImage);
            previousImage?.Dispose();
        }

        private void DisplaySinglePrediction(PredictionResult result)
        {
            lblPredictedLabelValue.Text = string.IsNullOrWhiteSpace(result.PredictedLabel)
                ? "-"
                : result.PredictedLabel;
            lblConfidenceValue.Text = $"%{result.Confidence * 100f:F2}";

            var scoreRows = result.AllClassScores
                .OrderByDescending(kvp => kvp.Value)
                .Select(kvp => new
                {
                    Kategori = kvp.Key,
                    Güven = $"%{kvp.Value * 100f:F2}",
                    HamSkor = kvp.Value.ToString("F4")
                })
                .ToList();

            dgvClassScores.DataSource = scoreRows;
        }

        private void DisplayBatchPredictions(IReadOnlyList<PredictionResult> results)
        {
            var batchRows = results
                .Select(r => new
                {
                    Dosya = Path.GetFileName(r.ImagePath),
                    Tahmin = r.PredictedLabel,
                    Güven = $"%{r.Confidence * 100f:F2}",
                    Yol = r.ImagePath
                })
                .ToList();

            dgvBatchResults.DataSource = batchRows;
        }

        private static string BuildSingleExportContent(PredictionResult result)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Dosya,Tahmin Edilen Kategori,Güven Skoru (%)");
            sb.AppendLine($"\"{result.ImagePath}\",\"{result.PredictedLabel}\",\"{result.Confidence * 100f:F2}\"");
            sb.AppendLine();
            sb.AppendLine("Kategori,Güven Skoru (%),Ham Skor");

            foreach (KeyValuePair<string, float> kvp in result.AllClassScores.OrderByDescending(x => x.Value))
            {
                sb.AppendLine($"\"{kvp.Key}\",\"{kvp.Value * 100f:F2}\",\"{kvp.Value:F6}\"");
            }

            return sb.ToString();
        }

        private static string BuildBatchExportContent(IReadOnlyList<PredictionResult> results)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Dosya Adı,Tahmin Edilen Kategori,Güven Skoru (%),Tam Yol");

            foreach (PredictionResult result in results)
            {
                sb.AppendLine(
                    $"\"{Path.GetFileName(result.ImagePath)}\",\"{result.PredictedLabel}\",\"{result.Confidence * 100f:F2}\",\"{result.ImagePath}\"");
            }

            return sb.ToString();
        }

        private void SetBusyState(bool isBusy, string? statusText = null)
        {
            btnTrainModel.Enabled = !isBusy;
            btnSelectImage.Enabled = !isBusy;
            btnPredictFolder.Enabled = !isBusy;
            btnExportResults.Enabled = !isBusy;
            progressBar.Visible = isBusy;

            if (!string.IsNullOrWhiteSpace(statusText))
            {
                lblStatus.Text = statusText;
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            picPreview.Image?.Dispose();
            _classifierService.Dispose();
            base.OnFormClosed(e);
        }
    }
}
