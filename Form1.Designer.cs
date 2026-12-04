namespace YMH219_ImageClassifier
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            headerPanel = new Panel();
            lblAppTitle = new Label();
            lblAppSubtitle = new Label();
            pnlActions = new Panel();
            flpActions = new FlowLayoutPanel();
            btnTrainModel = new Button();
            btnSelectImage = new Button();
            btnPredictFolder = new Button();
            btnExportResults = new Button();
            statusStrip = new StatusStrip();
            lblStatus = new ToolStripStatusLabel();
            progressBar = new ToolStripProgressBar();
            splitMain = new SplitContainer();
            previewCard = new Panel();
            lblPreviewCaption = new Label();
            picPreview = new PictureBox();
            lblImageFile = new Label();
            tabResults = new TabControl();
            tabClassScores = new TabPage();
            dgvClassScores = new DataGridView();
            tabBatchResults = new TabPage();
            dgvBatchResults = new DataGridView();
            grpPrediction = new GroupBox();
            lblConfidenceValue = new Label();
            lblConfidenceTitle = new Label();
            lblPredictedLabelValue = new Label();
            lblPredictedLabelTitle = new Label();
            pnlConfidenceTrack = new Panel();
            pnlConfidenceFill = new Panel();
            toolTip = new ToolTip(components);
            headerPanel.SuspendLayout();
            pnlActions.SuspendLayout();
            flpActions.SuspendLayout();
            statusStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
            splitMain.Panel1.SuspendLayout();
            splitMain.Panel2.SuspendLayout();
            splitMain.SuspendLayout();
            previewCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picPreview).BeginInit();
            tabResults.SuspendLayout();
            tabClassScores.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvClassScores).BeginInit();
            tabBatchResults.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBatchResults).BeginInit();
            grpPrediction.SuspendLayout();
            pnlConfidenceTrack.SuspendLayout();
            SuspendLayout();
            // 
            // headerPanel
            // 
            headerPanel.Controls.Add(lblAppSubtitle);
            headerPanel.Controls.Add(lblAppTitle);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Location = new Point(0, 0);
            headerPanel.Name = "headerPanel";
            headerPanel.Padding = new Padding(20, 14, 20, 12);
            headerPanel.Size = new Size(1100, 78);
            headerPanel.TabIndex = 0;
            // 
            // lblAppTitle
            // 
            lblAppTitle.AutoSize = true;
            lblAppTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblAppTitle.ForeColor = Color.White;
            lblAppTitle.Location = new Point(18, 12);
            lblAppTitle.Name = "lblAppTitle";
            lblAppTitle.Size = new Size(392, 30);
            lblAppTitle.TabIndex = 0;
            lblAppTitle.Text = "YMH219 Görüntü Sınıflandırıcı";
            // 
            // lblAppSubtitle
            // 
            lblAppSubtitle.AutoSize = true;
            lblAppSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblAppSubtitle.ForeColor = Color.FromArgb(190, 208, 230);
            lblAppSubtitle.Location = new Point(20, 46);
            lblAppSubtitle.Name = "lblAppSubtitle";
            lblAppSubtitle.Size = new Size(520, 17);
            lblAppSubtitle.TabIndex = 1;
            lblAppSubtitle.Text = "Modeli eğitin, tek görüntü veya klasör sınıflandırın ve sonuçları dışa aktarın.";
            // 
            // pnlActions
            // 
            pnlActions.Controls.Add(flpActions);
            pnlActions.Dock = DockStyle.Top;
            pnlActions.Location = new Point(0, 78);
            pnlActions.Name = "pnlActions";
            pnlActions.Padding = new Padding(14, 8, 14, 8);
            pnlActions.Size = new Size(1100, 62);
            pnlActions.TabIndex = 1;
            // 
            // flpActions
            // 
            flpActions.Controls.Add(btnTrainModel);
            flpActions.Controls.Add(btnSelectImage);
            flpActions.Controls.Add(btnPredictFolder);
            flpActions.Controls.Add(btnExportResults);
            flpActions.Dock = DockStyle.Fill;
            flpActions.Location = new Point(14, 8);
            flpActions.Name = "flpActions";
            flpActions.Size = new Size(1072, 46);
            flpActions.TabIndex = 0;
            flpActions.WrapContents = false;
            // 
            // btnTrainModel
            // 
            btnTrainModel.FlatStyle = FlatStyle.Flat;
            btnTrainModel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnTrainModel.ForeColor = Color.White;
            btnTrainModel.Location = new Point(0, 4);
            btnTrainModel.Margin = new Padding(0, 4, 10, 4);
            btnTrainModel.Name = "btnTrainModel";
            btnTrainModel.Size = new Size(196, 38);
            btnTrainModel.TabIndex = 0;
            btnTrainModel.Text = "Model Eğit";
            btnTrainModel.UseVisualStyleBackColor = false;
            btnTrainModel.Click += btnTrainModel_Click;
            // 
            // btnSelectImage
            // 
            btnSelectImage.FlatStyle = FlatStyle.Flat;
            btnSelectImage.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSelectImage.ForeColor = Color.White;
            btnSelectImage.Location = new Point(206, 4);
            btnSelectImage.Margin = new Padding(0, 4, 10, 4);
            btnSelectImage.Name = "btnSelectImage";
            btnSelectImage.Size = new Size(168, 38);
            btnSelectImage.TabIndex = 1;
            btnSelectImage.Text = "Görüntü Seç";
            btnSelectImage.UseVisualStyleBackColor = false;
            btnSelectImage.Click += btnSelectImage_Click;
            // 
            // btnPredictFolder
            // 
            btnPredictFolder.FlatStyle = FlatStyle.Flat;
            btnPredictFolder.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnPredictFolder.ForeColor = Color.White;
            btnPredictFolder.Location = new Point(384, 4);
            btnPredictFolder.Margin = new Padding(0, 4, 10, 4);
            btnPredictFolder.Name = "btnPredictFolder";
            btnPredictFolder.Size = new Size(196, 38);
            btnPredictFolder.TabIndex = 2;
            btnPredictFolder.Text = "Toplu Tahmin";
            btnPredictFolder.UseVisualStyleBackColor = false;
            btnPredictFolder.Click += btnPredictFolder_Click;
            // 
            // btnExportResults
            // 
            btnExportResults.FlatStyle = FlatStyle.Flat;
            btnExportResults.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnExportResults.ForeColor = Color.White;
            btnExportResults.Location = new Point(590, 4);
            btnExportResults.Margin = new Padding(0, 4, 10, 4);
            btnExportResults.Name = "btnExportResults";
            btnExportResults.Size = new Size(176, 38);
            btnExportResults.TabIndex = 3;
            btnExportResults.Text = "Sonuçları Kaydet";
            btnExportResults.UseVisualStyleBackColor = false;
            btnExportResults.Click += btnExportResults_Click;
            // 
            // statusStrip
            // 
            statusStrip.Items.AddRange(new ToolStripItem[] { lblStatus, progressBar });
            statusStrip.Location = new Point(0, 698);
            statusStrip.Name = "statusStrip";
            statusStrip.Padding = new Padding(12, 2, 12, 2);
            statusStrip.Size = new Size(1100, 26);
            statusStrip.SizingGrip = false;
            statusStrip.TabIndex = 2;
            // 
            // lblStatus
            // 
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(971, 21);
            lblStatus.Spring = true;
            lblStatus.Text = "Hazır.";
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // progressBar
            // 
            progressBar.MarqueeAnimationSpeed = 30;
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(120, 18);
            progressBar.Style = ProgressBarStyle.Marquee;
            progressBar.Visible = false;
            // 
            // splitMain
            // 
            splitMain.Dock = DockStyle.Fill;
            splitMain.Location = new Point(0, 140);
            splitMain.Name = "splitMain";
            splitMain.Padding = new Padding(16, 4, 16, 12);
            // 
            // splitMain.Panel1
            // 
            splitMain.Panel1.Controls.Add(previewCard);
            splitMain.Panel1.Padding = new Padding(0, 0, 8, 0);
            // 
            // splitMain.Panel2
            // 
            splitMain.Panel2.Controls.Add(tabResults);
            splitMain.Panel2.Controls.Add(grpPrediction);
            splitMain.Panel2.Padding = new Padding(8, 0, 0, 0);
            splitMain.Size = new Size(1100, 558);
            splitMain.SplitterDistance = 430;
            splitMain.SplitterWidth = 8;
            splitMain.TabIndex = 3;
            // 
            // previewCard
            // 
            previewCard.Controls.Add(picPreview);
            previewCard.Controls.Add(lblImageFile);
            previewCard.Controls.Add(lblPreviewCaption);
            previewCard.Dock = DockStyle.Fill;
            previewCard.Location = new Point(0, 0);
            previewCard.Name = "previewCard";
            previewCard.Padding = new Padding(12);
            previewCard.Size = new Size(406, 542);
            previewCard.TabIndex = 0;
            // 
            // lblPreviewCaption
            // 
            lblPreviewCaption.Dock = DockStyle.Top;
            lblPreviewCaption.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblPreviewCaption.Location = new Point(12, 12);
            lblPreviewCaption.Name = "lblPreviewCaption";
            lblPreviewCaption.Padding = new Padding(0, 0, 0, 8);
            lblPreviewCaption.Size = new Size(382, 32);
            lblPreviewCaption.TabIndex = 0;
            lblPreviewCaption.Text = "Önizleme";
            // 
            // picPreview
            // 
            picPreview.BackColor = Color.FromArgb(244, 246, 249);
            picPreview.BorderStyle = BorderStyle.None;
            picPreview.Dock = DockStyle.Fill;
            picPreview.Location = new Point(12, 44);
            picPreview.Name = "picPreview";
            picPreview.Size = new Size(382, 458);
            picPreview.SizeMode = PictureBoxSizeMode.Zoom;
            picPreview.TabIndex = 1;
            picPreview.TabStop = false;
            // 
            // lblImageFile
            // 
            lblImageFile.Dock = DockStyle.Bottom;
            lblImageFile.Font = new Font("Segoe UI", 9F);
            lblImageFile.ForeColor = Color.FromArgb(90, 102, 118);
            lblImageFile.Location = new Point(12, 502);
            lblImageFile.Name = "lblImageFile";
            lblImageFile.Padding = new Padding(0, 8, 0, 0);
            lblImageFile.Size = new Size(382, 28);
            lblImageFile.TabIndex = 2;
            lblImageFile.Text = "Henüz görüntü seçilmedi";
            // 
            // tabResults
            // 
            tabResults.Controls.Add(tabClassScores);
            tabResults.Controls.Add(tabBatchResults);
            tabResults.Dock = DockStyle.Fill;
            tabResults.Font = new Font("Segoe UI", 9.5F);
            tabResults.Location = new Point(8, 128);
            tabResults.Name = "tabResults";
            tabResults.Padding = new Point(12, 6);
            tabResults.SelectedIndex = 0;
            tabResults.Size = new Size(638, 414);
            tabResults.TabIndex = 1;
            // 
            // tabClassScores
            // 
            tabClassScores.Controls.Add(dgvClassScores);
            tabClassScores.Location = new Point(4, 30);
            tabClassScores.Name = "tabClassScores";
            tabClassScores.Padding = new Padding(8);
            tabClassScores.Size = new Size(630, 380);
            tabClassScores.TabIndex = 0;
            tabClassScores.Text = "Sınıf Skorları";
            tabClassScores.UseVisualStyleBackColor = true;
            // 
            // dgvClassScores
            // 
            dgvClassScores.AllowUserToAddRows = false;
            dgvClassScores.AllowUserToDeleteRows = false;
            dgvClassScores.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvClassScores.BorderStyle = BorderStyle.None;
            dgvClassScores.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvClassScores.Dock = DockStyle.Fill;
            dgvClassScores.Location = new Point(8, 8);
            dgvClassScores.Name = "dgvClassScores";
            dgvClassScores.ReadOnly = true;
            dgvClassScores.RowHeadersVisible = false;
            dgvClassScores.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClassScores.Size = new Size(614, 364);
            dgvClassScores.TabIndex = 0;
            // 
            // tabBatchResults
            // 
            tabBatchResults.Controls.Add(dgvBatchResults);
            tabBatchResults.Location = new Point(4, 30);
            tabBatchResults.Name = "tabBatchResults";
            tabBatchResults.Padding = new Padding(8);
            tabBatchResults.Size = new Size(630, 380);
            tabBatchResults.TabIndex = 1;
            tabBatchResults.Text = "Toplu Sonuçlar";
            tabBatchResults.UseVisualStyleBackColor = true;
            // 
            // dgvBatchResults
            // 
            dgvBatchResults.AllowUserToAddRows = false;
            dgvBatchResults.AllowUserToDeleteRows = false;
            dgvBatchResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBatchResults.BorderStyle = BorderStyle.None;
            dgvBatchResults.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBatchResults.Dock = DockStyle.Fill;
            dgvBatchResults.Location = new Point(8, 8);
            dgvBatchResults.Name = "dgvBatchResults";
            dgvBatchResults.ReadOnly = true;
            dgvBatchResults.RowHeadersVisible = false;
            dgvBatchResults.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBatchResults.Size = new Size(614, 364);
            dgvBatchResults.TabIndex = 0;
            // 
            // grpPrediction
            // 
            grpPrediction.Controls.Add(pnlConfidenceTrack);
            grpPrediction.Controls.Add(lblConfidenceValue);
            grpPrediction.Controls.Add(lblConfidenceTitle);
            grpPrediction.Controls.Add(lblPredictedLabelValue);
            grpPrediction.Controls.Add(lblPredictedLabelTitle);
            grpPrediction.Dock = DockStyle.Top;
            grpPrediction.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpPrediction.Location = new Point(8, 0);
            grpPrediction.Name = "grpPrediction";
            grpPrediction.Padding = new Padding(14, 10, 14, 12);
            grpPrediction.Size = new Size(638, 128);
            grpPrediction.TabIndex = 0;
            grpPrediction.TabStop = false;
            grpPrediction.Text = "Tahmin Özeti";
            // 
            // lblPredictedLabelTitle
            // 
            lblPredictedLabelTitle.AutoSize = true;
            lblPredictedLabelTitle.Font = new Font("Segoe UI", 9.5F);
            lblPredictedLabelTitle.Location = new Point(18, 36);
            lblPredictedLabelTitle.Name = "lblPredictedLabelTitle";
            lblPredictedLabelTitle.Size = new Size(148, 17);
            lblPredictedLabelTitle.TabIndex = 0;
            lblPredictedLabelTitle.Text = "Tahmin edilen kategori";
            // 
            // lblPredictedLabelValue
            // 
            lblPredictedLabelValue.AutoSize = true;
            lblPredictedLabelValue.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblPredictedLabelValue.Location = new Point(18, 56);
            lblPredictedLabelValue.Name = "lblPredictedLabelValue";
            lblPredictedLabelValue.Size = new Size(22, 30);
            lblPredictedLabelValue.TabIndex = 1;
            lblPredictedLabelValue.Text = "—";
            // 
            // lblConfidenceTitle
            // 
            lblConfidenceTitle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblConfidenceTitle.Font = new Font("Segoe UI", 9.5F);
            lblConfidenceTitle.Location = new Point(430, 36);
            lblConfidenceTitle.Name = "lblConfidenceTitle";
            lblConfidenceTitle.Size = new Size(188, 17);
            lblConfidenceTitle.TabIndex = 2;
            lblConfidenceTitle.Text = "Güven skoru";
            lblConfidenceTitle.TextAlign = ContentAlignment.TopRight;
            // 
            // lblConfidenceValue
            // 
            lblConfidenceValue.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblConfidenceValue.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblConfidenceValue.Location = new Point(430, 54);
            lblConfidenceValue.Name = "lblConfidenceValue";
            lblConfidenceValue.Size = new Size(188, 30);
            lblConfidenceValue.TabIndex = 3;
            lblConfidenceValue.Text = "—";
            lblConfidenceValue.TextAlign = ContentAlignment.TopRight;
            // 
            // pnlConfidenceTrack
            // 
            pnlConfidenceTrack.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlConfidenceTrack.Controls.Add(pnlConfidenceFill);
            pnlConfidenceTrack.Location = new Point(18, 96);
            pnlConfidenceTrack.Name = "pnlConfidenceTrack";
            pnlConfidenceTrack.Size = new Size(600, 10);
            pnlConfidenceTrack.TabIndex = 4;
            // 
            // pnlConfidenceFill
            // 
            pnlConfidenceFill.Dock = DockStyle.Left;
            pnlConfidenceFill.Location = new Point(0, 0);
            pnlConfidenceFill.Name = "pnlConfidenceFill";
            pnlConfidenceFill.Size = new Size(0, 10);
            pnlConfidenceFill.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 724);
            Controls.Add(splitMain);
            Controls.Add(statusStrip);
            Controls.Add(pnlActions);
            Controls.Add(headerPanel);
            Font = new Font("Segoe UI", 9.5F);
            MinimumSize = new Size(960, 640);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "YMH219 - ML.NET Görüntü Sınıflandırıcı";
            Load += Form1_Load;
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            pnlActions.ResumeLayout(false);
            flpActions.ResumeLayout(false);
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            splitMain.Panel1.ResumeLayout(false);
            splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
            splitMain.ResumeLayout(false);
            previewCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picPreview).EndInit();
            tabResults.ResumeLayout(false);
            tabClassScores.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvClassScores).EndInit();
            tabBatchResults.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBatchResults).EndInit();
            grpPrediction.ResumeLayout(false);
            grpPrediction.PerformLayout();
            pnlConfidenceTrack.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel headerPanel;
        private Label lblAppTitle;
        private Label lblAppSubtitle;
        private Panel pnlActions;
        private FlowLayoutPanel flpActions;
        private Button btnTrainModel;
        private Button btnSelectImage;
        private Button btnPredictFolder;
        private Button btnExportResults;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblStatus;
        private ToolStripProgressBar progressBar;
        private SplitContainer splitMain;
        private Panel previewCard;
        private Label lblPreviewCaption;
        private PictureBox picPreview;
        private Label lblImageFile;
        private GroupBox grpPrediction;
        private Label lblPredictedLabelTitle;
        private Label lblPredictedLabelValue;
        private Label lblConfidenceTitle;
        private Label lblConfidenceValue;
        private Panel pnlConfidenceTrack;
        private Panel pnlConfidenceFill;
        private TabControl tabResults;
        private TabPage tabClassScores;
        private DataGridView dgvClassScores;
        private TabPage tabBatchResults;
        private DataGridView dgvBatchResults;
        private ToolTip toolTip;
    }
}
