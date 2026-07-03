namespace IBTMS.Controls
{
    partial class TableViewerControl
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
            lblCount = new Label();
            lblTitle = new Label();
            txtSearch = new TextBox();
            lblSearch = new Label();
            btnScanSearch = new Button();
            panelActions = new Panel();
            btnDelete = new Button();
            btnEdit = new Button();
            btnAdd = new Button();
            dgvTableData = new DataGridView();
            panelHeader.SuspendLayout();
            panelActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTableData).BeginInit();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.Navy;
            panelHeader.Controls.Add(lblCount);
            panelHeader.Controls.Add(lblTitle);
            panelHeader.Controls.Add(txtSearch);
            panelHeader.Controls.Add(lblSearch);
            panelHeader.Controls.Add(btnScanSearch);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(819, 70);
            panelHeader.TabIndex = 0;
            // 
            // lblCount
            // 
            lblCount.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            lblCount.AutoSize = true;
            lblCount.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblCount.ForeColor = Color.LightSteelBlue;
            lblCount.Location = new Point(18, 41);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(110, 23);
            lblCount.TabIndex = 3;
            lblCount.Text = "Total Rows: 0";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(14, 4);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(207, 38);
            lblTitle.TabIndex = 2;
            lblTitle.Text = "Database Table";
            // 
            // txtSearch
            // 
            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtSearch.Font = new Font("Segoe UI", 10.2F);
            txtSearch.Location = new Point(550, 20);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(180, 30);
            txtSearch.TabIndex = 1;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // lblSearch
            // 
            lblSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            lblSearch.ForeColor = Color.White;
            lblSearch.Location = new Point(475, 23);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(71, 25);
            lblSearch.TabIndex = 0;
            lblSearch.Text = "Search:";
            // 
            // btnScanSearch
            // 
            btnScanSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnScanSearch.BackColor = Color.Navy;
            btnScanSearch.FlatStyle = FlatStyle.Flat;
            btnScanSearch.FlatAppearance.BorderSize = 0;
            btnScanSearch.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            btnScanSearch.ForeColor = Color.White;
            btnScanSearch.Location = new Point(740, 20);
            btnScanSearch.Name = "btnScanSearch";
            btnScanSearch.Size = new Size(60, 30);
            btnScanSearch.TabIndex = 4;
            btnScanSearch.Text = "🔍 Scan";
            btnScanSearch.UseVisualStyleBackColor = false;
            btnScanSearch.Click += btnScanSearch_Click;
            // 
            // panelActions
            // 
            panelActions.BackColor = Color.FromArgb(235, 240, 245);
            panelActions.Controls.Add(btnDelete);
            panelActions.Controls.Add(btnEdit);
            panelActions.Controls.Add(btnAdd);
            panelActions.Dock = DockStyle.Bottom;
            panelActions.Location = new Point(0, 400);
            panelActions.Name = "panelActions";
            panelActions.Size = new Size(819, 55);
            panelActions.TabIndex = 1;
            // 
            // btnDelete
            // 
            btnDelete.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDelete.BackColor = Color.Firebrick;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(685, 10);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(120, 35);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Delete Record";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnEdit
            // 
            btnEdit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnEdit.BackColor = Color.DodgerBlue;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.FlatAppearance.BorderSize = 0;
            btnEdit.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnEdit.ForeColor = Color.White;
            btnEdit.Location = new Point(545, 10);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(120, 35);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "Edit Record";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnAdd
            // 
            btnAdd.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAdd.BackColor = Color.ForestGreen;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(405, 10);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(120, 35);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Add Record";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // dgvTableData
            // 
            dgvTableData.AllowUserToAddRows = false;
            dgvTableData.AllowUserToDeleteRows = false;
            dgvTableData.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTableData.BackgroundColor = Color.White;
            dgvTableData.BorderStyle = BorderStyle.None;
            dgvTableData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTableData.Dock = DockStyle.Fill;
            dgvTableData.Location = new Point(0, 70);
            dgvTableData.MultiSelect = false;
            dgvTableData.Name = "dgvTableData";
            dgvTableData.ReadOnly = true;
            dgvTableData.RowHeadersVisible = false;
            dgvTableData.RowHeadersWidth = 51;
            dgvTableData.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTableData.Size = new Size(819, 330);
            dgvTableData.TabIndex = 2;
            // 
            // TableViewerControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dgvTableData);
            Controls.Add(panelActions);
            Controls.Add(panelHeader);
            Name = "TableViewerControl";
            Size = new Size(819, 455);
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelActions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTableData).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Label lblTitle;
        private TextBox txtSearch;
        private Label lblSearch;
        private Panel panelActions;
        private Button btnDelete;
        private Button btnEdit;
        private Button btnAdd;
        private DataGridView dgvTableData;
        private Label lblCount;
        private Button btnScanSearch;
    }
}
