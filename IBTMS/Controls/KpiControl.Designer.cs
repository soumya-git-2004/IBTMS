namespace IBTMS.Controls
{
    partial class KpiControl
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
            components = new System.ComponentModel.Container();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title1 = new System.Windows.Forms.DataVisualization.Charting.Title();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title2 = new System.Windows.Forms.DataVisualization.Charting.Title();
            bindingSource1 = new BindingSource(components);
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox4 = new PictureBox();
            pictureBox5 = new PictureBox();
            pictureBox6 = new PictureBox();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            dgvRecentTasks = new DataGridView();
            colTaskID = new DataGridViewTextBoxColumn();
            colTaskDate = new DataGridViewTextBoxColumn();
            colEmoloyeeName = new DataGridViewTextBoxColumn();
            colGunName = new DataGridViewTextBoxColumn();
            colInstrumentName = new DataGridViewTextBoxColumn();
            colLocation = new DataGridViewTextBoxColumn();
            coolResult = new DataGridViewTextBoxColumn();
            chartOutcomes = new System.Windows.Forms.DataVisualization.Charting.Chart();
            chartLocations = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvRecentTasks).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartOutcomes).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartLocations).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(15, 10);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(115, 65);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Location = new Point(665, 10);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(135, 65);
            pictureBox2.TabIndex = 1;
            pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Location = new Point(535, 10);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(115, 65);
            pictureBox3.TabIndex = 2;
            pictureBox3.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.Location = new Point(405, 10);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(115, 65);
            pictureBox4.TabIndex = 3;
            pictureBox4.TabStop = false;
            // 
            // pictureBox5
            // 
            pictureBox5.Location = new Point(275, 10);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(115, 65);
            pictureBox5.TabIndex = 4;
            pictureBox5.TabStop = false;
            // 
            // pictureBox6
            // 
            pictureBox6.Location = new Point(145, 10);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(115, 65);
            pictureBox6.TabIndex = 5;
            pictureBox6.TabStop = false;
            // 
            // dgvRecentTasks
            // 
            dgvRecentTasks.AllowUserToAddRows = false;
            dgvRecentTasks.AllowUserToDeleteRows = false;
            dgvRecentTasks.AutoGenerateColumns = false;
            dgvRecentTasks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRecentTasks.BackgroundColor = Color.White;
            dgvRecentTasks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRecentTasks.Columns.AddRange(new DataGridViewColumn[] { colTaskID, colTaskDate, colEmoloyeeName, colGunName, colInstrumentName, colLocation, coolResult });
            dgvRecentTasks.Location = new Point(15, 295);
            dgvRecentTasks.MultiSelect = false;
            dgvRecentTasks.Name = "dgvRecentTasks";
            dgvRecentTasks.ReadOnly = true;
            dgvRecentTasks.RowHeadersVisible = false;
            dgvRecentTasks.RowHeadersWidth = 51;
            dgvRecentTasks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRecentTasks.Size = new Size(785, 140);
            dgvRecentTasks.TabIndex = 12;
            dgvRecentTasks.CellContentClick += dataGridView1_CellContentClick_1;
            // 
            // colTaskID
            // 
            colTaskID.HeaderText = "Task ID";
            colTaskID.MinimumWidth = 6;
            colTaskID.Name = "colTaskID";
            colTaskID.ReadOnly = true;
            // 
            // colTaskDate
            // 
            colTaskDate.HeaderText = "Task Date";
            colTaskDate.MinimumWidth = 6;
            colTaskDate.Name = "colTaskDate";
            colTaskDate.ReadOnly = true;
            // 
            // colEmoloyeeName
            // 
            colEmoloyeeName.HeaderText = "Employee Name";
            colEmoloyeeName.MinimumWidth = 6;
            colEmoloyeeName.Name = "colEmoloyeeName";
            colEmoloyeeName.ReadOnly = true;
            // 
            // colGunName
            // 
            colGunName.HeaderText = "Gun Name";
            colGunName.MinimumWidth = 6;
            colGunName.Name = "colGunName";
            colGunName.ReadOnly = true;
            // 
            // colInstrumentName
            // 
            colInstrumentName.HeaderText = "Instrument Name";
            colInstrumentName.MinimumWidth = 6;
            colInstrumentName.Name = "colInstrumentName";
            colInstrumentName.ReadOnly = true;
            // 
            // colLocation
            // 
            colLocation.HeaderText = "Location";
            colLocation.MinimumWidth = 6;
            colLocation.Name = "colLocation";
            colLocation.ReadOnly = true;
            // 
            // coolResult
            // 
            coolResult.HeaderText = "Result";
            coolResult.MinimumWidth = 6;
            coolResult.Name = "coolResult";
            coolResult.ReadOnly = true;
            // 
            // chartOutcomes
            // 
            chartArea1.Name = "ChartArea1";
            chartOutcomes.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chartOutcomes.Legends.Add(legend1);
            chartOutcomes.Location = new Point(15, 85);
            chartOutcomes.Name = "chartOutcomes";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Outcomes";
            chartOutcomes.Series.Add(series1);
            chartOutcomes.Size = new Size(375, 200);
            chartOutcomes.TabIndex = 13;
            chartOutcomes.Text = "chartOutcomes";
            title1.Name = "Title1";
            title1.Text = "Trial Outcomes Breakdown";
            chartOutcomes.Titles.Add(title1);
            // 
            // chartLocations
            // 
            chartArea2.Name = "ChartArea2";
            chartLocations.ChartAreas.Add(chartArea2);
            legend2.Enabled = false; // Hide legend for simple bar chart
            legend2.Name = "Legend2";
            chartLocations.Legends.Add(legend2);
            chartLocations.Location = new Point(405, 85);
            chartLocations.Name = "chartLocations";
            series2.ChartArea = "ChartArea2";
            series2.Legend = "Legend2";
            series2.Name = "Locations";
            chartLocations.Series.Add(series2);
            chartLocations.Size = new Size(395, 200);
            chartLocations.TabIndex = 14;
            chartLocations.Text = "chartLocations";
            title2.Name = "Title2";
            title2.Text = "Trials by Firing Range";
            chartLocations.Titles.Add(title2);
            // 
            // KpiControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(chartLocations);
            Controls.Add(chartOutcomes);
            Controls.Add(dgvRecentTasks);
            Controls.Add(pictureBox6);
            Controls.Add(pictureBox5);
            Controls.Add(pictureBox4);
            Controls.Add(pictureBox3);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Name = "KpiControl";
            Size = new Size(819, 449);
            Load += KpiControl_Load;
            ((System.ComponentModel.ISupportInitialize)bindingSource1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvRecentTasks).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartOutcomes).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartLocations).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private BindingSource bindingSource1;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private PictureBox pictureBox4;
        private PictureBox pictureBox5;
        private PictureBox pictureBox6;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private DataGridView dgvRecentTasks;
        private DataGridViewTextBoxColumn colTaskID;
        private DataGridViewTextBoxColumn colTaskDate;
        private DataGridViewTextBoxColumn colEmoloyeeName;
        private DataGridViewTextBoxColumn colGunName;
        private DataGridViewTextBoxColumn colInstrumentName;
        private DataGridViewTextBoxColumn colLocation;
        private DataGridViewTextBoxColumn coolResult;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartOutcomes;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartLocations;
    }
}
