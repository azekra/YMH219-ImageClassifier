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
            pnlActions = new Panel();
            btnExportResults = new Button();
            btnPredictFolder = new Button();
            btnSelectImage = new Button();
            btnTrainModel = new Button();
            statusStrip = new StatusStrip();
            lblStatus = new ToolStripStatusLabel();
            progressBar = new ToolStripProgressBar();
            splitMain = new SplitContainer();
            picPreview = new PictureBox();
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
            pnlActions.SuspendLayout();
            statusStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
            splitMain.Panel1.SuspendLayout();
            splitMain.Panel2.SuspendLayout();
            splitMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picPreview).BeginInit();
            tabResults.SuspendLayout();
            tabClassScores.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvClassScores).BeginInit();
            tabBatchResults.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBatchResults).BeginInit();
            grpPrediction.SuspendLayout();
            SuspendLayout();
            // 
            // pnlActions
            // 
            pnlActions.Controls.Add(btnExportResults);
            pnlActions.Controls.Add(btnPredictFolder);
            pnlActions.Controls.Add(btnSelectImage);
            pnlActions.Controls.Add(btnTrainModel);
            pnlActions.Dock = DockStyle.Top;
            pnlActions.Location = new Point(0, 0);
            pnlActions.Name = "pnlActions";
            pnlActions.Padding = new Padding(12, 10, 12, 10);
            pnlActions.Size = new Size(960, 56);
            pnlActions.TabIndex = 0;
            // 
            // btnTrainModel
            // 
            btnTrainModel.Location = new Point(12, 11);
            btnTrainModel.Name = "btnTrainModel";
            btnTrainModel.Size = new Size(180, 34);
            btnTrainModel.TabIndex = 0;
            btnTrainModel.Text = "Model Eğit (Klasör Seç)";
            btnTrainModel.UseVisualStyleBackColor = true;
            btnTrainModel.Click += btnTrainModel_Click;
            // 
            // btnSelectImage
            // 
            btnSelectImage.Location = new Point(202, 11);
            btnSelectImage.Name = "btnSelectImage";
            btnSelectImage.Size = new Size(150, 34);
            btnSelectImage.TabIndex = 1;
            btnSelectImage.Text = "Görüntü Seç";
            btnSelectImage.UseVisualStyleBackColor = true;
            btnSelectImage.Click += btnSelectImage_Click;
            // 
            // btnPredictFolder
            // 
            btnPredictFolder.Location = new Point(362, 11);
            btnPredictFolder.Name = "btnPredictFolder";
            btnPredictFolder.Size = new Size(180, 34);
            btnPredictFolder.TabIndex = 2;
            btnPredictFolder.Text = "Toplu Tahmin (Klasör)";
            btnPredictFolder.UseVisualStyleBackColor = true;
            btnPredictFolder.Click += btnPredictFolder_Click;
            // 
            // btnExportResults
            // 
            btnExportResults.Location = new Point(552, 11);
            btnExportResults.Name = "btnExportResults";
            btnExportResults.Size = new Size(150, 34);
            btnExportResults.TabIndex = 3;
            btnExportResults.Text = "Sonuçları Kaydet";
            btnExportResults.UseVisualStyleBackColor = true;
            btnExportResults.Click += btnExportResults_Click;
            // 
            // statusStrip
            // 
            statusStrip.Items.AddRange(new ToolStripItem[] { lblStatus, progressBar });
            statusStrip.Location = new Point(0, 618);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(960, 22);
            statusStrip.TabIndex = 1;
            statusStrip.Text = "statusStrip";
            // 
            // lblStatus
            // 
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(843, 17);
            lblStatus.Spring = true;
            lblStatus.Text = "Hazır.";
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // progressBar
            // 
            progressBar.MarqueeAnimationSpeed = 30;
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(100, 16);
            progressBar.Style = ProgressBarStyle.Marquee;
            progressBar.Visible = false;
            // 
            // splitMain
            // 
            splitMain.Dock = DockStyle.Fill;
            splitMain.Location = new Point(0, 56);
            splitMain.Name = "splitMain";
            splitMain.Padding = new Padding(12, 4, 12, 12);
            // 
            // splitMain.Panel1
            // 
            splitMain.Panel1.Controls.Add(picPreview);
            // 
            // splitMain.Panel2
            // 
            splitMain.Panel2.Controls.Add(tabResults);
            splitMain.Panel2.Controls.Add(grpPrediction);
            splitMain.Size = new Size(960, 562);
            splitMain.SplitterDistance = 390;
            splitMain.TabIndex = 2;
            // 
            // picPreview
            // 
            picPreview.BackColor = Color.WhiteSmoke;
            picPreview.BorderStyle = BorderStyle.FixedSingle;
            picPreview.Dock = DockStyle.Fill;
            picPreview.Location = new Point(0, 0);
            picPreview.Name = "picPreview";
            picPreview.Size = new Size(378, 546);
            picPreview.SizeMode = PictureBoxSizeMode.Zoom;
            picPreview.TabIndex = 0;
            picPreview.TabStop = false;
            // 
            // tabResults
            // 
            tabResults.Controls.Add(tabClassScores);
            tabResults.Controls.Add(tabBatchResults);
            tabResults.Dock = DockStyle.Fill;
            tabResults.Location = new Point(0, 95);
            tabResults.Name = "tabResults";
            tabResults.SelectedIndex = 0;
            tabResults.Size = new Size(542, 451);
            tabResults.TabIndex = 1;
            // 
            // tabClassScores
            // 
            tabClassScores.Controls.Add(dgvClassScores);
            tabClassScores.Location = new Point(4, 24);
            tabClassScores.Name = "tabClassScores";
            tabClassScores.Padding = new Padding(4);
            tabClassScores.Size = new Size(534, 423);
            tabClassScores.TabIndex = 0;
            tabClassScores.Text = "Sınıf Skorları";
            tabClassScores.UseVisualStyleBackColor = true;
            // 
            // dgvClassScores
            // 
            dgvClassScores.AllowUserToAddRows = false;
            dgvClassScores.AllowUserToDeleteRows = false;
            dgvClassScores.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvClassScores.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvClassScores.Dock = DockStyle.Fill;
            dgvClassScores.Location = new Point(4, 4);
            dgvClassScores.Name = "dgvClassScores";
            dgvClassScores.ReadOnly = true;
            dgvClassScores.RowHeadersVisible = false;
            dgvClassScores.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClassScores.Size = new Size(526, 415);
            dgvClassScores.TabIndex = 0;
            // 
            // tabBatchResults
            // 
            tabBatchResults.Controls.Add(dgvBatchResults);
            tabBatchResults.Location = new Point(4, 24);
            tabBatchResults.Name = "tabBatchResults";
            tabBatchResults.Padding = new Padding(4);
            tabBatchResults.Size = new Size(534, 423);
            tabBatchResults.TabIndex = 1;
            tabBatchResults.Text = "Toplu Tahmin Sonuçları";
            tabBatchResults.UseVisualStyleBackColor = true;
            // 
            // dgvBatchResults
            // 
            dgvBatchResults.AllowUserToAddRows = false;
            dgvBatchResults.AllowUserToDeleteRows = false;
            dgvBatchResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBatchResults.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBatchResults.Dock = DockStyle.Fill;
            dgvBatchResults.Location = new Point(4, 4);
            dgvBatchResults.Name = "dgvBatchResults";
            dgvBatchResults.ReadOnly = true;
            dgvBatchResults.RowHeadersVisible = false;
            dgvBatchResults.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBatchResults.Size = new Size(526, 415);
            dgvBatchResults.TabIndex = 0;
            // 
            // grpPrediction
            // 
            grpPrediction.Controls.Add(lblConfidenceValue);
            grpPrediction.Controls.Add(lblConfidenceTitle);
            grpPrediction.Controls.Add(lblPredictedLabelValue);
            grpPrediction.Controls.Add(lblPredictedLabelTitle);
            grpPrediction.Dock = DockStyle.Top;
            grpPrediction.Location = new Point(0, 0);
            grpPrediction.Name = "grpPrediction";
            grpPrediction.Size = new Size(542, 95);
            grpPrediction.TabIndex = 0;
            grpPrediction.TabStop = false;
            grpPrediction.Text = "Tahmin Özeti";
            // 
            // lblPredictedLabelTitle
            // 
            lblPredictedLabelTitle.AutoSize = true;
            lblPredictedLabelTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPredictedLabelTitle.Location = new Point(14, 28);
            lblPredictedLabelTitle.Name = "lblPredictedLabelTitle";
            lblPredictedLabelTitle.Size = new Size(165, 17);
            lblPredictedLabelTitle.TabIndex = 0;
            lblPredictedLabelTitle.Text = "Tahmin Edilen Kategori:";
            // 
            // lblPredictedLabelValue
            // 
            lblPredictedLabelValue.AutoSize = true;
            lblPredictedLabelValue.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPredictedLabelValue.ForeColor = Color.DarkBlue;
            lblPredictedLabelValue.Location = new Point(190, 27);
            lblPredictedLabelValue.Name = "lblPredictedLabelValue";
            lblPredictedLabelValue.Size = new Size(15, 19);
            lblPredictedLabelValue.TabIndex = 1;
            lblPredictedLabelValue.Text = "-";
            // 
            // lblConfidenceTitle
            // 
            lblConfidenceTitle.AutoSize = true;
            lblConfidenceTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblConfidenceTitle.Location = new Point(14, 58);
            lblConfidenceTitle.Name = "lblConfidenceTitle";
            lblConfidenceTitle.Size = new Size(109, 17);
            lblConfidenceTitle.TabIndex = 2;
            lblConfidenceTitle.Text = "Güven Skoru %:";
            // 
            // lblConfidenceValue
            // 
            lblConfidenceValue.AutoSize = true;
            lblConfidenceValue.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblConfidenceValue.ForeColor = Color.DarkGreen;
            lblConfidenceValue.Location = new Point(190, 57);
            lblConfidenceValue.Name = "lblConfidenceValue";
            lblConfidenceValue.Size = new Size(15, 19);
            lblConfidenceValue.TabIndex = 3;
            lblConfidenceValue.Text = "-";
            // 
            // Form1
            // 
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(960, 640);
            Controls.Add(splitMain);
            Controls.Add(statusStrip);
            Controls.Add(pnlActions);
            MinimumSize = new Size(820, 560);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "YMH219 - ML.NET Görüntü Sınıflandırıcı";
            Load += Form1_Load;
            pnlActions.ResumeLayout(false);
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            splitMain.Panel1.ResumeLayout(false);
            splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
            splitMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picPreview).EndInit();
            tabResults.ResumeLayout(false);
            tabClassScores.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvClassScores).EndInit();
            tabBatchResults.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBatchResults).EndInit();
            grpPrediction.ResumeLayout(false);
            grpPrediction.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlActions;
        private Button btnTrainModel;
        private Button btnSelectImage;
        private Button btnPredictFolder;
        private Button btnExportResults;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblStatus;
        private ToolStripProgressBar progressBar;
        private SplitContainer splitMain;
        private PictureBox picPreview;
        private GroupBox grpPrediction;
        private Label lblPredictedLabelTitle;
        private Label lblPredictedLabelValue;
        private Label lblConfidenceTitle;
        private Label lblConfidenceValue;
        private TabControl tabResults;
        private TabPage tabClassScores;
        private DataGridView dgvClassScores;
        private TabPage tabBatchResults;
        private DataGridView dgvBatchResults;
    }
}
