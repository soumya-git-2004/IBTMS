using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using IBTMS.Data;

namespace IBTMS.Controls
{
    public partial class KpiControl : UserControl
    {
        private int _successCount = 0;
        private int _underReviewCount = 0;
        private int _failedCount = 0;

        public KpiControl()
        {
            InitializeComponent();
            StyleDataGridView();
            StyleCharts();
        }

        private void KpiControl_Load(object sender, EventArgs e)
        {
            RefreshData();
        }

        private void StyleDataGridView()
        {
            dgvRecentTasks.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 244, 248);
            dgvRecentTasks.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvRecentTasks.DefaultCellStyle.SelectionBackColor = Color.DodgerBlue;
            dgvRecentTasks.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvRecentTasks.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgvRecentTasks.RowTemplate.Height = 32;

            dgvRecentTasks.ColumnHeadersDefaultCellStyle.BackColor = Color.Navy;
            dgvRecentTasks.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvRecentTasks.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            dgvRecentTasks.EnableHeadersVisualStyles = false;
        }

        private void StyleCharts()
        {
            // Set fonts for titles
            if (chartOutcomes.Titles.Count > 0)
            {
                chartOutcomes.Titles[0].Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
                chartOutcomes.Titles[0].ForeColor = Color.Navy;
            }
            if (chartLocations.Titles.Count > 0)
            {
                chartLocations.Titles[0].Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
                chartLocations.Titles[0].ForeColor = Color.Navy;
            }

            // Outer borders
            chartOutcomes.BorderlineColor = Color.LightGray;
            chartOutcomes.BorderlineDashStyle = ChartDashStyle.Solid;
            chartLocations.BorderlineColor = Color.LightGray;
            chartLocations.BorderlineDashStyle = ChartDashStyle.Solid;

            // Chart areas
            chartOutcomes.ChartAreas[0].BackColor = Color.White;
            chartLocations.ChartAreas[0].BackColor = Color.White;
            chartLocations.ChartAreas[0].AxisX.MajorGrid.LineColor = Color.FromArgb(230, 230, 230);
            chartLocations.ChartAreas[0].AxisY.MajorGrid.LineColor = Color.FromArgb(230, 230, 230);
            chartLocations.ChartAreas[0].AxisX.LabelStyle.Font = new Font("Segoe UI", 7.5F);
            chartLocations.ChartAreas[0].AxisY.LabelStyle.Font = new Font("Segoe UI", 7.5F);
        }

        public void RefreshData()
        {
            LoadKpiCards();
            BindOutcomeChart();
            BindLocationChart();
            LoadRecentTasks();
        }

        private void LoadKpiCards()
        {
            if (!DatabaseService.DatabaseExists) return;

            try
            {
                int trials = Convert.ToInt32(DatabaseService.ExecuteScalar("SELECT COUNT(*) FROM TaskDetails") ?? 0);
                int employees = Convert.ToInt32(DatabaseService.ExecuteScalar("SELECT COUNT(*) FROM EmployeeTable") ?? 0);
                int guns = Convert.ToInt32(DatabaseService.ExecuteScalar("SELECT COUNT(*) FROM GunTable") ?? 0);
                int instruments = Convert.ToInt32(DatabaseService.ExecuteScalar("SELECT COUNT(*) FROM InstrumentTable") ?? 0);
                int locations = Convert.ToInt32(DatabaseService.ExecuteScalar("SELECT COUNT(*) FROM LocationTable") ?? 0);

                // Fetch outcomes for rate
                _successCount = Convert.ToInt32(DatabaseService.ExecuteScalar("SELECT COUNT(*) FROM TaskDetails WHERE [Result] = 'Successful'") ?? 0);
                _underReviewCount = Convert.ToInt32(DatabaseService.ExecuteScalar("SELECT COUNT(*) FROM TaskDetails WHERE [Result] = 'Under Review'") ?? 0);
                _failedCount = Convert.ToInt32(DatabaseService.ExecuteScalar("SELECT COUNT(*) FROM TaskDetails WHERE [Result] = 'Failed'") ?? 0);

                double successRate = trials > 0 ? (double)_successCount / trials * 100.0 : 0.0;

                // KPI cards showing all record counts
                AddKpiLabel(pictureBox1, "TOTAL TRIALS", trials.ToString(), Color.FromArgb(52, 152, 219));       // Blue
                AddKpiLabel(pictureBox6, "EMPLOYEES", employees.ToString(), Color.FromArgb(155, 89, 182));       // Purple
                AddKpiLabel(pictureBox5, "GUNS", guns.ToString(), Color.FromArgb(46, 204, 113));                 // Green
                AddKpiLabel(pictureBox4, "INSTRUMENTS", instruments.ToString(), Color.FromArgb(230, 126, 34));   // Orange
                AddKpiLabel(pictureBox3, "LOCATIONS", locations.ToString(), Color.FromArgb(26, 188, 156));       // Teal
                AddKpiLabel(pictureBox2, "SUCCESS RATE", $"{successRate:F1}%", Color.FromArgb(231, 76, 60));     // Red
            }
            catch (Exception)
            {
                AddKpiLabel(pictureBox1, "TOTAL TRIALS", "0", Color.Navy);
                AddKpiLabel(pictureBox6, "EMPLOYEES", "0", Color.Navy);
                AddKpiLabel(pictureBox5, "GUNS", "0", Color.Navy);
                AddKpiLabel(pictureBox4, "INSTRUMENTS", "0", Color.Navy);
                AddKpiLabel(pictureBox3, "LOCATIONS", "0", Color.Navy);
                AddKpiLabel(pictureBox2, "SUCCESS RATE", "0.0%", Color.Navy);
            }
        }

