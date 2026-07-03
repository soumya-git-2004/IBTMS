using System;
using System.Drawing;
using System.Windows.Forms;

namespace IBTMS.Controls
{
    public partial class ManagementMenu : UserControl
    {
        public event EventHandler<string>? TableRequested;

        public ManagementMenu()
        {
            InitializeComponent();

            // Match background colors with parent tiles
            pictureBox8.BackColor = Color.ForestGreen;
            pictureBox7.BackColor = Color.Blue;

            // Wire up Paint event handlers for GDI+ icon drawing
            pictureBox6.Paint += (s, e) => DrawIcon(s, e, "📍"); // Location
            pictureBox8.Paint += (s, e) => DrawIcon(s, e, "🔫"); // Gun
            pictureBox7.Paint += (s, e) => DrawIcon(s, e, "👥"); // Employee
            pictureBox9.Paint += (s, e) => DrawIcon(s, e, "🔬"); // Instrument
            pictureBox10.Paint += (s, e) => DrawIcon(s, e, "📋"); // Task Details
        }

        private void DrawIcon(object? sender, PaintEventArgs e, string iconChar)
        {
            if (sender is not PictureBox pb) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            using (SolidBrush bgBrush = new(pb.BackColor))
            {
                g.FillRectangle(bgBrush, pb.ClientRectangle);
            }

            using (Font iconFont = new("Segoe UI Emoji", 26F))
            {
                SizeF size = g.MeasureString(iconChar, iconFont);
                float x = (pb.Width - size.Width) / 2;
                float y = (pb.Height - size.Height) / 2;

                g.DrawString(iconChar, iconFont, Brushes.White, x, y);
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            TableRequested?.Invoke(this, "LocationTable");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            TableRequested?.Invoke(this, "GunTable");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            TableRequested?.Invoke(this, "EmployeeTable");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            TableRequested?.Invoke(this, "InstrumentTable");
        }

        private void button6_Click(object sender, EventArgs e)
        {
            TableRequested?.Invoke(this, "TaskDetails");
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
