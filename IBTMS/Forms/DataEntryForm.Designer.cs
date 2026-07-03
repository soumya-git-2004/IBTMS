namespace IBTMS.Forms
{
    partial class DataEntryForm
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
            panelHeader = new Panel();
            btnHeaderScan = new Button();
            lblTitle = new Label();
            panelButtons = new Panel();
            btnCancel = new Button();
            btnSave = new Button();
            flowPanel = new FlowLayoutPanel();
            panelHeader.SuspendLayout();
            panelButtons.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.Navy;
            panelHeader.Controls.Add(btnHeaderScan);
            panelHeader.Controls.Add(lblTitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(500, 60);
            panelHeader.TabIndex = 0;
            // 
            // btnHeaderScan
            // 
            btnHeaderScan.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnHeaderScan.BackColor = Color.DodgerBlue;
            btnHeaderScan.FlatStyle = FlatStyle.Flat;
            btnHeaderScan.FlatAppearance.BorderSize = 0;
            btnHeaderScan.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnHeaderScan.ForeColor = Color.White;
            btnHeaderScan.Location = new Point(350, 12);
            btnHeaderScan.Name = "btnHeaderScan";
            btnHeaderScan.Size = new Size(130, 35);
            btnHeaderScan.TabIndex = 2;
            btnHeaderScan.Text = "📷 Scan Code";
            btnHeaderScan.UseVisualStyleBackColor = false;
            btnHeaderScan.Click += btnHeaderScan_Click;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(14, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(181, 31);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Manage Record";
            // 
            // panelButtons
            // 
            panelButtons.BackColor = Color.FromArgb(235, 240, 245);
            panelButtons.Controls.Add(btnCancel);
            panelButtons.Controls.Add(btnSave);
            panelButtons.Dock = DockStyle.Bottom;
            panelButtons.Location = new Point(0, 503);
            panelButtons.Name = "panelButtons";
            panelButtons.Size = new Size(500, 60);
            panelButtons.TabIndex = 1;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCancel.BackColor = Color.DarkGray;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(350, 12);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(120, 35);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSave.BackColor = Color.ForestGreen;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(210, 12);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(120, 35);
            btnSave.TabIndex = 0;
            btnSave.Text = "Save Record";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // flowPanel
            // 
            flowPanel.AutoScroll = true;
            flowPanel.Dock = DockStyle.Fill;
            flowPanel.FlowDirection = FlowDirection.TopDown;
            flowPanel.Location = new Point(0, 60);
            flowPanel.Name = "flowPanel";
            flowPanel.Padding = new Padding(20);
            flowPanel.Size = new Size(500, 443);
            flowPanel.TabIndex = 2;
            flowPanel.WrapContents = false;
            // 
            // DataEntryForm
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(500, 563);
            Controls.Add(flowPanel);
            Controls.Add(panelButtons);
            Controls.Add(panelHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "DataEntryForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Record Form";
            Load += DataEntryForm_Load;
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Label lblTitle;
        private Panel panelButtons;
        private Button btnCancel;
        private Button btnSave;
        private FlowLayoutPanel flowPanel;
        private Button btnHeaderScan;
    }
}
