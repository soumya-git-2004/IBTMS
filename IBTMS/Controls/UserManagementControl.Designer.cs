namespace IBTMS.Controls
{
    partial class UserManagementControl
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
            panelHeader = new Panel();
            lblSubtitle = new Label();
            lblTitle = new Label();
            dgvUsers = new DataGridView();
            panelAddUser = new Panel();
            lblCameraStatus = new Label();
            btnCaptureFace = new Button();
            btnStartCamera = new Button();
            pbCamera = new PictureBox();
            btnDeleteUser = new Button();
            btnAddUser = new Button();
            cmbRole = new ComboBox();
            lblRole = new Label();
            txtPassword = new TextBox();
            lblPassword = new Label();
            txtUsername = new TextBox();
            lblUsername = new Label();
            lblAddTitle = new Label();
            panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            panelAddUser.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbCamera).BeginInit();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.Navy;
            panelHeader.Controls.Add(lblSubtitle);
            panelHeader.Controls.Add(lblTitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(819, 70);
            panelHeader.TabIndex = 0;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblSubtitle.ForeColor = Color.LightSteelBlue;
            lblSubtitle.Location = new Point(18, 41);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(393, 23);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Create and manage system user credentials and roles";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(14, 4);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(251, 38);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "User Management";
            // 
            // dgvUsers
            // 
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.AllowUserToDeleteRows = false;
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsers.BackgroundColor = Color.White;
            dgvUsers.BorderStyle = BorderStyle.None;
            dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsers.Dock = DockStyle.Left;
            dgvUsers.Location = new Point(0, 70);
            dgvUsers.MultiSelect = false;
            dgvUsers.Name = "dgvUsers";
            dgvUsers.ReadOnly = true;
            dgvUsers.RowHeadersVisible = false;
            dgvUsers.RowHeadersWidth = 51;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.Size = new Size(400, 385);
            dgvUsers.TabIndex = 1;
            // 
            // panelAddUser
            // 
            panelAddUser.BackColor = Color.White;
            panelAddUser.Controls.Add(lblCameraStatus);
            panelAddUser.Controls.Add(btnCaptureFace);
            panelAddUser.Controls.Add(btnStartCamera);
            panelAddUser.Controls.Add(pbCamera);
            panelAddUser.Controls.Add(btnDeleteUser);
            panelAddUser.Controls.Add(btnAddUser);
            panelAddUser.Controls.Add(cmbRole);
            panelAddUser.Controls.Add(lblRole);
            panelAddUser.Controls.Add(txtPassword);
            panelAddUser.Controls.Add(lblPassword);
            panelAddUser.Controls.Add(txtUsername);
            panelAddUser.Controls.Add(lblUsername);
            panelAddUser.Controls.Add(lblAddTitle);
            panelAddUser.Dock = DockStyle.Fill;
            panelAddUser.Location = new Point(400, 70);
            panelAddUser.Name = "panelAddUser";
            panelAddUser.Size = new Size(419, 385);
            panelAddUser.TabIndex = 2;
            // 
            // lblCameraStatus
            // 
            lblCameraStatus.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic);
            lblCameraStatus.ForeColor = Color.DimGray;
            lblCameraStatus.Location = new Point(220, 310);
            lblCameraStatus.Name = "lblCameraStatus";
            lblCameraStatus.Size = new Size(175, 20);
            lblCameraStatus.TabIndex = 12;
            lblCameraStatus.Text = "Camera: Idle";
            lblCameraStatus.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnCaptureFace
            // 
            btnCaptureFace.BackColor = Color.DodgerBlue;
            btnCaptureFace.Enabled = false;
            btnCaptureFace.FlatAppearance.BorderSize = 0;
            btnCaptureFace.FlatStyle = FlatStyle.Flat;
            btnCaptureFace.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnCaptureFace.ForeColor = Color.White;
            btnCaptureFace.Location = new Point(220, 270);
            btnCaptureFace.Name = "btnCaptureFace";
            btnCaptureFace.Size = new Size(175, 30);
            btnCaptureFace.TabIndex = 11;
            btnCaptureFace.Text = "Capture Face";
            btnCaptureFace.UseVisualStyleBackColor = false;
            btnCaptureFace.Click += btnCaptureFace_Click;
            // 
            // btnStartCamera
            // 
            btnStartCamera.BackColor = Color.Navy;
            btnStartCamera.FlatAppearance.BorderSize = 0;
            btnStartCamera.FlatStyle = FlatStyle.Flat;
            btnStartCamera.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnStartCamera.ForeColor = Color.White;
            btnStartCamera.Location = new Point(220, 230);
            btnStartCamera.Name = "btnStartCamera";
            btnStartCamera.Size = new Size(175, 30);
            btnStartCamera.TabIndex = 10;
            btnStartCamera.Text = "Start Camera";
            btnStartCamera.UseVisualStyleBackColor = false;
            btnStartCamera.Click += btnStartCamera_Click;
            // 
            // pbCamera
            // 
            pbCamera.BackColor = Color.LightGray;
            pbCamera.BorderStyle = BorderStyle.FixedSingle;
            pbCamera.Location = new Point(220, 45);
            pbCamera.Name = "pbCamera";
            pbCamera.Size = new Size(175, 175);
            pbCamera.SizeMode = PictureBoxSizeMode.Zoom;
            pbCamera.TabIndex = 9;
            pbCamera.TabStop = false;
            // 
            // btnDeleteUser
            // 
            btnDeleteUser.BackColor = Color.Firebrick;
            btnDeleteUser.FlatAppearance.BorderSize = 0;
            btnDeleteUser.FlatStyle = FlatStyle.Flat;
            btnDeleteUser.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnDeleteUser.ForeColor = Color.White;
            btnDeleteUser.Location = new Point(20, 320);
            btnDeleteUser.Name = "btnDeleteUser";
            btnDeleteUser.Size = new Size(180, 35);
            btnDeleteUser.TabIndex = 8;
            btnDeleteUser.Text = "Delete User";
            btnDeleteUser.UseVisualStyleBackColor = false;
            btnDeleteUser.Click += btnDeleteUser_Click;
            // 
            // btnAddUser
            // 
            btnAddUser.BackColor = Color.ForestGreen;
            btnAddUser.FlatAppearance.BorderSize = 0;
            btnAddUser.FlatStyle = FlatStyle.Flat;
            btnAddUser.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnAddUser.ForeColor = Color.White;
            btnAddUser.Location = new Point(20, 275);
            btnAddUser.Name = "btnAddUser";
            btnAddUser.Size = new Size(180, 35);
            btnAddUser.TabIndex = 7;
            btnAddUser.Text = "Create User";
            btnAddUser.UseVisualStyleBackColor = false;
            btnAddUser.Click += btnAddUser_Click;
            // 
            // cmbRole
            // 
            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRole.Font = new Font("Segoe UI", 10F);
            cmbRole.FormattingEnabled = true;
            cmbRole.Items.AddRange(new object[] { "Admin", "Operator", "Viewer" });
            cmbRole.Location = new Point(20, 210);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new Size(180, 31);
            cmbRole.TabIndex = 6;
            // 
            // lblRole
            // 
            lblRole.AutoSize = true;
            lblRole.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblRole.ForeColor = Color.FromArgb(64, 64, 64);
            lblRole.Location = new Point(20, 185);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(88, 23);
            lblRole.TabIndex = 5;
            lblRole.Text = "User Role:";
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Segoe UI", 10F);
            txtPassword.Location = new Point(20, 140);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(180, 30);
            txtPassword.TabIndex = 4;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblPassword.ForeColor = Color.FromArgb(64, 64, 64);
            lblPassword.Location = new Point(20, 115);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(85, 23);
            lblPassword.TabIndex = 3;
            lblPassword.Text = "Password:";
            // 
            // txtUsername
            // 
            txtUsername.Font = new Font("Segoe UI", 10F);
            txtUsername.Location = new Point(20, 70);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(180, 30);
            txtUsername.TabIndex = 2;
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblUsername.ForeColor = Color.FromArgb(64, 64, 64);
            lblUsername.Location = new Point(20, 45);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(91, 23);
            lblUsername.TabIndex = 1;
            lblUsername.Text = "Username:";
            // 
            // lblAddTitle
            // 
            lblAddTitle.AutoSize = true;
            lblAddTitle.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAddTitle.ForeColor = Color.Navy;
            lblAddTitle.Location = new Point(20, 10);
            lblAddTitle.Name = "lblAddTitle";
            lblAddTitle.Size = new Size(142, 28);
            lblAddTitle.TabIndex = 0;
            lblAddTitle.Text = "Add New User";
            // 
            // UserManagementControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panelAddUser);
            Controls.Add(dgvUsers);
            Controls.Add(panelHeader);
            Name = "UserManagementControl";
            Size = new Size(819, 455);
            Load += UserManagementControl_Load;
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            panelAddUser.ResumeLayout(false);
            panelAddUser.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbCamera).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Label lblSubtitle;
        private Label lblTitle;
        private DataGridView dgvUsers;
        private Panel panelAddUser;
        private Button btnDeleteUser;
        private Button btnAddUser;
        private ComboBox cmbRole;
        private Label lblRole;
        private TextBox txtPassword;
        private Label lblPassword;
        private TextBox txtUsername;
        private Label lblUsername;
        private Label lblAddTitle;
        private Label lblCameraStatus;
        private Button btnCaptureFace;
        private Button btnStartCamera;
        private PictureBox pbCamera;
    }
}
