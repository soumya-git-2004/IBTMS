namespace IBTMS.Forms
{
    partial class LoginForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label2 = new Label();
            button1 = new Button();
            label3 = new Label();
            groupBox1 = new GroupBox();
            label7 = new Label();
            label1 = new Label();
            linkLabel3 = new LinkLabel();
            linkLabel1 = new LinkLabel();
            checkBox1 = new CheckBox();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            label6 = new Label();
            label4 = new Label();
            label5 = new Label();
            pictureBox3 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            btnFaceLogin = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Nirmala UI", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.HotTrack;
            label2.Location = new Point(101, 258);
            label2.Name = "label2";
            label2.Size = new Size(194, 140);
            label2.TabIndex = 2;
            label2.Text = "  INTEGRATED \r\nBALLISTIC TRIAL\r\n MANAGEMENT\r\n      SYSTEM\r\n";
            label2.Click += label2_Click;
            // 
            // button1
            // 
            button1.BackColor = SystemColors.HotTrack;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Popup;
            button1.ForeColor = Color.AliceBlue;
            button1.Location = new Point(50, 280);
            button1.Name = "button1";
            button1.Size = new Size(140, 40);
            button1.TabIndex = 3;
            button1.Text = "SIGN IN";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // btnFaceLogin
            // 
            btnFaceLogin.BackColor = Color.Navy;
            btnFaceLogin.FlatAppearance.BorderSize = 0;
            btnFaceLogin.FlatStyle = FlatStyle.Popup;
            btnFaceLogin.ForeColor = Color.AliceBlue;
            btnFaceLogin.Location = new Point(210, 280);
            btnFaceLogin.Name = "btnFaceLogin";
            btnFaceLogin.Size = new Size(140, 40);
            btnFaceLogin.TabIndex = 20;
            btnFaceLogin.Text = "FACE SIGN IN";
            btnFaceLogin.UseVisualStyleBackColor = false;
            btnFaceLogin.Click += btnFaceLogin_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Calisto MT", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.HotTrack;
            label3.Location = new Point(131, 12);
            label3.Name = "label3";
            label3.Size = new Size(93, 32);
            label3.TabIndex = 4;
            label3.Text = "Log in";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.White;
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(linkLabel3);
            groupBox1.Controls.Add(linkLabel1);
            groupBox1.Controls.Add(checkBox1);
            groupBox1.Controls.Add(textBox2);
            groupBox1.Controls.Add(textBox1);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(pictureBox3);
            groupBox1.Controls.Add(pictureBox2);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(btnFaceLogin);
            groupBox1.FlatStyle = FlatStyle.Flat;
            groupBox1.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(357, 31);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(400, 453);
            groupBox1.TabIndex = 6;
            groupBox1.TabStop = false;
            groupBox1.Enter += groupBox1_Enter;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Times New Roman", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(82, 384);
            label7.Name = "label7";
            label7.Size = new Size(193, 20);
            label7.TabIndex = 19;
            label7.Text = "Don't have an account?";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(82, 353);
            label1.Name = "label1";
            label1.Size = new Size(61, 20);
            label1.TabIndex = 18;
            label1.Text = "Forgot";
            label1.Click += label1_Click_2;
            // 
            // linkLabel3
            // 
            linkLabel3.AutoSize = true;
            linkLabel3.Location = new Point(270, 382);
            linkLabel3.Name = "linkLabel3";
            linkLabel3.Size = new Size(68, 23);
            linkLabel3.TabIndex = 17;
            linkLabel3.TabStop = true;
            linkLabel3.Text = "Sign up";
            linkLabel3.LinkClicked += linkLabel3_LinkClicked;
            // 
            // linkLabel1
            // 
            linkLabel1.AutoSize = true;
            linkLabel1.Location = new Point(141, 351);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(189, 23);
            linkLabel1.TabIndex = 15;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "Username / Password ?";
            linkLabel1.LinkClicked += linkLabel1_LinkClicked;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Font = new Font("Times New Roman", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            checkBox1.Location = new Point(73, 238);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(129, 21);
            checkBox1.TabIndex = 14;
            checkBox1.Text = "Show password";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(71, 188);
            textBox2.Multiline = true;
            textBox2.Name = "textBox2";
            textBox2.PasswordChar = '*';
            textBox2.Size = new Size(256, 36);
            textBox2.TabIndex = 12;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(71, 98);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(256, 36);
            textBox1.TabIndex = 11;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(152, 146);
            label6.Name = "label6";
            label6.Size = new Size(0, 23);
            label6.TabIndex = 10;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(68, 67);
            label4.Name = "label4";
            label4.Size = new Size(171, 23);
            label4.TabIndex = 9;
            label4.Text = "Username or Email";
            label4.Click += label4_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(70, 155);
            label5.Name = "label5";
            label5.Size = new Size(90, 23);
            label5.TabIndex = 8;
            label5.Text = "Password";
            // 
            // pictureBox3
            // 
            pictureBox3.Location = new Point(32, 146);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(35, 41);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 7;
            pictureBox3.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Location = new Point(30, 59);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(35, 37);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 6;
            pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = Properties.Resources.WhatsApp_Image_2026_05_26_at_9_34_21_AM;
            pictureBox1.ErrorImage = null;
            pictureBox1.Image = Properties.Resources.WhatsApp_Image_2026_05_26_at_9_091;
            pictureBox1.InitialImage = null;
            pictureBox1.Location = new Point(118, 70);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(167, 174);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 7;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click_1;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightBlue;
            ClientSize = new Size(800, 525);
            Controls.Add(pictureBox1);
            Controls.Add(groupBox1);
            Controls.Add(label2);
            ForeColor = Color.Black;
            Name = "LoginForm";
            Text = "IBT-MS Login";
            Load += LoginForm_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label2;
        private Button button1;
        private Label label3;
        private GroupBox groupBox1;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private Label label5;
        private Label label6;
        private Label label4;
        private TextBox textBox2;
        private TextBox textBox1;
        private CheckBox checkBox1;
        private PictureBox pictureBox1;
        private LinkLabel linkLabel1;
        private Label label7;
        private Label label1;
        private LinkLabel linkLabel3;
        private Button btnFaceLogin;
    }
}
