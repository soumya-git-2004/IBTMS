namespace IBTMS.Controls
{
    partial class BarcodeGeneratorControl
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            lblTitle = new Label();
            panelHeader = new Panel();
            grpConfig = new GroupBox();
            flowFields = new FlowLayoutPanel();
            btnGenerate = new Button();
            cmbCodeFormat = new ComboBox();
            lblFormat = new Label();
            txtDetails = new TextBox();
            lblDetails = new Label();
            cmbAssetType = new ComboBox();
            lblAsset = new Label();
            grpPreview = new GroupBox();
            btnPrint = new Button();
            btnSave = new Button();
            pnlCode = new Panel();
            picCode = new PictureBox();
            panelHeader.SuspendLayout();
            grpConfig.SuspendLayout();
            grpPreview.SuspendLayout();
            pnlCode.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picCode).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(14, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(399, 38);
            lblTitle.TabIndex = 2;
            lblTitle.Text = "Barcode & QR Code Generator";
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.Navy;
            panelHeader.Controls.Add(lblTitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(819, 70);
            panelHeader.TabIndex = 1;
            // 
            // grpConfig
            // 
            grpConfig.Controls.Add(flowFields);
            grpConfig.Controls.Add(btnGenerate);
            grpConfig.Controls.Add(cmbCodeFormat);
            grpConfig.Controls.Add(lblFormat);
            grpConfig.Controls.Add(txtDetails);
            grpConfig.Controls.Add(lblDetails);
            grpConfig.Controls.Add(cmbAssetType);
            grpConfig.Controls.Add(lblAsset);
            grpConfig.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            grpConfig.ForeColor = Color.Navy;
            grpConfig.Location = new Point(20, 85);
            grpConfig.Name = "grpConfig";
            grpConfig.Size = new Size(370, 355);
            grpConfig.TabIndex = 2;
            grpConfig.TabStop = false;
            grpConfig.Text = "Code Configuration";
            // 
            // flowFields
            // 
            flowFields.AutoScroll = true;
            flowFields.BackColor = Color.FromArgb(245, 248, 250);
            flowFields.BorderStyle = BorderStyle.FixedSingle;
            flowFields.FlowDirection = FlowDirection.TopDown;
            flowFields.Location = new Point(18, 85);
            flowFields.Name = "flowFields";
            flowFields.Padding = new Padding(5);
            flowFields.Size = new Size(330, 115);
            flowFields.TabIndex = 12;
            flowFields.WrapContents = false;
            flowFields.Visible = false;
            // 
            // btnGenerate
            // 
            btnGenerate.BackColor = Color.Navy;
            btnGenerate.FlatStyle = FlatStyle.Flat;
            btnGenerate.FlatAppearance.BorderSize = 0;
            btnGenerate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnGenerate.ForeColor = Color.White;
            btnGenerate.Location = new Point(18, 312);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(330, 34);
            btnGenerate.TabIndex = 8;
            btnGenerate.Text = "Generate Code Label";
            btnGenerate.UseVisualStyleBackColor = false;
            btnGenerate.Click += btnGenerate_Click;
            // 
            // cmbCodeFormat
            // 
            cmbCodeFormat.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCodeFormat.Font = new Font("Segoe UI", 9.5F);
            cmbCodeFormat.FormattingEnabled = true;
            cmbCodeFormat.Location = new Point(18, 275);
            cmbCodeFormat.Name = "cmbCodeFormat";
            cmbCodeFormat.Size = new Size(330, 29);
            cmbCodeFormat.TabIndex = 7;
            cmbCodeFormat.SelectedIndexChanged += cmbCodeFormat_SelectedIndexChanged;
            // 
            // lblFormat
            // 
            lblFormat.AutoSize = true;
            lblFormat.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblFormat.Location = new Point(18, 255);
            lblFormat.Name = "lblFormat";
            lblFormat.Size = new Size(116, 20);
            lblFormat.TabIndex = 6;
            lblFormat.Text = "Symbol Format:";
            // 
            // txtDetails
            // 
            txtDetails.Font = new Font("Segoe UI", 9.5F);
            txtDetails.Location = new Point(18, 225);
            txtDetails.Name = "txtDetails";
            txtDetails.Size = new Size(330, 29);
            txtDetails.TabIndex = 5;
            // 
            // lblDetails
            // 
            lblDetails.AutoSize = true;
            lblDetails.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblDetails.Location = new Point(18, 204);
            lblDetails.Name = "lblDetails";
            lblDetails.Size = new Size(141, 20);
            lblDetails.TabIndex = 4;
            lblDetails.Text = "Raw Value/Details:";
            // 
            // cmbAssetType
            // 
            cmbAssetType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAssetType.Font = new Font("Segoe UI", 9.5F);
            cmbAssetType.FormattingEnabled = true;
            cmbAssetType.Location = new Point(18, 52);
            cmbAssetType.Name = "cmbAssetType";
            cmbAssetType.Size = new Size(330, 29);
            cmbAssetType.TabIndex = 1;
            cmbAssetType.SelectedIndexChanged += cmbAssetType_SelectedIndexChanged;
            // 
            // lblAsset
            // 
            lblAsset.AutoSize = true;
            lblAsset.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblAsset.Location = new Point(18, 30);
            lblAsset.Name = "lblAsset";
            lblAsset.Size = new Size(119, 20);
            lblAsset.TabIndex = 0;
            lblAsset.Text = "Asset Category:";
            // 
            // grpPreview
            // 
            grpPreview.Controls.Add(btnPrint);
            grpPreview.Controls.Add(btnSave);
            grpPreview.Controls.Add(pnlCode);
            grpPreview.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            grpPreview.ForeColor = Color.Navy;
            grpPreview.Location = new Point(410, 85);
            grpPreview.Name = "grpPreview";
            grpPreview.Size = new Size(390, 355);
            grpPreview.TabIndex = 3;
            grpPreview.TabStop = false;
            grpPreview.Text = "Generated Label Preview";
            // 
            // btnPrint
            // 
            btnPrint.BackColor = Color.DodgerBlue;
            btnPrint.FlatStyle = FlatStyle.Flat;
            btnPrint.FlatAppearance.BorderSize = 0;
            btnPrint.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnPrint.ForeColor = Color.White;
            btnPrint.Location = new Point(205, 312);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(165, 34);
            btnPrint.TabIndex = 2;
            btnPrint.Text = "🖨️ Print Label";
            btnPrint.UseVisualStyleBackColor = false;
            btnPrint.Click += btnPrint_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.ForestGreen;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(20, 312);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(165, 34);
            btnSave.TabIndex = 1;
            btnSave.Text = "💾 Save Image";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // pnlCode
            // 
            pnlCode.BackColor = Color.White;
            pnlCode.BorderStyle = BorderStyle.FixedSingle;
            pnlCode.Controls.Add(picCode);
            pnlCode.Location = new Point(20, 25);
            pnlCode.Name = "pnlCode";
            pnlCode.Size = new Size(350, 273);
            pnlCode.TabIndex = 0;
            // 
            // picCode
            // 
            picCode.BackColor = Color.White;
            picCode.Dock = DockStyle.Fill;
            picCode.Location = new Point(0, 0);
            picCode.Name = "picCode";
            picCode.Size = new Size(348, 271);
            picCode.SizeMode = PictureBoxSizeMode.CenterImage;
            picCode.TabIndex = 0;
            picCode.TabStop = false;
            // 
            // BarcodeGeneratorControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(grpPreview);
            Controls.Add(grpConfig);
            Controls.Add(panelHeader);
            Name = "BarcodeGeneratorControl";
            Size = new Size(819, 449);
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            grpConfig.ResumeLayout(false);
            grpConfig.PerformLayout();
            grpPreview.ResumeLayout(false);
            pnlCode.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picCode).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Label lblTitle;
        private GroupBox grpConfig;
        private ComboBox cmbAssetType;
        private Label lblAsset;
        private ComboBox cmbCodeFormat;
        private Label lblFormat;
        private TextBox txtDetails;
        private Label lblDetails;
        private Button btnGenerate;
        private GroupBox grpPreview;
        private Panel pnlCode;
        private PictureBox picCode;
        private Button btnPrint;
        private Button btnSave;
        private FlowLayoutPanel flowFields;
    }
}
