namespace IBTMS.Forms
{
    partial class FaceLoginForm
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
            lblTitle = new Label();
            pbCamera = new PictureBox();
            lblStatus = new Label();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)pbCamera).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Navy;
            lblTitle.Location = new Point(20, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(168, 31);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Facial Login ID";
            // 
            // pbCamera
            // 
            pbCamera.BackColor = Color.LightGray;
            pbCamera.BorderStyle = BorderStyle.FixedSingle;
            pbCamera.Location = new Point(35, 60);
            pbCamera.Name = "pbCamera";
            pbCamera.Size = new Size(280, 280);
            pbCamera.SizeMode = PictureBoxSizeMode.Zoom;
            pbCamera.TabIndex = 1;
            pbCamera.TabStop = false;
            // 
            // lblStatus
            // 
            lblStatus.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblStatus.ForeColor = Color.DimGray;
            lblStatus.Location = new Point(20, 355);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(310, 25);
            lblStatus.TabIndex = 2;
            lblStatus.Text = "Initializing camera...";
            lblStatus.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Firebrick;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(125, 395);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(100, 30);
            btnCancel.TabIndex = 3;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // FaceLoginForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightBlue;
            ClientSize = new Size(350, 440);
            Controls.Add(btnCancel);
            Controls.Add(lblStatus);
            Controls.Add(pbCamera);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FaceLoginForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Facial Verification";
            Load += FaceLoginForm_Load;
            ((System.ComponentModel.ISupportInitialize)pbCamera).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private PictureBox pbCamera;
        private Label lblStatus;
        private Button btnCancel;
    }
}
