using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Emgu.CV;
using Emgu.CV.Structure;
using IBTMS.Data;
using IBTMS.Services;

namespace IBTMS.Controls
{
    public partial class UserManagementControl : UserControl
    {
        private VideoCapture? _capture;
        private bool _isCameraRunning = false;
        private Mat? _lastFrame;
        private Rectangle _lastFace;
        private string _capturedFacePath = string.Empty;

        public UserManagementControl()
        {
            InitializeComponent();
            StyleControls();
            
            this.Disposed += (s, e) => StopCamera();
        }

        private void UserManagementControl_Load(object sender, EventArgs e)
        {
            RefreshData();
            cmbRole.SelectedIndex = 2;
        }

        private void StyleControls()
        {
            dgvUsers.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 244, 248);
            dgvUsers.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvUsers.DefaultCellStyle.SelectionBackColor = Color.DodgerBlue;
            dgvUsers.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvUsers.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgvUsers.RowTemplate.Height = 32;

            dgvUsers.ColumnHeadersDefaultCellStyle.BackColor = Color.Navy;
            dgvUsers.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvUsers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            dgvUsers.EnableHeadersVisualStyles = false;
        }

        public void RefreshData()
        {
            try
            {
                string sql = "SELECT Username, [Password], [UserRole], [FaceImagePath] FROM UserTable ORDER BY Username ASC";
                DataTable dt = DatabaseService.ExecuteQuery(sql);
                dgvUsers.DataSource = dt;

                if (dgvUsers.Columns.Count >= 4)
                {
                    dgvUsers.Columns[0].HeaderText = "Username";
                    dgvUsers.Columns[1].HeaderText = "Password";
                    dgvUsers.Columns[2].HeaderText = "User Role";
                    dgvUsers.Columns[3].HeaderText = "Face Photo Enrolled";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading users: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnStartCamera_Click(object sender, EventArgs e)
        {
            if (_isCameraRunning)
            {
                StopCamera();
            }
            else
            {
                StartCamera();
            }
        }

        private void StartCamera()
        {
            btnStartCamera.Text = "Starting...";
            btnStartCamera.Enabled = false;
            lblCameraStatus.Text = "Initializing camera...";
            lblCameraStatus.ForeColor = Color.Orange;

            System.Threading.Tasks.Task.Run(() =>
            {
                try
                {
                    var capture = new VideoCapture(0);

                    System.Threading.Thread.Sleep(500);

                    if (!capture.IsOpened)
                    {
                        capture.Dispose();
                        BeginInvoke(new Action(() =>
                        {
                            MessageBox.Show("Default camera (index 0) could not be opened. Check if it is connected or used by another application.", "Camera Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            btnStartCamera.Text = "Start Camera";
                            btnStartCamera.Enabled = true;
                            lblCameraStatus.Text = "Camera: Idle";
                            lblCameraStatus.ForeColor = Color.DimGray;
                        }));
                        return;
                    }

                    _capture = capture;
                    _capture.ImageGrabbed += ProcessFrame;
                    _capture.Start();
                    _isCameraRunning = true;

                    BeginInvoke(new Action(() =>
                    {
                        btnStartCamera.Text = "Stop Camera";
                        btnStartCamera.BackColor = Color.Firebrick;
                        btnStartCamera.Enabled = true;
                        lblCameraStatus.Text = "Scanning for Face...";
                        lblCameraStatus.ForeColor = Color.Orange;
                    }));
                }
                catch (Exception ex)
                {
                    try
                    {
                        BeginInvoke(new Action(() =>
                        {
                            MessageBox.Show($"Could not start camera: {ex.Message}", "Camera Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            btnStartCamera.Text = "Start Camera";
                            btnStartCamera.BackColor = Color.Navy;
                            btnStartCamera.Enabled = true;
                            lblCameraStatus.Text = "Camera: Idle";
                            lblCameraStatus.ForeColor = Color.DimGray;
                        }));
                    }
                    catch { }
                }
            });
        }

        private void StopCamera()
        {
            _isCameraRunning = false;
            if (_capture != null)
            {
                _capture.ImageGrabbed -= ProcessFrame;
                _capture.Stop();
                _capture.Dispose();
                _capture = null;
            }
            btnStartCamera.Text = "Start Camera";
            btnStartCamera.BackColor = Color.Navy;
            btnCaptureFace.Enabled = false;
            lblCameraStatus.Text = "Camera: Idle";
            lblCameraStatus.ForeColor = Color.DimGray;
            
            pbCamera.Image?.Dispose();
            pbCamera.Image = null;
        }

        private void ProcessFrame(object? sender, EventArgs e)
        {
            if (_capture == null || !_isCameraRunning) return;

            try
            {
                using Mat frame = new Mat();
                _capture.Retrieve(frame);
                if (frame.IsEmpty) return;

                Rectangle[] faces = FaceRecognitionService.DetectFaces(frame);

                using Mat displayFrame = frame.Clone();
                foreach (var face in faces)
                {
                    CvInvoke.Rectangle(displayFrame, face, new MCvScalar(0, 255, 0), 2);
                }

                Bitmap bmp = displayFrame.ToBitmap();

                Mat? frameClone = null;
                Rectangle firstFace = Rectangle.Empty;
                bool hasFaces = faces.Length > 0;
                if (hasFaces)
                {
                    frameClone = frame.Clone();
                    firstFace = faces[0];
                }

                if (IsHandleCreated && !IsDisposed)
                {
                    BeginInvoke(new Action(() =>
                    {
                        if (!_isCameraRunning || IsDisposed)
                        {
                            bmp.Dispose();
                            frameClone?.Dispose();
                            return;
                        }

                        pbCamera.Image?.Dispose();
                        pbCamera.Image = bmp;

                        if (hasFaces)
                        {
                            lblCameraStatus.Text = "Face Detected!";
                            lblCameraStatus.ForeColor = Color.ForestGreen;
                            btnCaptureFace.Enabled = true;

                            _lastFrame?.Dispose();
                            _lastFrame = frameClone;
                            _lastFace = firstFace;
                        }
                        else
                        {
                            lblCameraStatus.Text = "Scanning for Face...";
                            lblCameraStatus.ForeColor = Color.Orange;
                            btnCaptureFace.Enabled = false;
                        }
                    }));
                }
                else
                {
                    bmp.Dispose();
                    frameClone?.Dispose();
                }
            }
            catch (ObjectDisposedException) { }
            catch (InvalidOperationException) { }
            catch { }
        }

        private void btnCaptureFace_Click(object sender, EventArgs e)
        {
            if (_lastFrame == null || _lastFace.IsEmpty)
            {
                MessageBox.Show("No face detected to capture. Please adjust camera view.", "Capture Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using Mat faceMat = new Mat(_lastFrame, _lastFace);
                using Mat grayFace = new Mat();
                CvInvoke.CvtColor(faceMat, grayFace, Emgu.CV.CvEnum.ColorConversion.Bgr2Gray);

                string dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "CapturedFaces");
                if (!Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }

                string username = txtUsername.Text.Trim();
                if (string.IsNullOrEmpty(username))
                {
                    MessageBox.Show("Please enter a username FIRST before capturing the face photo.", "Username Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _capturedFacePath = Path.Combine(dir, $"{username}.jpg");
                
                grayFace.Save(_capturedFacePath);

                lblCameraStatus.Text = "Face Captured!";
                lblCameraStatus.ForeColor = Color.ForestGreen;
                MessageBox.Show("Face photo enrolled successfully!", "Facial Registry", MessageBoxButtons.OK, MessageBoxIcon.Information);
                StopCamera();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error cropping face: {ex.Message}", "Enrollment Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string role = cmbRole.SelectedItem?.ToString() ?? "Viewer";

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter both a username and password.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string checkSql = "SELECT COUNT(*) FROM UserTable WHERE Username = ?";
                int exists = Convert.ToInt32(DatabaseService.ExecuteScalar(checkSql, new OleDbParameter("?", username)) ?? 0);
                if (exists > 0)
                {
                    MessageBox.Show("This username is already taken. Please choose another.", "Duplicate Username", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string dbFacePath = string.Empty;
                if (!string.IsNullOrEmpty(_capturedFacePath))
                {
                    dbFacePath = Path.Combine("CapturedFaces", Path.GetFileName(_capturedFacePath));
                }

                string insertSql = "INSERT INTO UserTable (Username, [Password], [UserRole], [FaceImagePath]) VALUES (?, ?, ?, ?)";
                DatabaseService.ExecuteNonQuery(insertSql,
                    new OleDbParameter("?", username),
                    new OleDbParameter("?", password),
                    new OleDbParameter("?", role),
                    new OleDbParameter("?", string.IsNullOrEmpty(dbFacePath) ? (object)DBNull.Value : dbFacePath));

                FaceRecognitionService.Train();

                MessageBox.Show($"User '{username}' created successfully as '{role}'.", "User Created", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                txtUsername.Clear();
                txtPassword.Clear();
                cmbRole.SelectedIndex = 2;
                _capturedFacePath = string.Empty;
                RefreshData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating user: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteUser_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a user record from the grid to delete.", "No selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string selectedUser = dgvUsers.SelectedRows[0].Cells["Username"].Value?.ToString() ?? string.Empty;
            if (string.IsNullOrEmpty(selectedUser)) return;

            if (selectedUser.Equals(Session.Username, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("You cannot delete your own logged-in account.", "Delete Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvUsers.SelectedRows[0].Cells["UserRole"].Value?.ToString() == "Admin")
            {
                string adminCountSql = "SELECT COUNT(*) FROM UserTable WHERE [UserRole] = 'Admin'";
                int adminCount = Convert.ToInt32(DatabaseService.ExecuteScalar(adminCountSql) ?? 0);
                if (adminCount <= 1)
                {
                    MessageBox.Show("Cannot delete the last remaining Admin account.", "Delete Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            DialogResult confirm = MessageBox.Show(
                $"Are you sure you want to permanently delete user account '{selectedUser}'?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    string deleteSql = "DELETE FROM UserTable WHERE Username = ?";
                    DatabaseService.ExecuteNonQuery(deleteSql, new OleDbParameter("?", selectedUser));
                    FaceRecognitionService.Train();

                    RefreshData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting user: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
