using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using IBTMS.Data;

namespace IBTMS.Controls
{
    public partial class BarcodeGeneratorControl : UserControl
    {
        private Bitmap? _generatedBitmap;
        private string _activeBarcode = string.Empty;
        private string _activeAssetType = string.Empty;
        private readonly Dictionary<string, Control> _dynamicInputControls = new();

        public BarcodeGeneratorControl()
        {
            InitializeComponent();
        }

        public void RefreshData()
        {
            // Initial load of choices (excluding Manual Value Entry)
            if (cmbAssetType.Items.Count == 0)
            {
                cmbAssetType.Items.AddRange(new object[]
                {
                    "Employee (EmployeeTable)",
                    "Firearm / Gun (GunTable)",
                    "Equipment / Instrument (InstrumentTable)",
                    "Trial Firing Point (LocationTable)",
                    "Trial Task (TaskDetails)"
                });
                cmbAssetType.SelectedIndex = 0;

                cmbCodeFormat.Items.AddRange(new object[]
                {
                    "QR Code (Matrix)",
                    "Code 128 (Barcode)",
                    "Code 39 (Barcode)"
                });
                cmbCodeFormat.SelectedIndex = 0;
            }

            ResetFields();

            // Set up layout initially
            cmbAssetType_SelectedIndexChanged(this, EventArgs.Empty);
        }

        private void ResetFields()
        {
            picCode.Image?.Dispose();
            picCode.Image = null;
            _generatedBitmap?.Dispose();
            _generatedBitmap = null;
            txtDetails.Clear();
            btnSave.Enabled = false;
            btnPrint.Enabled = false;
        }

        private void cmbAssetType_SelectedIndexChanged(object sender, EventArgs e)
        {
            ResetFields();
            string selected = cmbAssetType.SelectedItem?.ToString() ?? "";
            if (string.IsNullOrEmpty(selected)) return;

            flowFields.Visible = true;
            txtDetails.ReadOnly = true;

            AdjustConfigLayout();
            GenerateDynamicFields();
            GenerateNewBarcodeValue();
        }

        private void AdjustConfigLayout()
        {
            flowFields.Visible = true;
            flowFields.Location = new Point(18, 85);
            flowFields.Size = new Size(330, 115);

            // Position details label & textbox below flow panel
            lblDetails.Location = new Point(18, 204);
            txtDetails.Location = new Point(18, 225);
            txtDetails.Size = new Size(330, 29); // take full width

            lblFormat.Location = new Point(18, 255);
            cmbCodeFormat.Location = new Point(18, 275);

            btnGenerate.Location = new Point(18, 312);
            btnGenerate.Text = "Save Asset & Generate Label";
        }

        private bool IsForeignKey(string tableName, string colName)
        {
            return tableName == "TaskDetails" && (
                colName.Equals("EmployeeID", StringComparison.OrdinalIgnoreCase) ||
                colName.Equals("GunID", StringComparison.OrdinalIgnoreCase) ||
                colName.Equals("InstrumentID", StringComparison.OrdinalIgnoreCase) ||
                colName.Equals("LocationID", StringComparison.OrdinalIgnoreCase)
            );
        }

