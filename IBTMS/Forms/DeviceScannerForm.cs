using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Media;
using System.Text;
using System.Windows.Forms;
using Emgu.CV;
using Emgu.CV.Structure;
using IBTMS.Data;

namespace IBTMS.Forms
{
    public partial class DeviceScannerForm : Form
    {
        private readonly string _tableName;
        private readonly string _columnName;
        public string ScannedValue { get; private set; } = string.Empty;

        private int _laserY = 0;
        private int _laserDir = 1;
        private int _rippleStage = 0;

        private VideoCapture? _capture;
        private bool _isCameraRunning = false;
        private readonly ZXing.Windows.Compatibility.BarcodeReader _barcodeReader = new();
        private Bitmap? _currentCameraFrame;
        private PictureBox? _picCamera;

        public DeviceScannerForm(string tableName, string columnName)
        {
            InitializeComponent();
            _tableName = tableName;
            _columnName = columnName;
            this.FormClosing += DeviceScannerForm_FormClosing;
        }

        private void DeviceScannerForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            StopCamera();
        }

        private void DeviceScannerForm_Load(object sender, EventArgs e)
        {
            // Create PictureBox dynamically for camera preview to bypass painting issues
            _picCamera = new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                Visible = false
            };
            pnlVisualizer.Controls.Add(_picCamera);
            _picCamera.SendToBack(); // Keep standard view text/laser labels in front if they display

            // Populate devices
            cmbDevices.Items.AddRange(new object[]
            {
                "Barcode Scanner (Keyboard Wedge)",
                "QR Code Reader (Keyboard Wedge)",
                "RFID Badge Reader (Keyboard Wedge)",
                "Integrated USB Camera (Webcam)"
            });
            cmbDevices.SelectedIndex = 0;

            // Start animations
            tmrLaser.Start();
            tmrRipples.Start();

