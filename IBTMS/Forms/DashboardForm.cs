using System;
using System.Drawing;
using System.Windows.Forms;
using IBTMS.Controls;
using IBTMS.Data;

namespace IBTMS.Forms
{
    public partial class DashboardForm : Form
    {
        private readonly ManagementMenu _homeMenu = new();
        private readonly KpiControl _kpiControl = new();
        private readonly TableViewerControl _tableViewer = new();
        private readonly UserManagementControl _userManagement = new();
        private readonly BarcodeGeneratorControl _barcodeGenerator = new();

        public DashboardForm()
        {
            InitializeComponent();
            _homeMenu.TableRequested += HomeMenu_TableRequested;

            // Format sidebar layout and parent-child picture box alignment
            Button[] sideButtons = { button1, button2, button3, button4, button5, button6, button8, button7 };
            PictureBox[] sideIcons = { pictureBox1, pictureBox2, pictureBox3, pictureBox4, pictureBox5, pictureBox6, pictureBox12, pictureBox8 };
            string[] buttonTexts = { "Dashboard", "Location Table", "Instrument Table", "Employee Table", "Gun Table", "Trial Tasks", "KPI Metrics", "Logout" };

            // Set up indicator bar
            panel3.Parent = panel1;
            panel3.BackColor = Color.DodgerBlue;
            panel3.Width = 6;
            panel3.Height = 36;
            panel3.Location = new Point(0, button1.Location.Y);
            panel3.BringToFront();

            for (int i = 0; i < sideButtons.Length; i++)
            {
                Button btn = sideButtons[i];
                PictureBox icon = sideIcons[i];

                btn.Location = new Point(14, btn.Location.Y);
                btn.Size = new Size(278, 36);
                btn.TextAlign = ContentAlignment.MiddleLeft;
                btn.Padding = new Padding(45, 0, 0, 0);
                btn.Text = buttonTexts[i];

                // Reparent picturebox icon inside button for correct transparency relative to active selection highlight
                icon.Parent = btn;
                icon.Location = new Point(12, 6);
                icon.Size = new Size(24, 24);
                icon.BackColor = Color.Transparent;
                icon.BringToFront();
            }

            // Dynamically add User Management button if user is Admin
            if (Session.Role == "Admin")
            {
                Button btnUserMgmt = new()
                {
                    Name = "btnUserMgmt",
                    Text = "User Management",
                    BackColor = Color.Navy,
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 10.8F, FontStyle.Regular),
                    FlatStyle = FlatStyle.Flat,
                    Location = new Point(14, 386),
                    Size = new Size(278, 36),
                    TextAlign = ContentAlignment.MiddleLeft,
                    Padding = new Padding(45, 0, 0, 0),
                    UseVisualStyleBackColor = false
                };
                btnUserMgmt.FlatAppearance.BorderSize = 0;
                btnUserMgmt.Click += (s, e) =>
                {
                    SetActiveButton(btnUserMgmt);
                    label2.Text = "User Management";
                    label3.Text = "Create and manage system user credentials and roles";
                    _userManagement.RefreshData();
                    ShowView(_userManagement);
                };
                panel1.Controls.Add(btnUserMgmt);
            }

            // Dynamically add Barcode/QR Generator button
            Button btnBarcodeGen = new()
            {
                Name = "btnBarcodeGen",
                Text = "Barcode/QR Generator",
                BackColor = Color.Navy,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10.8F, FontStyle.Regular),
                FlatStyle = FlatStyle.Flat,
                Location = new Point(14, Session.Role == "Admin" ? 428 : 386),
                Size = new Size(278, 36),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(45, 0, 0, 0),
                UseVisualStyleBackColor = false
            };
            btnBarcodeGen.FlatAppearance.BorderSize = 0;
            btnBarcodeGen.Click += (s, e) =>
            {
                SetActiveButton(btnBarcodeGen);
                label2.Text = "Barcode & QR Generator";
                label3.Text = "Generate, save, and print asset identification labels";
                _barcodeGenerator.RefreshData();
                ShowView(_barcodeGenerator);
            };
            panel1.Controls.Add(btnBarcodeGen);

            // Set initial view
            SetActiveButton(button1);
            ShowView(_homeMenu);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SetActiveButton(button1);
            label2.Text = "IBT-MS Dashboard";
            label3.Text = "Integrated Ballistic Trial Management System";
            ShowView(_homeMenu);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SetActiveButton(button2);
            LoadTable("LocationTable", "Location Table", "Manage firing point locations and safety levels");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            SetActiveButton(button3);
            LoadTable("InstrumentTable", "Instrument Table", "Manage equipment inventory, calibration, and status");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            SetActiveButton(button4);
            LoadTable("EmployeeTable", "Employee Table", "Manage employee records and designations");
        }

        private void button5_Click(object sender, EventArgs e)
        {
            SetActiveButton(button5);
            LoadTable("GunTable", "Gun Table", "Manage trial firearms, calibers, and status");
        }

        private void button6_Click(object sender, EventArgs e)
        {
            SetActiveButton(button6);
            LoadTable("TaskDetails", "Trial Tasks", "Log and manage ballistic trials and test records");
        }

        private void button8_Click(object sender, EventArgs e)
        {
            SetActiveButton(button8);
            label2.Text = "Performance Indicators";
            label3.Text = "Real-time trial statistics and outcome metrics";
            _kpiControl.RefreshData();
            ShowView(_kpiControl);
        }

        private void HomeMenu_TableRequested(object? sender, string tableName)
        {
            Button? targetButton = tableName switch
            {
                "LocationTable" => button2,
                "InstrumentTable" => button3,
                "EmployeeTable" => button4,
                "GunTable" => button5,
                "TaskDetails" => button6,
                _ => null
            };

            if (targetButton != null)
            {
                SetActiveButton(targetButton);
            }

            string title = tableName == "TaskDetails" ? "Trial Tasks" : FormatTitle(tableName);
            string subtitle = tableName switch
            {
                "LocationTable" => "Manage firing point locations and safety levels",
                "InstrumentTable" => "Manage equipment inventory, calibration, and status",
                "EmployeeTable" => "Manage employee records and designations",
                "GunTable" => "Manage trial firearms, calibers, and status",
                "TaskDetails" => "Log and manage ballistic trials and test records",
                _ => ""
            };

            LoadTable(tableName, title, subtitle);
        }

        private string FormatTitle(string tableName)
        {
            System.Text.StringBuilder sb = new();
            foreach (char c in tableName)
            {
                if (sb.Length > 0 && char.IsUpper(c)) sb.Append(' ');
                sb.Append(c);
            }
            return sb.ToString();
        }

        private void LoadTable(string tableName, string title, string subtitle)
        {
            label2.Text = title;
            label3.Text = subtitle;
            _tableViewer.LoadTable(tableName, title);
            ShowView(_tableViewer);
        }

        private void ShowView(Control control)
        {
            panelContent.Controls.Clear();
            control.Dock = DockStyle.Fill;
            panelContent.Controls.Add(control);
        }

        private void SetActiveButton(Button activeButton)
        {
            // Reset all side menu buttons to Navy except the logout button
            foreach (Control ctrl in panel1.Controls)
            {
                if (ctrl is Button btn && btn != button7)
                {
                    btn.BackColor = Color.Navy;
                }
            }
            activeButton.BackColor = Color.DodgerBlue;

            // Align highlight bar (panel3)
            panel3.Location = new Point(0, activeButton.Location.Y);
            panel3.Height = activeButton.Height;
            panel3.BringToFront();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