        private void PopulateLookupCombo(ComboBox combo, string fkColumn)
        {
            string lookupTable;
            string displayCol;
            string keyCol = fkColumn;

            if (fkColumn.Equals("EmployeeID", StringComparison.OrdinalIgnoreCase))
            {
                lookupTable = "EmployeeTable";
                displayCol = "EmployeeName";
            }
            else if (fkColumn.Equals("GunID", StringComparison.OrdinalIgnoreCase))
            {
                lookupTable = "GunTable";
                displayCol = "GunName";
            }
            else if (fkColumn.Equals("InstrumentID", StringComparison.OrdinalIgnoreCase))
            {
                lookupTable = "InstrumentTable";
                displayCol = "InstrumentName";
            }
            else if (fkColumn.Equals("LocationID", StringComparison.OrdinalIgnoreCase))
            {
                lookupTable = "LocationTable";
                displayCol = "FiringPointName";
            }
            else
            {
                return;
            }

            try
            {
                DataTable dt = DatabaseService.ExecuteQuery($"SELECT [{keyCol}], [{displayCol}] FROM [{lookupTable}] ORDER BY [{displayCol}] ASC");
                foreach (DataRow row in dt.Rows)
                {
                    combo.Items.Add(new LookupItem
                    {
                        ID = Convert.ToInt32(row[keyCol]),
                        DisplayText = row[displayCol]?.ToString() ?? "Unknown"
                    });
                }
                if (combo.Items.Count > 0)
                {
                    combo.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading dropdown entries for {fkColumn}: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GenerateDynamicFields()
        {
            flowFields.Controls.Clear();
            _dynamicInputControls.Clear();

            string selectedAsset = cmbAssetType.SelectedItem?.ToString() ?? "";
            string tableName = GetTableName(selectedAsset);
            if (string.IsNullOrEmpty(tableName)) return;

            string idCol = tableName.Replace("Table", "") + "ID";
            if (tableName == "TaskDetails") idCol = "TaskID";

            try
            {
                DataTable schemaTable = DatabaseService.ExecuteQuery($"SELECT * FROM [{tableName}] WHERE 1=0");
                
                flowFields.SuspendLayout();
                foreach (DataColumn col in schemaTable.Columns)
                {
                    // Skip AutoIncrement/Primary Key Column
                    if (col.ColumnName.Equals(idCol, StringComparison.OrdinalIgnoreCase))
                        continue;

                    // Skip Barcode Column (since we generate it automatically and it's displayed in txtDetails)
                    if (col.ColumnName.Equals("Barcode", StringComparison.OrdinalIgnoreCase))
                        continue;

                    Panel fieldPanel = new()
                    {
                        Size = new Size(300, 55),
                        Margin = new Padding(0, 0, 0, 5)
                    };

                    Label label = new()
                    {
                        Text = FormatFieldName(col.ColumnName),
                        Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold),
                        ForeColor = Color.Navy,
                        Location = new Point(0, 0),
                        AutoSize = true
                    };
                    fieldPanel.Controls.Add(label);

                    Control inputControl;

                    if (IsForeignKey(tableName, col.ColumnName))
                    {
                        ComboBox combo = new()
                        {
                            Location = new Point(0, 20),
                            Size = new Size(280, 25),
                            Font = new Font("Segoe UI", 9F),
                            DropDownStyle = ComboBoxStyle.DropDownList
                        };
                        PopulateLookupCombo(combo, col.ColumnName);
                        inputControl = combo;
                    }
                    else if (col.ColumnName.Equals("Status", StringComparison.OrdinalIgnoreCase) && tableName == "GunTable")
                    {
                        ComboBox combo = new()
                        {
                            Location = new Point(0, 20),
                            Size = new Size(280, 25),
                            Font = new Font("Segoe UI", 9F),
                            DropDownStyle = ComboBoxStyle.DropDownList
                        };
                        combo.Items.AddRange(new object[] { "Active", "Maintenance", "Damaged", "Under Trial" });
                        combo.SelectedIndex = 0;
                        inputControl = combo;
                    }
                    else if (col.ColumnName.Equals("AvailabilityStatus", StringComparison.OrdinalIgnoreCase) && tableName == "InstrumentTable")
                    {
                        ComboBox combo = new()
                        {
                            Location = new Point(0, 20),
                            Size = new Size(280, 25),
                            Font = new Font("Segoe UI", 9F),
                            DropDownStyle = ComboBoxStyle.DropDownList
                        };
                        combo.Items.AddRange(new object[] { "Available", "In Use", "Maintenance", "Calibration Required" });
                        combo.SelectedIndex = 0;
                        inputControl = combo;
                    }
                    else if (col.ColumnName.Equals("Result", StringComparison.OrdinalIgnoreCase) && tableName == "TaskDetails")
                    {
                        ComboBox combo = new()
                        {
                            Location = new Point(0, 20),
                            Size = new Size(280, 25),
                            Font = new Font("Segoe UI", 9F),
                            DropDownStyle = ComboBoxStyle.DropDownList
                        };
                        combo.Items.AddRange(new object[] { "Success", "Pending", "Failed", "Aborted" });
                        combo.SelectedIndex = 0;
                        inputControl = combo;
                    }
                    else if (col.DataType == typeof(DateTime))
                    {
                        DateTimePicker dtp = new()
                        {
                            Location = new Point(0, 20),
                            Size = new Size(280, 25),
                            Font = new Font("Segoe UI", 9F),
                            Format = DateTimePickerFormat.Short
                        };
                        inputControl = dtp;
                    }
                    else
                    {
                        TextBox txt = new()
                        {
                            Location = new Point(0, 20),
                            Size = new Size(280, 25),
                            Font = new Font("Segoe UI", 9F)
                        };
                        inputControl = txt;
                    }

                    fieldPanel.Controls.Add(inputControl);
                    flowFields.Controls.Add(fieldPanel);

                    _dynamicInputControls.Add(col.ColumnName, inputControl);
                }
                
                flowFields.ResumeLayout(true);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating entry fields: {ex.Message}", "Schema Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GenerateNewBarcodeValue()
        {
            string selected = cmbAssetType.SelectedItem?.ToString() ?? "";
            string tableName = GetTableName(selected);
            string prefix = GetKeyPrefix(tableName);

            Random rnd = new();
            string barcode = "";
            bool isUnique = false;
            int attempts = 0;

            while (!isUnique && attempts < 100)
            {
                attempts++;
                int num = rnd.Next(10000, 99999);
                barcode = $"{prefix}-{num}";

                try
                {
                    DataTable dt = DatabaseService.ExecuteQuery($"SELECT 1 FROM [{tableName}] WHERE [Barcode] = ?", new OleDbParameter("@Barcode", barcode));
                    if (dt.Rows.Count == 0)
                    {
                        // Also check BarcodeStorageTable for absolute uniqueness!
                        DataTable dtStorage = DatabaseService.ExecuteQuery("SELECT 1 FROM [BarcodeStorageTable] WHERE [Barcode] = ?", new OleDbParameter("@Barcode", barcode));
                        if (dtStorage.Rows.Count == 0)
                        {
                            isUnique = true;
                        }
                    }
                }
                catch
                {
                    isUnique = true;
                }
            }

            txtDetails.Text = barcode;
        }

        private string FormatFieldName(string rawName)
        {
            System.Text.StringBuilder sb = new();
            foreach (char c in rawName)
            {
                if (sb.Length > 0 && char.IsUpper(c) && !char.IsUpper(sb[sb.Length - 1]))
                {
                    sb.Append(' ');
                }
                sb.Append(c);
            }
            return sb.ToString();
        }

        private string GetTableName(string displayName)
        {
            if (displayName.Contains("Employee")) return "EmployeeTable";
            if (displayName.Contains("Gun")) return "GunTable";
            if (displayName.Contains("Instrument")) return "InstrumentTable";
            if (displayName.Contains("Location")) return "LocationTable";
            if (displayName.Contains("Task")) return "TaskDetails";
            return string.Empty;
        }

        private string GetKeyPrefix(string tableName)
        {
            if (tableName == "EmployeeTable") return "EMP";
            if (tableName == "GunTable") return "GUN";
            if (tableName == "InstrumentTable") return "INST";
            if (tableName == "LocationTable") return "LOC";
            if (tableName == "TaskDetails") return "TSK";
            return "VAL";
        }

        private string GetControlValue(string colName, string tableName, Control ctrl)
        {
            if (ctrl is ComboBox combo)
            {
                if (IsForeignKey(tableName, colName) && combo.SelectedItem is LookupItem item)
                {
                    return item.ID.ToString();
                }
                return combo.SelectedItem?.ToString() ?? "";
            }
            else if (ctrl is DateTimePicker dtp)
            {
                return dtp.Value.ToString("yyyy-MM-dd HH:mm:ss");
            }
            else if (ctrl is TextBox txt)
            {
                return txt.Text.Trim();
            }
            return "";
        }

        private void cmbCodeFormat_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Just reset layout preview if they change format
            if (_generatedBitmap != null)
            {
                GenerateCode();
            }
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            string selectedAsset = cmbAssetType.SelectedItem?.ToString() ?? "";
            if (string.IsNullOrEmpty(selectedAsset)) return;

            string tableName = GetTableName(selectedAsset);
            if (string.IsNullOrEmpty(tableName)) return;

            // Validate dynamic inputs
            foreach (var kvp in _dynamicInputControls)
            {
                if (kvp.Value is TextBox txt && string.IsNullOrWhiteSpace(txt.Text))
                {
                    MessageBox.Show($"Please fill in the '{FormatFieldName(kvp.Key)}' field.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txt.Focus();
                    return;
                }
                else if (kvp.Value is ComboBox combo && combo.SelectedItem == null)
                {
                    MessageBox.Show($"Please select a valid option for '{FormatFieldName(kvp.Key)}'.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    combo.Focus();
                    return;
                }
            }

            try
            {
                string barcodeVal = txtDetails.Text.Trim();
                if (string.IsNullOrEmpty(barcodeVal))
                {
                    MessageBox.Show("Please enter or select a valid details value first.", "Input Missing", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Gather values in Dictionary
                Dictionary<string, string> dataDict = new();
                foreach (var kvp in _dynamicInputControls)
                {
                    dataDict.Add(kvp.Key, GetControlValue(kvp.Key, tableName, kvp.Value));
                }

                // Serialize to JSON
                string json = System.Text.Json.JsonSerializer.Serialize(dataDict);

                // Insert into BarcodeStorageTable
                string sql = "INSERT INTO [BarcodeStorageTable] ([Barcode], [TableName], [SerializedData]) VALUES (?, ?, ?)";
                DatabaseService.ExecuteNonQuery(sql,
                    new OleDbParameter("@Barcode", barcodeVal),
                    new OleDbParameter("@TableName", tableName),
                    new OleDbParameter("@SerializedData", json)
                );

                // Generate the barcode image
                GenerateCode();

                MessageBox.Show("Barcode registered in separate storage table and generated!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Reset dynamic input controls to defaults
                foreach (var kvp in _dynamicInputControls)
                {
                    if (kvp.Value is TextBox txt)
                    {
                        txt.Clear();
                    }
                    else if (kvp.Value is ComboBox combo)
                    {
                        if (combo.Items.Count > 0) combo.SelectedIndex = 0;
                    }
                    else if (kvp.Value is DateTimePicker dtp)
                    {
                        dtp.Value = DateTime.Now;
                    }
                }

                GenerateNewBarcodeValue();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving barcode data: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public class LookupItem
        {
            public int ID { get; set; }
            public string DisplayText { get; set; } = string.Empty;
            public override string ToString() => DisplayText;
        }

        private void GenerateCode()
        {
            string content = txtDetails.Text.Trim();
            if (string.IsNullOrEmpty(content))
            {
                MessageBox.Show("Please enter or select a valid details value first.", "Input Missing", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string formatText = cmbCodeFormat.SelectedItem?.ToString() ?? "";
                ZXing.BarcodeFormat format = ZXing.BarcodeFormat.QR_CODE;

                int w = 220;
                int h = 220;

                if (formatText.Contains("Code 128"))
                {
                    format = ZXing.BarcodeFormat.CODE_128;
                    w = 320;
                    h = 100;
                }
                else if (formatText.Contains("Code 39"))
                {
                    format = ZXing.BarcodeFormat.CODE_39;
                    w = 320;
                    h = 100;
                }

                var writer = new ZXing.Windows.Compatibility.BarcodeWriter
                {
                    Format = format,
                    Options = new ZXing.Common.EncodingOptions
                    {
                        Width = w,
                        Height = h,
                        Margin = 1,
                        PureBarcode = false // Automatically draws human readable text below 1D barcode
                    }
                };

                // Clear old references
                picCode.Image?.Dispose();
                _generatedBitmap?.Dispose();

                _generatedBitmap = writer.Write(content);
                picCode.Image = _generatedBitmap;

                _activeBarcode = content;
                _activeAssetType = cmbAssetType.Text;

                btnSave.Enabled = true;
                btnPrint.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to generate code: {ex.Message}", "Generation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_generatedBitmap == null) return;

            using SaveFileDialog sfd = new()
            {
                Title = "Save Generated Code Image",
                Filter = "PNG Image (*.png)|*.png|JPEG Image (*.jpg)|*.jpg",
                FileName = _activeBarcode.Replace(" ", "_") + "_label.png"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    System.Drawing.Imaging.ImageFormat format = System.Drawing.Imaging.ImageFormat.Png;
                    if (sfd.FileName.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase))
                    {
                        format = System.Drawing.Imaging.ImageFormat.Jpeg;
                    }

                    _generatedBitmap.Save(sfd.FileName, format);
                    MessageBox.Show("Label image saved successfully!", "File Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error saving label: {ex.Message}", "Export Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (_generatedBitmap == null) return;

            using PrintDocument pd = new();
            pd.PrintPage += PrintDocument_PrintPage;

            using PrintPreviewDialog ppd = new()
            {
                Document = pd,
                Width = 600,
                Height = 450,
                StartPosition = FormStartPosition.CenterParent,
                Text = "Print Label Preview"
            };

            ppd.ShowDialog(this);
        }

        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            if (_generatedBitmap == null) return;

            Graphics? g = e.Graphics;
            if (g == null) return;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Draw a neat label border on paper (e.g. standard 4" x 2.5" size ratio)
            int x = 20;
            int y = 20;
            int labelW = 320;
            int labelH = 200;

            using (Pen borderPen = new(Color.Black, 2))
            {
                g.DrawRectangle(borderPen, x, y, labelW, labelH);
            }

            // Draw Header
            using (Font titleFont = new("Segoe UI", 10, FontStyle.Bold))
            {
                g.DrawString("IBT-MS TRIAL LABEL", titleFont, Brushes.Navy, x + 15, y + 15);
            }

            // Draw Sub Header
            using (Font subFont = new("Segoe UI", 7, FontStyle.Regular))
            {
                string subtitle = $"Asset Group: {_activeAssetType} | Generated: {DateTime.Now:yyyy-MM-dd}";
                g.DrawString(subtitle, subFont, Brushes.Gray, x + 15, y + 33);
            }

            // Draw generated barcode/QR code
            // Position barcode image centered in label area
            int imgW = cmbCodeFormat.Text.Contains("QR") ? 100 : 250;
            int imgH = cmbCodeFormat.Text.Contains("QR") ? 100 : 70;
            int imgX = x + (labelW - imgW) / 2;
            int imgY = y + 55;

            g.DrawImage(_generatedBitmap, imgX, imgY, imgW, imgH);

            // Draw human readable text below barcode
            using (Font codeFont = new("Consolas", 10, FontStyle.Bold))
            {
                string labelText = _activeBarcode;
                SizeF textSize = g.MeasureString(labelText, codeFont);
                g.DrawString(labelText, codeFont, Brushes.Black, x + (labelW - textSize.Width) / 2, y + 140);
            }

            // Draw Footer safety designation
            using (Font footFont = new("Segoe UI Semibold", 8, FontStyle.Bold))
            {
                string info = "INTEGRATED BALLISTIC TRIAL MANAGEMENT SYSTEM";
                SizeF infSize = g.MeasureString(info, footFont);
                g.DrawString(info, footFont, Brushes.Navy, x + (labelW - infSize.Width) / 2, y + 175);
            }
        }
    }
}