            // Auto-focus physical input textbox
            txtWedgeInput.Focus();
        }

        private void cmbDevices_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateDeviceLayout();
        }

        private void UpdateDeviceLayout()
        {
            string selected = cmbDevices.SelectedItem?.ToString() ?? "";
            lblStatus.Text = $"Device Status: Ready ({selected})";

            if (selected.Contains("Camera") || selected.Contains("Webcam"))
            {
                lblVisualizerText.Visible = false;
                lblLaserLine.Visible = false;
                if (_picCamera != null) _picCamera.Visible = true;
                StartCamera();
            }
            else
            {
                StopCamera();
                if (_picCamera != null)
                {
                    _picCamera.Visible = false;
                    _picCamera.Image = null;
                }
                var oldImg = _currentCameraFrame;
                _currentCameraFrame = null;
                oldImg?.Dispose();

                if (selected.Contains("RFID"))
                {
                    lblVisualizerText.Visible = true;
                    lblVisualizerText.Text = "RFID FIELD ACTIVE\nPLACE TAG NEAR READER";
                    lblLaserLine.Visible = false;
                }
                else
                {
                    lblVisualizerText.Visible = true;
                    lblVisualizerText.Text = "DEVICE ACTIVE\nPLACE TAG IN RANGE";
                    lblLaserLine.Visible = true;
                }
            }
            pnlVisualizer.Invalidate();
        }

        private bool IsForeignKey(string colName)
        {
            return _tableName == "TaskDetails" && (
                colName.Equals("EmployeeID", System.StringComparison.OrdinalIgnoreCase) ||
                colName.Equals("GunID", System.StringComparison.OrdinalIgnoreCase) ||
                colName.Equals("InstrumentID", System.StringComparison.OrdinalIgnoreCase) ||
                colName.Equals("LocationID", System.StringComparison.OrdinalIgnoreCase)
            );
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void txtWedgeInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true; // Prevent default ding sound on Enter in textbox

                string val = txtWedgeInput.Text.Trim();
                if (!string.IsNullOrEmpty(val))
                {
                    string resolved = ResolveWedgeScanValue(val);
                    TriggerScanSuccessful(resolved);
                }
            }
        }

        private string ResolveWedgeScanValue(string input)
        {
            if (IsForeignKey(_columnName))
            {
                string[] parts = input.Split('-');
                if (parts.Length > 0)
                {
                    string lastPart = parts[parts.Length - 1].Trim();
                    if (int.TryParse(lastPart, out int parsedId))
                    {
                        return parsedId.ToString();
                    }
                }
            }
            return input;
        }

        private void TriggerScanSuccessful(string value)
        {
            ScannedValue = value;
            
            // Audio beep feedback
            try
            {
                SystemSounds.Asterisk.Play();
            }
            catch
            {
                Console.Beep(1500, 150);
            }

            lblStatus.Text = $"Scan Successful: {value}";
            lblStatus.ForeColor = Color.ForestGreen;
            
            if (_picCamera != null && _picCamera.Visible)
            {
                _picCamera.BackColor = Color.FromArgb(10, 40, 10);
            }
            else
            {
                lblVisualizerText.Text = $"DECODED VALUE:\n{value}";
                lblVisualizerText.ForeColor = Color.Lime;
                pnlVisualizer.BackColor = Color.FromArgb(10, 40, 10);
            }

            // Brief delay to allow user to see result, then close
            System.Threading.Thread.Sleep(300);

            DialogResult = DialogResult.OK;
            Close();
        }

        private void tmrLaser_Tick(object sender, EventArgs e)
        {
            if (!lblLaserLine.Visible) return;

            lblLaserLine.Top += 4 * _laserDir;
            if (lblLaserLine.Top >= pnlVisualizer.Height - 30)
            {
                _laserDir = -1;
            }
            else if (lblLaserLine.Top <= 30)
            {
                _laserDir = 1;
            }
        }

        private void tmrRipples_Tick(object sender, EventArgs e)
        {
            string selected = cmbDevices.SelectedItem?.ToString() ?? "";
            if (selected.Contains("RFID"))
            {
                _rippleStage = (_rippleStage + 1) % 5;
                pnlVisualizer.Invalidate();
            }
        }

        private void pnlVisualizer_Paint(object sender, PaintEventArgs e)
        {
            string selected = cmbDevices.SelectedItem?.ToString() ?? "";
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            if (selected.Contains("RFID"))
            {
                // RFID Ripple Animation
                int cx = pnlVisualizer.Width / 2;
                int cy = pnlVisualizer.Height / 2 - 20;

                // Draw Reader antenna ring
                using (Pen pen = new(Color.DodgerBlue, 3))
                {
                    g.DrawEllipse(pen, cx - 40, cy - 40, 80, 80);
                }

                // Draw radio ripples
                for (int i = 1; i <= _rippleStage; i++)
                {
                    int radius = 40 + (i * 25);
                    int alpha = 255 - (i * 50);
                    using Pen ripplePen = new(Color.FromArgb(alpha, Color.LightGreen), 2);
                    g.DrawEllipse(ripplePen, cx - radius, cy - radius, radius * 2, radius * 2);
                }

                // Draw mock card icon
                int cardW = 90;
                int cardH = 60;
                int cardX = cx - (cardW / 2);
                int cardY = cy - (cardH / 2);
                
                using (SolidBrush brush = new(Color.FromArgb(80, Color.Navy)))
                {
                    g.FillRectangle(brush, cardX, cardY, cardW, cardH);
                }
                using (Pen cardPen = new(Color.White, 2))
                {
                    g.DrawRectangle(cardPen, cardX, cardY, cardW, cardH);
                }
                
                using (SolidBrush chipBrush = new(Color.Gold))
                {
                    g.FillRectangle(chipBrush, cardX + 10, cardY + cardH / 2 - 8, 15, 12);
                }
                
                g.DrawString("RFID", new Font("Segoe UI", 9, FontStyle.Bold), Brushes.White, cardX + 35, cardY + cardH / 2 - 8);
            }
            else if (!selected.Contains("Camera") && !selected.Contains("Webcam"))
            {
                // Viewfinder corners for Barcode/QR (when camera is NOT running)
                int w = pnlVisualizer.Width;
                int h = pnlVisualizer.Height;
                int margin = 40;
                int len = 20;

                Pen viewPen = Pens.LightGray;

                // Top-Left
                g.DrawLine(viewPen, margin, margin, margin + len, margin);
                g.DrawLine(viewPen, margin, margin, margin, margin + len);

                // Top-Right
                g.DrawLine(viewPen, w - margin, margin, w - margin - len, margin);
                g.DrawLine(viewPen, w - margin, margin, w - margin, margin + len);

                // Bottom-Left
                g.DrawLine(viewPen, margin, h - margin, margin + len, h - margin);
                g.DrawLine(viewPen, margin, h - margin, margin, h - margin - len);

                // Bottom-Right
                g.DrawLine(viewPen, w - margin, h - margin, w - margin - len, h - margin);
                g.DrawLine(viewPen, w - margin, h - margin, w - margin, h - margin - len);

                g.DrawEllipse(Pens.DarkRed, w / 2 - 15, h / 2 - 15, 30, 30);
            }
        }

        private void StartCamera()
        {
            if (_isCameraRunning) return;
            lblStatus.Text = "Initializing camera...";
            lblStatus.ForeColor = Color.Orange;

            System.Threading.Tasks.Task.Run(() =>
            {
                try
                {
                    var capture = new VideoCapture(0);

                    System.Threading.Thread.Sleep(300);

                    if (!capture.IsOpened)
                    {
                        capture.Dispose();
                        BeginInvoke(new Action(() =>
                        {
                            lblStatus.Text = "Camera not available.";
                            lblStatus.ForeColor = Color.OrangeRed;
                        }));
                        return;
                    }

                    _capture = capture;
                    _capture.ImageGrabbed += ProcessFrame;
                    _capture.Start();
                    _isCameraRunning = true;

                    BeginInvoke(new Action(() =>
                    {
                        lblStatus.Text = "Camera active. Place code in view.";
                        lblStatus.ForeColor = Color.ForestGreen;
                    }));
                }
                catch (Exception ex)
                {
                    try
                    {
                        BeginInvoke(new Action(() =>
                        {
                            lblStatus.Text = "Camera init failed.";
                            lblStatus.ForeColor = Color.OrangeRed;
                            Console.WriteLine("Camera error: " + ex.Message);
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

                using Mat displayFrame = frame.Clone();

                // Animate and draw red scanning laser line using Emgu CV on displayFrame
                _laserY += 6 * _laserDir;
                if (_laserY >= displayFrame.Rows - 15) _laserDir = -1;
                else if (_laserY <= 15) _laserDir = 1;

                CvInvoke.Line(displayFrame, new Point(0, _laserY), new Point(displayFrame.Cols, _laserY), new MCvScalar(0, 0, 255), 3);

                Bitmap bmp = displayFrame.ToBitmap();

                // Decode barcode/QR code using ZXing.Net
                var result = _barcodeReader.Decode(bmp);

                if (IsHandleCreated && !IsDisposed)
                {
                    BeginInvoke(new Action(() =>
                    {
                        if (!_isCameraRunning || IsDisposed)
                        {
                            bmp.Dispose();
                            return;
                        }

                        var oldImg = _currentCameraFrame;
                        _currentCameraFrame = bmp;
                        oldImg?.Dispose();
                        
                        if (_picCamera != null)
                        {
                            _picCamera.Image = _currentCameraFrame;
                        }

                        if (result != null && !string.IsNullOrEmpty(result.Text))
                        {
                            StopCamera();
                            TriggerScanSuccessful(result.Text);
                        }
                    }));
                }
                else
                {
                    bmp.Dispose();
                }
            }
            catch (ObjectDisposedException) { }
            catch (InvalidOperationException) { }
            catch (Exception ex)
            {
                Console.WriteLine("Error processing camera frame: " + ex.Message);
            }
        }
    }
}
