namespace IBTMS.Forms
{
    partial class DeviceScannerForm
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            panelHeader = new Panel();
            lblTitle = new Label();
            panelButtons = new Panel();
            btnCancel = new Button();
            pnlContent = new Panel();
            lblStatus = new Label();
            pnlVisualizer = new Panel();
            lblLaserLine = new Label();
            lblVisualizerText = new Label();
            grpWedge = new GroupBox();
            txtWedgeInput = new TextBox();
            lblWedgeHelp = new Label();
            cmbDevices = new ComboBox();
            lblDevice = new Label();
            tmrLaser = new System.Windows.Forms.Timer(components);
            tmrRipples = new System.Windows.Forms.Timer(components);
            panelHeader.SuspendLayout();
            panelButtons.SuspendLayout();
            pnlContent.SuspendLayout();
            pnlVisualizer.SuspendLayout();
            grpWedge.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.Navy;
            panelHeader.Controls.Add(lblTitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(680, 55);
            panelHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(14, 13);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(244, 28);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Scanner Interface Device";
            // 
            // panelButtons
            // 
            panelButtons.BackColor = Color.FromArgb(235, 240, 245);
            panelButtons.Controls.Add(btnCancel);
            panelButtons.Dock = DockStyle.Bottom;
            panelButtons.Location = new Point(0, 415);
            panelButtons.Name = "panelButtons";
            panelButtons.Size = new Size(680, 50);
            panelButtons.TabIndex = 1;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCancel.BackColor = Color.DarkGray;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(550, 8);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(115, 33);
            btnCancel.TabIndex = 0;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.White;
            pnlContent.Controls.Add(lblStatus);
            pnlContent.Controls.Add(pnlVisualizer);
            pnlContent.Controls.Add(grpWedge);
            pnlContent.Controls.Add(cmbDevices);
            pnlContent.Controls.Add(lblDevice);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(0, 55);
            pnlContent.Name = "pnlContent";
            pnlContent.Padding = new Padding(15);
            pnlContent.Size = new Size(680, 360);
            pnlContent.TabIndex = 2;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblStatus.ForeColor = Color.ForestGreen;
            lblStatus.Location = new Point(18, 51);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(130, 20);
            lblStatus.TabIndex = 6;
            lblStatus.Text = "Device Status: Ready";
            // 
            // pnlVisualizer
            // 
            pnlVisualizer.BackColor = Color.FromArgb(30, 30, 30);
            pnlVisualizer.BorderStyle = BorderStyle.Fixed3D;
            pnlVisualizer.Controls.Add(lblLaserLine);
            pnlVisualizer.Controls.Add(lblVisualizerText);
            pnlVisualizer.Location = new Point(345, 18);
            pnlVisualizer.Name = "pnlVisualizer";
            pnlVisualizer.Size = new Size(317, 324);
            pnlVisualizer.TabIndex = 5;
            pnlVisualizer.Paint += pnlVisualizer_Paint;
            // 
            // lblLaserLine
            // 
            lblLaserLine.BackColor = Color.Red;
            lblLaserLine.Location = new Point(10, 150);
            lblLaserLine.Name = "lblLaserLine";
            lblLaserLine.Size = new Size(295, 3);
            lblLaserLine.TabIndex = 1;
            // 
            // lblVisualizerText
            // 
            lblVisualizerText.Dock = DockStyle.Fill;
            lblVisualizerText.Font = new Font("Consolas", 10F, FontStyle.Bold);
            lblVisualizerText.ForeColor = Color.Lime;
            lblVisualizerText.Location = new Point(0, 0);
            lblVisualizerText.Name = "lblVisualizerText";
            lblVisualizerText.Size = new Size(313, 320);
            lblVisualizerText.TabIndex = 0;
            lblVisualizerText.Text = "DEVICE ACTIVE\r\nPLACE TAG IN RANGE";
            lblVisualizerText.TextAlign = ContentAlignment.BottomCenter;
            // 
            // grpWedge
            // 
            grpWedge.Controls.Add(txtWedgeInput);
            grpWedge.Controls.Add(lblWedgeHelp);
            grpWedge.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            grpWedge.Location = new Point(18, 80);
            grpWedge.Name = "grpWedge";
            grpWedge.Size = new Size(310, 262);
            grpWedge.TabIndex = 4;
            grpWedge.TabStop = false;
            grpWedge.Text = "Hardware Scanner Input (Wedge)";
            // 
            // txtWedgeInput
            // 
            txtWedgeInput.Font = new Font("Segoe UI", 10F);
            txtWedgeInput.Location = new Point(12, 140);
            txtWedgeInput.Name = "txtWedgeInput";
            txtWedgeInput.Size = new Size(286, 30);
            txtWedgeInput.TabIndex = 1;
            txtWedgeInput.KeyDown += txtWedgeInput_KeyDown;
            // 
            // lblWedgeHelp
            // 
            lblWedgeHelp.Font = new Font("Segoe UI", 8.5F);
            lblWedgeHelp.ForeColor = Color.Gray;
            lblWedgeHelp.Location = new Point(12, 35);
            lblWedgeHelp.Name = "lblWedgeHelp";
            lblWedgeHelp.Size = new Size(286, 90);
            lblWedgeHelp.TabIndex = 0;
            lblWedgeHelp.Text = "Hardware scanning wedge active.\r\n\r\nTo scan, connect your barcode/RFID reader via USB or Serial. Focus the text box below and pull the trigger on your scanner. The tag details will be read automatically.";
            // 
            // cmbDevices
            // 
            cmbDevices.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDevices.Font = new Font("Segoe UI", 9.5F);
            cmbDevices.FormattingEnabled = true;
            cmbDevices.Location = new Point(115, 18);
            cmbDevices.Name = "cmbDevices";
            cmbDevices.Size = new Size(213, 29);
            cmbDevices.TabIndex = 1;
            cmbDevices.SelectedIndexChanged += cmbDevices_SelectedIndexChanged;
            // 
            // lblDevice
            // 
            lblDevice.AutoSize = true;
            lblDevice.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblDevice.Location = new Point(18, 21);
            lblDevice.Name = "lblDevice";
            lblDevice.Size = new Size(97, 21);
            lblDevice.TabIndex = 0;
            lblDevice.Text = "Scan Device:";
            // 
            // tmrLaser
            // 
            tmrLaser.Interval = 30;
            tmrLaser.Tick += tmrLaser_Tick;
            // 
            // tmrRipples
            // 
            tmrRipples.Interval = 100;
            tmrRipples.Tick += tmrRipples_Tick;
            // 
            // DeviceScannerForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(680, 465);
            Controls.Add(pnlContent);
            Controls.Add(panelButtons);
            Controls.Add(panelHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "DeviceScannerForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Select and Use Scan Input";
            Load += DeviceScannerForm_Load;
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelButtons.ResumeLayout(false);
            pnlContent.ResumeLayout(false);
            pnlContent.PerformLayout();
            pnlVisualizer.ResumeLayout(false);
            grpWedge.ResumeLayout(false);
            grpWedge.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Label lblTitle;
        private Panel panelButtons;
        private Button btnCancel;
        private Panel pnlContent;
        private Label lblDevice;
        private ComboBox cmbDevices;
        private GroupBox grpWedge;
        private TextBox txtWedgeInput;
        private Label lblWedgeHelp;
        private Panel pnlVisualizer;
        private Label lblVisualizerText;
        private Label lblLaserLine;
        private Label lblStatus;
        private System.Windows.Forms.Timer tmrLaser;
        private System.Windows.Forms.Timer tmrRipples;
    }
}
