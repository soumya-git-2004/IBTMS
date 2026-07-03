using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using IBTMS.Data;

namespace IBTMS.Forms
{
    public partial class DataEntryForm : Form
    {
        private readonly string _tableName;
        private readonly DataRow? _editRow;
        private readonly Dictionary<string, Control> _inputControls = new();
        private readonly string _primaryKeyColumn;

        public DataEntryForm(string tableName, DataRow? editRow)
        {
            InitializeComponent();
            _tableName = tableName;
            _editRow = editRow;
            _primaryKeyColumn = GetPrimaryKeyColumn();
        }

        private string GetPrimaryKeyColumn()
        {
            if (_tableName == "TaskDetails") return "TaskID";
            return _tableName.Replace("Table", "") + "ID";
        }

        private void DataEntryForm_Load(object sender, EventArgs e)
        {
            lblTitle.Text = _editRow == null ? $"Add New {_tableName.Replace("Table", "")}" : $"Edit {_tableName.Replace("Table", "")}";
            Text = _editRow == null ? "Add Record" : "Edit Record";
            GenerateFormFields();
        }

        private void GenerateFormFields()
        {
            try
            {
                DataTable schemaTable = DatabaseService.ExecuteQuery($"SELECT * FROM [{_tableName}] WHERE 1=0");
                flowPanel.SuspendLayout();
                flowPanel.Controls.Clear();

                foreach (DataColumn col in schemaTable.Columns)
                {
                    // Skip AutoIncrement/Primary Key Column
                    if (col.ColumnName.Equals(_primaryKeyColumn, StringComparison.OrdinalIgnoreCase))
                        continue;

                    Panel fieldPanel = new()
                    {
                        Size = new Size(420, 65),
                        Margin = new Padding(0, 0, 0, 10)
                    };

                    Label label = new()
                    {
                        Text = FormatFieldName(col.ColumnName),
                        Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
                        ForeColor = Color.Navy,
                        Location = new Point(0, 2),
                        AutoSize = true
                    };
                    fieldPanel.Controls.Add(label);

                    Control inputControl;

                    // Check if it's a foreign key lookup
                    if (IsForeignKey(col.ColumnName))
                    {
                        ComboBox combo = new()
                        {
                            Location = new Point(0, 26),
                            Size = new Size(400, 28),
                            Font = new Font("Segoe UI", 10F),
                            DropDownStyle = ComboBoxStyle.DropDownList
                        };
                        PopulateLookupCombo(combo, col.ColumnName);
                        inputControl = combo;
                    }
                    else if (col.DataType == typeof(DateTime))
                    {
                        DateTimePicker dtp = new()
                        {
                            Location = new Point(0, 26),
                            Size = new Size(400, 28),
                            Font = new Font("Segoe UI", 10F),
                            Format = DateTimePickerFormat.Short
                        };
                        inputControl = dtp;
                    }
                    else if (col.ColumnName.Equals("Status", StringComparison.OrdinalIgnoreCase) && _tableName == "GunTable")
                    {
                        ComboBox combo = new()
                        {
                            Location = new Point(0, 26),
                            Size = new Size(400, 28),
                            Font = new Font("Segoe UI", 10F),
                            DropDownStyle = ComboBoxStyle.DropDownList
                        };
                        combo.Items.AddRange(new object[] { "Active", "Maintenance", "Damaged", "Under Trial" });
                        combo.SelectedIndex = 0;
                        inputControl = combo;
                    }
                    else if (col.ColumnName.Equals("AvailabilityStatus", StringComparison.OrdinalIgnoreCase) && _tableName == "InstrumentTable")
                    {
                        ComboBox combo = new()
                        {
                            Location = new Point(0, 26),
                            Size = new Size(400, 28),
                            Font = new Font("Segoe UI", 10F),
                            DropDownStyle = ComboBoxStyle.DropDownList
                        };
                        combo.Items.AddRange(new object[] { "Available", "In Use", "Maintenance", "Calibration Required" });
                        combo.SelectedIndex = 0;
                        inputControl = combo;
                    }
                    else if (col.ColumnName.Equals("Result", StringComparison.OrdinalIgnoreCase) && _tableName == "TaskDetails")
                    {
                        ComboBox combo = new()
                        {
                            Location = new Point(0, 26),
                            Size = new Size(400, 28),
                            Font = new Font("Segoe UI", 10F),
                            DropDownStyle = ComboBoxStyle.DropDownList
                        };
                        combo.Items.AddRange(new object[] { "Success", "Pending", "Failed", "Aborted" });
                        combo.SelectedIndex = 0;
                        inputControl = combo;
                    }
                    else
                    {
                        TextBox txt = new()
                        {
                            Location = new Point(0, 26),
                            Size = new Size(400, 28),
                            Font = new Font("Segoe UI", 10F)
                        };
                        inputControl = txt;
                    }

                    fieldPanel.Controls.Add(inputControl);
                    flowPanel.Controls.Add(fieldPanel);

                    _inputControls.Add(col.ColumnName, inputControl);

                    // Prefill Edit Value if present
                    if (_editRow != null && _editRow[col.ColumnName] != DBNull.Value)
                    {
                        object val = _editRow[col.ColumnName];
                        if (inputControl is ComboBox combo)
                        {
                            if (IsForeignKey(col.ColumnName))
                            {
                                int fkId = Convert.ToInt32(val);
                                foreach (object item in combo.Items)
                                {
                                    if (item is LookupItem li && li.ID == fkId)
                                    {
                                        combo.SelectedItem = li;
                                        break;
                                    }
                                }
                            }
                            else
                            {
                                combo.SelectedItem = val.ToString();
                            }
                        }
                        else if (inputControl is DateTimePicker dtp)
                        {
                            dtp.Value = Convert.ToDateTime(val);
                        }
                        else if (inputControl is TextBox txt)
                        {
                            txt.Text = val.ToString();
                        }
                    }
                }

                flowPanel.ResumeLayout(true);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating form fields: {ex.Message}", "Form Layout Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool IsForeignKey(string colName)
        {
            return _tableName == "TaskDetails" && (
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

        private string FormatFieldName(string rawName)
        {
            StringBuilder sb = new();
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

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Validate input
            foreach (var kvp in _inputControls)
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
                List<OleDbParameter> parameters = new();
                StringBuilder sql = new();

                if (_editRow == null)
                {
                    // Check if barcode already exists in database (placeholder created by generator)
                    bool hasBarcodeVal = _inputControls.TryGetValue("Barcode", out Control? barcodeCtrl) && !string.IsNullOrWhiteSpace(barcodeCtrl.Text);
                    string barcodeVal = hasBarcodeVal ? ((TextBox)barcodeCtrl!).Text.Trim() : string.Empty;
                    bool barcodeExists = false;

                    if (!string.IsNullOrEmpty(barcodeVal))
                    {
                        DataTable dt = DatabaseService.ExecuteQuery($"SELECT 1 FROM [{_tableName}] WHERE [Barcode] = ?", new OleDbParameter("@Barcode", barcodeVal));
                        if (dt.Rows.Count > 0)
                        {
                            barcodeExists = true;
                        }
                    }

                    if (barcodeExists)
                    {
                        // UPDATE the placeholder row
                        StringBuilder setClause = new();
                        foreach (var kvp in _inputControls)
                        {
                            if (setClause.Length > 0) setClause.Append(", ");
                            setClause.Append($"[{kvp.Key}] = ?");
                            parameters.Add(new OleDbParameter($"@{kvp.Key}", GetControlValue(kvp.Key, kvp.Value)));
                        }

                        sql.Append($"UPDATE [{_tableName}] SET {setClause} WHERE [Barcode] = ?");
                        parameters.Add(new OleDbParameter("@BarcodeWhere", barcodeVal));
                    }
                    else
                    {
                        // INSERT a new row
                        StringBuilder colNames = new();
                        StringBuilder valuesPlaceholders = new();

                        foreach (var kvp in _inputControls)
                        {
                            if (colNames.Length > 0)
                            {
                                colNames.Append(", ");
                                valuesPlaceholders.Append(", ");
                            }
                            colNames.Append($"[{kvp.Key}]");
                            valuesPlaceholders.Append("?");
                            parameters.Add(new OleDbParameter($"@{kvp.Key}", GetControlValue(kvp.Key, kvp.Value)));
                        }

                        sql.Append($"INSERT INTO [{_tableName}] ({colNames}) VALUES ({valuesPlaceholders})");
                    }
                }
                else
                {
                    // UPDATE MODE
                    StringBuilder setClause = new();

                    foreach (var kvp in _inputControls)
                    {
                        if (setClause.Length > 0) setClause.Append(", ");
                        setClause.Append($"[{kvp.Key}] = ?");
                        parameters.Add(new OleDbParameter($"@{kvp.Key}", GetControlValue(kvp.Key, kvp.Value)));
                    }

                    sql.Append($"UPDATE [{_tableName}] SET {setClause} WHERE [{_primaryKeyColumn}] = ?");
                    parameters.Add(new OleDbParameter($"@{_primaryKeyColumn}", Convert.ToInt32(_editRow[_primaryKeyColumn])));
                }

                DatabaseService.ExecuteNonQuery(sql.ToString(), parameters.ToArray());
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving record: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private object GetControlValue(string colName, Control ctrl)
        {
            if (ctrl is ComboBox combo)
            {
                if (IsForeignKey(colName) && combo.SelectedItem is LookupItem item)
                {
                    return item.ID;
                }
                return (object?)combo.SelectedItem?.ToString() ?? DBNull.Value;
            }
            else if (ctrl is DateTimePicker dtp)
            {
                return dtp.Value;
            }
            else if (ctrl is TextBox txt)
            {
                return txt.Text.Trim();
            }
            return DBNull.Value;
        }

        private void btnHeaderScan_Click(object sender, EventArgs e)
        {
            using DeviceScannerForm scannerForm = new(_tableName, "");
            if (scannerForm.ShowDialog(this) == DialogResult.OK)
            {
                string scanned = scannerForm.ScannedValue.Trim();
                if (string.IsNullOrEmpty(scanned)) return;

                // 1. Try to fetch from BarcodeStorageTable
                try
                {
                    DataTable dt = DatabaseService.ExecuteQuery(
                        "SELECT [TableName], [SerializedData] FROM [BarcodeStorageTable] WHERE [Barcode] = ?",
                        new OleDbParameter("@Barcode", scanned)
                    );

                    if (dt.Rows.Count > 0)
                    {
                        string tableInStorage = dt.Rows[0]["TableName"]?.ToString() ?? "";
                        if (tableInStorage.Equals(_tableName, StringComparison.OrdinalIgnoreCase))
                        {
                            string json = dt.Rows[0]["SerializedData"]?.ToString() ?? "";
                            if (!string.IsNullOrEmpty(json))
                            {
                                var dataDict = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, string>>(json);
                                if (dataDict != null)
                                {
                                    foreach (var kvp in dataDict)
                                    {
                                        if (_inputControls.TryGetValue(kvp.Key, out Control? ctrl))
                                        {
                                            if (ctrl is TextBox txt)
                                            {
                                                txt.Text = kvp.Value;
                                            }
                                            else if (ctrl is DateTimePicker dtp)
                                            {
                                                if (DateTime.TryParse(kvp.Value, out DateTime dateVal))
                                                {
                                                    dtp.Value = dateVal;
                                                }
                                            }
                                            else if (ctrl is ComboBox combo)
                                            {
                                                if (IsForeignKey(kvp.Key))
                                                {
                                                    if (int.TryParse(kvp.Value, out int fkId))
                                                    {
                                                        foreach (object item in combo.Items)
                                                        {
                                                            if (item is LookupItem li && li.ID == fkId)
                                                            {
                                                                combo.SelectedItem = li;
                                                                break;
                                                            }
                                                        }
                                                    }
                                                }
                                                else
                                                {
                                                    combo.SelectedItem = kvp.Value;
                                                }
                                            }
                                        }
                                    }

                                    // Fill the form's Barcode field as well
                                    if (_inputControls.TryGetValue("Barcode", out Control? barcodeCtrl) && barcodeCtrl is TextBox txtBarcode)
                                    {
                                        txtBarcode.Text = scanned;
                                    }

                                    MessageBox.Show("Asset details successfully fetched and populated from barcode storage!", "Details Loaded", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    return;
                                }
                            }
                        }
                        else
                        {
                            MessageBox.Show($"Scanned barcode '{scanned}' is registered for asset category '{tableInStorage.Replace("Table", "")}', but you are adding a record for '{_tableName.Replace("Table", "")}'.", "Category Mismatch", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error reading barcode storage: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                // 2. Fallback routing logic (if not found in BarcodeStorageTable)
                // Case 1: Check prefix routing for lookup fields (only when we are in TaskDetails)
                if (_tableName == "TaskDetails")
                {
                    if (scanned.StartsWith("EMP-", StringComparison.OrdinalIgnoreCase))
                    {
                        ResolveAndSelectLookup("EmployeeID", "EmployeeTable", scanned);
                        return;
                    }
                    else if (scanned.StartsWith("GUN-", StringComparison.OrdinalIgnoreCase))
                    {
                        ResolveAndSelectLookup("GunID", "GunTable", scanned);
                        return;
                    }
                    else if (scanned.StartsWith("INST-", StringComparison.OrdinalIgnoreCase))
                    {
                        ResolveAndSelectLookup("InstrumentID", "InstrumentTable", scanned);
                        return;
                    }
                    else if (scanned.StartsWith("LOC-", StringComparison.OrdinalIgnoreCase))
                    {
                        ResolveAndSelectLookup("LocationID", "LocationTable", scanned);
                        return;
                    }
                }

                // Case 2: Fill the table's own Barcode textbox if present
                if (_inputControls.TryGetValue("Barcode", out Control? barcodeCtrl2) && barcodeCtrl2 is TextBox txtBarcode2)
                {
                    txtBarcode2.Text = scanned;
                    return;
                }

                if (_tableName == "TaskDetails")
                {
                    MessageBox.Show($"Unrecognized barcode format scanned: {scanned}", "Scan Format Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void ResolveAndSelectLookup(string fkColumn, string lookupTable, string scannedBarcode)
        {
            if (!_inputControls.TryGetValue(fkColumn, out Control? ctrl) || ctrl is not ComboBox combo)
                return;

            try
            {
                DataTable dt = DatabaseService.ExecuteQuery(
                    $"SELECT [{fkColumn}] FROM [{lookupTable}] WHERE [Barcode] = ?",
                    new OleDbParameter("@Barcode", scannedBarcode.Trim())
                );
                if (dt.Rows.Count > 0)
                {
                    int resolvedId = Convert.ToInt32(dt.Rows[0][fkColumn]);
                    foreach (object item in combo.Items)
                    {
                        if (item is LookupItem li && li.ID == resolvedId)
                        {
                            combo.SelectedItem = li;
                            break;
                        }
                    }
                }
                else
                {
                    MessageBox.Show($"Scanned barcode '{scannedBarcode}' was not found in the database for {lookupTable}.", "Lookup Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error resolving scanned barcode lookup: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public class LookupItem
        {
            public int ID { get; set; }
            public string DisplayText { get; set; } = string.Empty;
            public override string ToString() => DisplayText;
        }
    }
}