        private void AddKpiLabel(PictureBox pb, string title, string val, Color bgColor)
        {
            pb.Controls.Clear();
            pb.BackColor = bgColor;
            pb.BorderStyle = BorderStyle.None;

            Label lblTitle = new()
            {
                Text = title,
                ForeColor = Color.White,
                Font = new Font("Segoe UI Semibold", 7.5F, FontStyle.Bold),
                Location = new Point(6, 6),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            Label lblValue = new()
            {
                Text = val,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                Location = new Point(6, 22),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            pb.Controls.Add(lblTitle);
            pb.Controls.Add(lblValue);
        }

        private void BindOutcomeChart()
        {
            Series series;
            if (chartOutcomes.Series.Count > 0)
            {
                series = chartOutcomes.Series[0];
                series.Points.Clear();
            }
            else
            {
                series = new Series("Outcomes")
                {
                    ChartArea = "ChartArea1"
                };
                chartOutcomes.Series.Add(series);
            }
            series.ChartType = SeriesChartType.Pie;

            int total = _successCount + _underReviewCount + _failedCount;
            if (total == 0) return;

            if (_successCount > 0) series.Points.AddXY("Successful", _successCount);
            if (_underReviewCount > 0) series.Points.AddXY("Under Review", _underReviewCount);
            if (_failedCount > 0) series.Points.AddXY("Failed", _failedCount);

            // Style each point
            foreach (var point in series.Points)
            {
                if (point.AxisLabel == "Successful") point.Color = Color.FromArgb(46, 204, 113);
                else if (point.AxisLabel == "Under Review") point.Color = Color.FromArgb(230, 126, 34);
                else if (point.AxisLabel == "Failed") point.Color = Color.FromArgb(231, 76, 60);

                point.Label = "#PERCENT{P0}";
                point.LegendText = "#VALX (#VALY)";
            }

            if (chartOutcomes.Legends.Count > 0)
            {
                chartOutcomes.Legends[0].Font = new Font("Segoe UI", 8F);
            }
        }

        private void BindLocationChart()
        {
            if (!DatabaseService.DatabaseExists) return;

            try
            {
                // Simple query — no ORDER BY to avoid MS Access issues
                string sql = @"
                    SELECT l.FiringPointName, COUNT(t.TaskID) AS TrialCount
                    FROM TaskDetails t
                    INNER JOIN LocationTable l ON t.LocationID = l.LocationID
                    GROUP BY l.FiringPointName";

                DataTable dt = DatabaseService.ExecuteQuery(sql);
                
                Series series;
                if (chartLocations.Series.Count > 0)
                {
                    series = chartLocations.Series[0];
                    series.Points.Clear();
                }
                else
                {
                    series = new Series("Locations")
                    {
                        ChartArea = "ChartArea2"
                    };
                    chartLocations.Series.Add(series);
                }
                series.ChartType = SeriesChartType.Column;
                series.XValueType = ChartValueType.String;
                series.IsXValueIndexed = true;

                if (dt.Rows.Count == 0) return;

                // Distinct colors for each bar
                Color[] barColors = {
                    Color.FromArgb(52, 152, 219),
                    Color.FromArgb(46, 204, 113),
                    Color.FromArgb(230, 126, 34),
                    Color.FromArgb(155, 89, 182),
                    Color.FromArgb(231, 76, 60),
                    Color.FromArgb(26, 188, 156)
                };

                int colorIdx = 0;
                foreach (DataRow row in dt.Rows)
                {
                    string locName = row["FiringPointName"]?.ToString() ?? "Unknown";
                    int count = Convert.ToInt32(row["TrialCount"]);
                    
                    int ptIdx = series.Points.AddXY(locName, count);
                    DataPoint dp = series.Points[ptIdx];
                    dp.Color = barColors[colorIdx % barColors.Length];
                    dp.Label = count.ToString();
                    dp.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
                    dp.LabelForeColor = Color.Navy;
                    
                    colorIdx++;
                }

                series["PointWidth"] = "0.5";

                // Configure chart area so ALL bars are visible
                ChartArea area = chartLocations.ChartAreas[0];
                area.AxisX.Interval = 1;
                area.AxisX.MajorGrid.Enabled = false;
                area.AxisX.LabelStyle.Font = new Font("Segoe UI", 8F);
                area.AxisX.LabelStyle.Angle = 0;
                area.AxisX.LabelStyle.Enabled = true;

                // Add Firing Point title under the bar graph
                area.AxisX.Title = "Firing Point";
                area.AxisX.TitleFont = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
                area.AxisX.TitleForeColor = Color.Navy;

                area.AxisY.MajorGrid.LineColor = Color.FromArgb(230, 230, 230);
                area.AxisY.LabelStyle.Font = new Font("Segoe UI", 8F);
                area.AxisY.Title = "Trial Count";
                area.AxisY.TitleFont = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
                area.AxisY.TitleForeColor = Color.Navy;

                // Force the X axis to show all categories
                area.AxisX.Minimum = 0.5;
                area.AxisX.Maximum = dt.Rows.Count + 0.5;

                area.RecalculateAxesScale();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error binding location chart: " + ex.ToString());
            }
        }

        private void LoadRecentTasks()
        {
            dgvRecentTasks.Rows.Clear();

            if (!DatabaseService.DatabaseExists) return;

            try
            {
                string sql = @"
                    SELECT TOP 10 
                        t.TaskID, 
                        t.TaskDate, 
                        e.EmployeeName, 
                        g.GunName, 
                        i.InstrumentName, 
                        l.FiringPointName, 
                        t.Result
                    FROM ((((TaskDetails t
                    LEFT JOIN EmployeeTable e ON t.EmployeeID = e.EmployeeID)
                    LEFT JOIN GunTable g ON t.GunID = g.GunID)
                    LEFT JOIN InstrumentTable i ON t.InstrumentID = i.InstrumentID)
                    LEFT JOIN LocationTable l ON t.LocationID = l.LocationID)
                    ORDER BY t.TaskID DESC";

                DataTable dt = DatabaseService.ExecuteQuery(sql);

                foreach (DataRow row in dt.Rows)
                {
                    string dateStr = row["TaskDate"] != DBNull.Value ? Convert.ToDateTime(row["TaskDate"]).ToString("dd-MM-yyyy") : string.Empty;
                    int rowIndex = dgvRecentTasks.Rows.Add(
                        row["TaskID"],
                        dateStr,
                        row["EmployeeName"],
                        row["GunName"],
                        row["InstrumentName"],
                        row["FiringPointName"],
                        row["Result"]
                    );

                    // Style Result cell with accents
                    DataGridViewCell resultCell = dgvRecentTasks.Rows[rowIndex].Cells["coolResult"];
                    string resultVal = row["Result"]?.ToString() ?? string.Empty;
                    if (resultVal == "Successful")
                    {
                        resultCell.Style.ForeColor = Color.ForestGreen;
                        resultCell.Style.SelectionForeColor = Color.LightGreen;
                        resultCell.Style.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                    }
                    else if (resultVal == "Under Review")
                    {
                        resultCell.Style.ForeColor = Color.DarkOrange;
                        resultCell.Style.SelectionForeColor = Color.Orange;
                        resultCell.Style.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                    }
                    else if (resultVal == "Failed")
                    {
                        resultCell.Style.ForeColor = Color.Firebrick;
                        resultCell.Style.SelectionForeColor = Color.Coral;
                        resultCell.Style.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                    }
                }
            }
            catch
            {
                // Fallback to sample rows if database fails
                dgvRecentTasks.Rows.Add("T001", "01-06-2026", "Ankit", "INSAS", "Chronograph", "Chandipur", "Success");
                dgvRecentTasks.Rows.Add("T002", "02-06-2026", "Rahul", "AK-47", "Radar", "Balasore", "Pending");
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
        }
    }
}
