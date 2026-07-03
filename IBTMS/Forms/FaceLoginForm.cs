using System;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Emgu.CV;
using Emgu.CV.Structure;
using IBTMS.Data;
using IBTMS.Services;

namespace IBTMS.Forms
{
    public partial class FaceLoginForm : Form
    {
        private VideoCapture? _capture;
        private bool _isCameraRunning = false;
        private int _detectionCount = 0;
        private string _recognizedUser = string.Empty;
        private string _recognizedRole = string.Empty;

        public FaceLoginForm()
        {
            InitializeComponent();
            
            this.Disposed += (s, e) => StopCamera();
        }

        private void FaceLoginForm_Load(object sender, EventArgs e)
        {
            bool trained = FaceRecognitionService.Train();
            if (!trained)
            {
                MessageBox.Show("No user face profiles are enrolled in the system. Admin must enroll a face photo first.", "Face Recognition Model", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }

            StartCamera();
        }

        private void StartCamera()
        {
            lblStatus.Text = "Initializing camera...";
            lblStatus.ForeColor = Color.Orange;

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
                            DialogResult = DialogResult.Cancel;
                            Close();
                        }));
                        return;
                    }

                    _capture = capture;
                    _capture.ImageGrabbed += ProcessFrame;
                    _capture.Start();
                    _isCameraRunning = true;

                    BeginInvoke(new Action(() =>
                    {
                        lblStatus.Text = "Position your face in front of the camera...";
                        lblStatus.ForeColor = Color.Navy;
                    }));
                }
                catch (Exception ex)
                {
                    try
                    {
                        BeginInvoke(new Action(() =>
                        {
                            MessageBox.Show($"Unable to initialize webcam: {ex.Message}", "Camera Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            DialogResult = DialogResult.Cancel;
                            Close();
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

                string recognizedUser = string.Empty;
                double recognizedConfidence = double.MaxValue;
                bool hasFaces = faces.Length > 0;

                if (hasFaces)
                {
                    using Mat faceMat = new Mat(frame, faces[0]);
                    using Mat grayFace = new Mat();
                    CvInvoke.CvtColor(faceMat, grayFace, Emgu.CV.CvEnum.ColorConversion.Bgr2Gray);
                    recognizedUser = FaceRecognitionService.Predict(grayFace, out recognizedConfidence);
                }

                if (IsHandleCreated && !IsDisposed)
                {
                    BeginInvoke(new Action(() =>
                    {
                        if (!_isCameraRunning || IsDisposed)
                        {
                            bmp.Dispose();
                            return;
                        }

                        pbCamera.Image?.Dispose();
                        pbCamera.Image = bmp;

                        if (hasFaces)
                        {
                            if (!string.IsNullOrEmpty(recognizedUser) && recognizedConfidence < 80.0)
                            {
                                _detectionCount++;
                                lblStatus.Text = $"Verifying face... ({_detectionCount}/3)";
                                lblStatus.ForeColor = Color.ForestGreen;

                                if (_detectionCount >= 3)
                                {
                                    StopCamera();
                                    CompleteLogin(recognizedUser);
                                }
                            }
                            else
                            {
                                _detectionCount = 0;
                                lblStatus.Text = "Face unrecognized.";
                                lblStatus.ForeColor = Color.Firebrick;
                            }
                        }
                        else
                        {
                            _detectionCount = 0;
                            lblStatus.Text = "Scanning for face...";
                            lblStatus.ForeColor = Color.Orange;
                        }
                    }));
                }
                else
                {
                    bmp.Dispose();
                }
            }
            catch (ObjectDisposedException)
            {
            }
            catch (InvalidOperationException)
            {
            }
            catch
            {
            }
        }

        private void CompleteLogin(string username)
        {
            try
            {
                string sql = "SELECT [UserRole] FROM UserTable WHERE Username = ?";
                DataTable dt = DatabaseService.ExecuteQuery(sql, new OleDbParameter("?", username));
                if (dt.Rows.Count > 0)
                {
                    Session.Username = username;
                    Session.Role = dt.Rows[0]["UserRole"]?.ToString() ?? "Viewer";

                    MessageBox.Show($"Welcome, {username}! Access granted.", "Face Recognition Login Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    MessageBox.Show("User role not found.", "Auth Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    DialogResult = DialogResult.Cancel;
                    Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Login error: {ex.Message}", "Auth Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DialogResult = DialogResult.Cancel;
                Close();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            StopCamera();
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
