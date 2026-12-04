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

        private const string ImageFileFilter = "Görüntü Dosyaları (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";

        public Form1()
        {
            InitializeComponent();
            ApplyVisualTheme();
            EnableDragAndDrop();
            dgvBatchResults.CellClick += dgvBatchResults_CellClick;
            pnlConfidenceTrack.Resize += (_, _) =>
            {
                if (_lastSingleResult is not null)
                {
                    UpdateConfidenceBar(_lastSingleResult.Confidence);
                }
            };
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
                Filter = ImageFileFilter
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            PredictImage(dialog.FileName);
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

            await PredictFolderAsync(dialog.SelectedPath);
        }

        private async Task PredictFolderAsync(string folderPath)
        {
            if (!btnPredictFolder.Enabled)
            {
                return;
            }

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
            lblImageFile.Text = Path.GetFileName(imagePath);
            picPreview.Invalidate();
        }

        private void DisplaySinglePrediction(PredictionResult result)
        {
            lblPredictedLabelValue.Text = string.IsNullOrWhiteSpace(result.PredictedLabel)
                ? "—"
                : result.PredictedLabel;
            lblConfidenceValue.Text = $"%{result.Confidence * 100f:F1}";
            lblConfidenceValue.ForeColor = ConfidenceColor(result.Confidence);
            UpdateConfidenceBar(result.Confidence);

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

        private void dgvBatchResults_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            object? item = dgvBatchResults.Rows[e.RowIndex].DataBoundItem;
            string? imagePath = item?.GetType().GetProperty("Yol")?.GetValue(item) as string;
            PredictionResult? result = _lastBatchResults.FirstOrDefault(r =>
                string.Equals(r.ImagePath, imagePath, StringComparison.OrdinalIgnoreCase));

            if (result is null || string.IsNullOrWhiteSpace(imagePath))
            {
                return;
            }

            try
            {
                LoadPreviewImage(result.ImagePath);
                DisplaySinglePrediction(result);
                _lastSingleResult = result;
                lblStatus.Text = $"Önizleme: {Path.GetFileName(result.ImagePath)}";
            }
            catch (Exception ex) when (ex is InvalidDataException or NotSupportedException or FileNotFoundException)
            {
                lblStatus.Text = "Seçilen satırın görüntüsü açılamadı.";
            }
        }

        private void EnableDragAndDrop()
        {
            AllowDrop = true;
            picPreview.AllowDrop = true;
            DragEnter += ImageDragEnter;
            DragDrop += ImageDragDrop;
            picPreview.DragEnter += ImageDragEnter;
            picPreview.DragDrop += ImageDragDrop;
            picPreview.Paint += picPreview_Paint;
        }

        private void ImageDragEnter(object? sender, DragEventArgs e)
        {
            e.Effect = e.Data?.GetDataPresent(DataFormats.FileDrop) == true
                ? DragDropEffects.Copy
                : DragDropEffects.None;
        }

        private void ImageDragDrop(object? sender, DragEventArgs e)
        {
            if (e.Data?.GetData(DataFormats.FileDrop) is not string[] paths || paths.Length == 0)
            {
                return;
            }

            string path = paths[0];
            if (Directory.Exists(path))
            {
                _ = PredictFolderAsync(path);
                return;
            }

            if (IsImageFile(path))
            {
                PredictImage(path);
            }
        }

        private void picPreview_Paint(object? sender, PaintEventArgs e)
        {
            if (picPreview.Image is not null)
            {
                return;
            }

            const string hint = "Görüntüyü buraya sürükleyin\r\nveya «Görüntü Seç» düğmesini kullanın";
            using var font = new Font("Segoe UI", 11F);
            using var brush = new SolidBrush(Color.FromArgb(120, 132, 148));
            SizeF size = e.Graphics.MeasureString(hint, font);
            float x = (picPreview.ClientSize.Width - size.Width) / 2f;
            float y = (picPreview.ClientSize.Height - size.Height) / 2f;
            e.Graphics.DrawString(hint, font, brush, Math.Max(12, x), Math.Max(12, y));
        }

        private void PredictImage(string imagePath)
        {
            if (!btnSelectImage.Enabled)
            {
                return;
            }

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
                    "Eğitilmiş model dosyası bulunamadı. Lütfen önce 'Model Eğit' butonunu kullanarak bir model eğitin.",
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

        private static bool IsImageFile(string path)
        {
            string extension = Path.GetExtension(path);
            return extension.Equals(".jpg", StringComparison.OrdinalIgnoreCase)
                || extension.Equals(".jpeg", StringComparison.OrdinalIgnoreCase)
                || extension.Equals(".png", StringComparison.OrdinalIgnoreCase)
                || extension.Equals(".bmp", StringComparison.OrdinalIgnoreCase);
        }

        private void UpdateConfidenceBar(float confidence)
        {
            float clamped = Math.Clamp(confidence, 0f, 1f);
            pnlConfidenceFill.BackColor = ConfidenceColor(clamped);
            pnlConfidenceFill.Width = (int)Math.Round(pnlConfidenceTrack.ClientSize.Width * clamped);
        }

        private static Color ConfidenceColor(float confidence)
        {
            if (confidence >= 0.75f)
            {
                return Color.FromArgb(15, 138, 104);
            }

            if (confidence >= 0.45f)
            {
                return Color.FromArgb(184, 122, 20);
            }

            return Color.FromArgb(190, 64, 58);
        }

        private void ApplyVisualTheme()
        {
            Color page = Color.FromArgb(241, 244, 248);
            Color ink = Color.FromArgb(27, 36, 48);
            Color header = Color.FromArgb(15, 36, 64);
            Color card = Color.White;
            Color muted = Color.FromArgb(90, 102, 118);

            BackColor = page;
            headerPanel.BackColor = header;
            pnlActions.BackColor = Color.FromArgb(232, 237, 244);
            splitMain.BackColor = page;
            splitMain.Panel1.BackColor = page;
            splitMain.Panel2.BackColor = page;
            previewCard.BackColor = card;
            grpPrediction.BackColor = card;
            grpPrediction.ForeColor = ink;
            tabClassScores.BackColor = card;
            tabBatchResults.BackColor = card;
            lblPreviewCaption.ForeColor = ink;
            lblPredictedLabelTitle.ForeColor = muted;
            lblConfidenceTitle.ForeColor = muted;
            lblPredictedLabelValue.ForeColor = ink;
            lblConfidenceValue.ForeColor = muted;
            pnlConfidenceTrack.BackColor = Color.FromArgb(226, 231, 238);
            statusStrip.BackColor = Color.FromArgb(232, 237, 244);
            statusStrip.ForeColor = ink;
            lblStatus.ForeColor = ink;

            StyleActionButton(btnTrainModel, Color.FromArgb(31, 111, 235));
            StyleActionButton(btnSelectImage, Color.FromArgb(15, 138, 104));
            StyleActionButton(btnPredictFolder, Color.FromArgb(92, 70, 156));
            StyleActionButton(btnExportResults, Color.FromArgb(184, 122, 20));

            toolTip.SetToolTip(btnTrainModel, "Her kategori bir alt klasör olacak şekilde eğitim klasörü seçin.");
            toolTip.SetToolTip(btnSelectImage, "Tek bir görüntü seçip sınıflandırın. Görüntüyü önizleme alanına da sürükleyebilirsiniz.");
            toolTip.SetToolTip(btnPredictFolder, "Bir klasördeki tüm görüntüleri sınıflandırın.");
            toolTip.SetToolTip(btnExportResults, "Görünen tekli veya toplu sonuçları CSV veya metin olarak kaydedin.");
            toolTip.SetToolTip(dgvBatchResults, "Bir satıra tıklayınca görüntü önizlemesi ve skor özeti güncellenir.");

            StyleGrid(dgvClassScores);
            StyleGrid(dgvBatchResults);
        }

        private static void StyleActionButton(Button button, Color background)
        {
            button.BackColor = background;
            button.ForeColor = Color.White;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = ControlPaint.Light(background, 0.12f);
            button.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(background, 0.08f);
            button.Cursor = Cursors.Hand;
        }

        private static void StyleGrid(DataGridView grid)
        {
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.EnableHeadersVisualStyles = false;
            grid.GridColor = Color.FromArgb(230, 234, 240);
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.RowTemplate.Height = 32;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(244, 247, 251);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(27, 36, 48);
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 4, 6, 4);
            grid.DefaultCellStyle.BackColor = Color.White;
            grid.DefaultCellStyle.ForeColor = Color.FromArgb(27, 36, 48);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 232, 250);
            grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(27, 36, 48);
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            grid.DefaultCellStyle.Padding = new Padding(6, 2, 6, 2);
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            grid.RowHeadersVisible = false;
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
