using System;
using System.Data;
using System.Data.OleDb;
using System.Text;
using System.Windows.Forms;
using IBTMS.Data;
using IBTMS.Forms;

namespace IBTMS.Controls
{
    public partial class TableViewerControl : UserControl
    {
        public string TableName { get; private set; } = string.Empty;
        public string DisplayName { get; private set; } = string.Empty;
        private DataTable? _tableData;

        public TableViewerControl()
        {
            InitializeComponent();
            StyleDataGridView();
        }

        private void StyleDataGridView()
        {
            dgvTableData.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 244, 248);
            dgvTableData.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvTableData.DefaultCellStyle.SelectionBackColor = Color.DodgerBlue;
            dgvTableData.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvTableData.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgvTableData.RowTemplate.Height = 32;

            dgvTableData.ColumnHeadersDefaultCellStyle.BackColor = Color.Navy;
            dgvTableData.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvTableData.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            dgvTableData.EnableHeadersVisualStyles = false;
        }

        public void LoadTable(string tableName, string displayName)
        {
            TableName = tableName;
            DisplayName = displayName;
            lblTitle.Text = displayName;

            // Role-based authorization for editing data
            bool canModify = Session.Role == "Admin" || Session.Role == "Operator";
            btnAdd.Visible = canModify;
            btnEdit.Visible = canModify;
            btnDelete.Visible = canModify;

            RefreshData();
        }

        public void RefreshData()
        {
            try
            {
                string sql;
                if (TableName == "TaskDetails")
                {
                    // For TaskDetails, we load a joined view resolving IDs to Names
                    sql = @"
                        SELECT 
                            t.TaskID, 
                            t.TaskDate, 
                            e.EmployeeName, 
                            g.GunName, 
                            i.InstrumentName, 
                            l.FiringPointName AS Location, 
                            t.TaskDescription, 
                            t.Result, 
                            t.Remarks
                        FROM ((((TaskDetails t
                        LEFT JOIN EmployeeTable e ON t.EmployeeID = e.EmployeeID)
                        LEFT JOIN GunTable g ON t.GunID = g.GunID)
                        LEFT JOIN InstrumentTable i ON t.InstrumentID = i.InstrumentID)
                        LEFT JOIN LocationTable l ON t.LocationID = l.LocationID)
                        ORDER BY t.TaskID DESC";
                }
                else
                {
                    sql = $"SELECT * FROM [{TableName}] ORDER BY [{GetPrimaryKeyColumn()}] DESC";
                }

                _tableData = DatabaseService.ExecuteQuery(sql);
                dgvTableData.DataSource = _tableData;

                // Format Column Headers nicely
                foreach (DataGridViewColumn col in dgvTableData.Columns)
                {
                    col.HeaderText = FormatHeaderName(col.Name);
                }

                lblCount.Text = $"Total Rows: {dgvTableData.Rows.Count}";
                txtSearch.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GetPrimaryKeyColumn()
        {
            if (TableName == "TaskDetails") return "TaskID";
            return TableName.Replace("Table", "") + "ID";
        }

        private string FormatHeaderName(string rawName)
        {
            // Simple camelCase / PascalCase spacer
            StringBuilder sb = new();
            foreach (char c in rawName)
            {
                if (sb.Length > 0 && char.IsUpper(c))
                {
                    sb.Append(' ');
                }
                sb.Append(c);
            }
            return sb.ToString();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (_tableData == null) return;

            string filterText = txtSearch.Text.Trim().Replace("'", "''");
            if (string.IsNullOrEmpty(filterText))
            {
                _tableData.DefaultView.RowFilter = string.Empty;
            }
            else
            {
                StringBuilder filter = new();
                bool isNumeric = int.TryParse(filterText, out int numVal);

                foreach (DataColumn col in _tableData.Columns)
                {
                    if (col.DataType == typeof(string))
                    {
                        if (filter.Length > 0) filter.Append(" OR ");
                        filter.Append($"[{col.ColumnName}] LIKE '%{filterText}%'");
                    }
                    else if (isNumeric && (col.DataType == typeof(int) || col.DataType == typeof(short) || col.DataType == typeof(long)))
                    {
                        if (filter.Length > 0) filter.Append(" OR ");
                        filter.Append($"[{col.ColumnName}] = {numVal}");
                    }
                }
                _tableData.DefaultView.RowFilter = filter.ToString();
            }
            lblCount.Text = $"Total Rows: {dgvTableData.Rows.Count}";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using DataEntryForm entryForm = new(TableName, null);
            if (entryForm.ShowDialog(this) == DialogResult.OK)
            {
                RefreshData();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvTableData.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a record to edit.", "No selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idValue = Convert.ToInt32(dgvTableData.SelectedRows[0].Cells[GetPrimaryKeyColumn()].Value);
            
            // Query the single raw record from the database to ensure we get its raw foreign keys, not joined names
            string pk = GetPrimaryKeyColumn();
            DataTable dt = DatabaseService.ExecuteQuery($"SELECT * FROM [{TableName}] WHERE [{pk}] = {idValue}");
            if (dt.Rows.Count > 0)
            {
                using DataEntryForm entryForm = new(TableName, dt.Rows[0]);
                if (entryForm.ShowDialog(this) == DialogResult.OK)
                {
                    RefreshData();
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvTableData.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a record to delete.", "No selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to permanently delete the selected record?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    int idValue = Convert.ToInt32(dgvTableData.SelectedRows[0].Cells[GetPrimaryKeyColumn()].Value);
                    string pk = GetPrimaryKeyColumn();
                    DatabaseService.ExecuteNonQuery($"DELETE FROM [{TableName}] WHERE [{pk}] = {idValue}");
                    RefreshData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting record: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnScanSearch_Click(object sender, EventArgs e)
        {
            using DeviceScannerForm scanner = new(TableName, GetPrimaryKeyColumn());
            if (scanner.ShowDialog(this) == DialogResult.OK)
            {
                txtSearch.Text = scanner.ScannedValue;
            }
        }
    }
}
