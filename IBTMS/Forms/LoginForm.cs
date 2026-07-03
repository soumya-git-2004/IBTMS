using System.Data;
using System.Data.OleDb;
using IBTMS.Data;

namespace IBTMS.Forms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            AcceptButton = button1;
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            Text = "IBT-MS Login";
            label6.ForeColor = Color.Firebrick;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;

            // Ensure database and UserTable are initialized
            DatabaseService.InitializeDatabase();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string userName = textBox1.Text.Trim();
            string password = textBox2.Text;

            if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password))
            {
                label6.Text = "Enter username and password.";
                return;
            }

            if (!DatabaseService.DatabaseExists)
            {
                label6.Text = "Database file was not found.";
                MessageBox.Show(
                    $"Could not find the Access database at:{Environment.NewLine}{DatabaseService.DatabasePath}",
                    "Database missing",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            try
            {
                DatabaseService.TestConnection();

                // Authenticate against UserTable using parameterized query
                string sql = "SELECT [UserRole] FROM UserTable WHERE Username = ? AND [Password] = ?";
                OleDbParameter pUser = new("?", userName);
                OleDbParameter pPass = new("?", password);

                DataTable dt = DatabaseService.ExecuteQuery(sql, pUser, pPass);
                if (dt.Rows.Count == 0)
                {
                    label6.Text = "Invalid username or password.";
                    return;
                }

                // Set active session context
                Session.Username = userName;
                Session.Role = dt.Rows[0]["UserRole"]?.ToString() ?? "Viewer";
            }
            catch (Exception ex)
            {
                label6.Text = "Authentication failed.";
                MessageBox.Show(
                    ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            using DashboardForm dashboard = new();
            Hide();
            dashboard.ShowDialog(this);
            Show();
            textBox1.Clear();
            textBox2.Clear();
            label6.Text = string.Empty;
            textBox1.Focus();
        }

        private void checkBox1_CheckedChanged(object? sender, EventArgs e)
        {
            textBox2.PasswordChar = checkBox1.Checked ? '\0' : '*';
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show("Please contact the system administrator to reset your username or password.", "Account help");
        }

        private void linkLabel3_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show("New user registration is not implemented yet.", "Sign up");
        }

        private void label1_Click_2(object sender, EventArgs e)
        {
            linkLabel1_LinkClicked(sender, new LinkLabelLinkClickedEventArgs(linkLabel1.Links[0]));
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
        }

        private void label4_Click(object sender, EventArgs e)
        {
        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {
        }

        private void btnFaceLogin_Click(object sender, EventArgs e)
        {
            if (!DatabaseService.DatabaseExists)
            {
                label6.Text = "Database file was not found.";
                return;
            }

            using FaceLoginForm faceLogin = new();
            if (faceLogin.ShowDialog(this) == DialogResult.OK)
            {
                // Facial login succeeded. Session is set by FaceLoginForm.
                using DashboardForm dashboard = new();
                Hide();
                dashboard.ShowDialog(this);
                Show();
                textBox1.Clear();
                textBox2.Clear();
                label6.Text = string.Empty;
                textBox1.Focus();
            }
        }
    }
}
