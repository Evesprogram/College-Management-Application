namespace CollegeApp
{
    partial class LoginForm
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            labelTitle = new Label();
            labelWelcomeBlue = new Label();
            lblRoleInfo = new Label();
            pictureBoxIcon = new PictureBox();
            panelLeft = new Panel();

            labelWelcomeRight = new Label();
            labelUsername = new Label();
            labelPassword = new Label();
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            chkShowPassword = new CheckBox();
            btnLogin = new Button();
            btnExit = new Button();

            SuspendLayout();
            panelLeft.SuspendLayout();

            // ==================== LEFT BLUE PANEL ====================
            panelLeft.BackColor = Color.FromArgb(0, 122, 204);
            panelLeft.Dock = DockStyle.Left;
            panelLeft.Location = new Point(0, 0);
            panelLeft.Size = new Size(380, 620);
            panelLeft.TabIndex = 0;

            // College Title
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            labelTitle.ForeColor = Color.White;
            labelTitle.Location = new Point(45, 65);
            labelTitle.Text = "🏫 College";

            // Full Management System - More reliable settings
            labelWelcomeBlue.AutoSize = false;
            labelWelcomeBlue.Font = new Font("Segoe UI", 20F, FontStyle.Bold);   // Smaller but still bold
            labelWelcomeBlue.ForeColor = Color.White;
            labelWelcomeBlue.Location = new Point(45, 120);
            labelWelcomeBlue.Size = new Size(340, 80);          // Extra width and height
            labelWelcomeBlue.TextAlign = ContentAlignment.MiddleCenter;
            labelWelcomeBlue.Text = "Management System";

            // Role info
            lblRoleInfo.AutoSize = true;
            lblRoleInfo.Font = new Font("Segoe UI", 10F, FontStyle.Italic);
            lblRoleInfo.ForeColor = Color.White;
            lblRoleInfo.Location = new Point(45, 225);
            lblRoleInfo.Text = "Only Admin and Lecturer can log in";

            // Picture
            pictureBoxIcon.Location = new Point(80, 310);
            pictureBoxIcon.Size = new Size(220, 200);
            pictureBoxIcon.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxIcon.Image = Properties.Resources.DashboardBg;
            // ==================== RIGHT SIDE ====================
            labelWelcomeRight.AutoSize = true;
            labelWelcomeRight.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            labelWelcomeRight.ForeColor = Color.FromArgb(30, 30, 30);
            labelWelcomeRight.Location = new Point(430, 80);
            labelWelcomeRight.MaximumSize = new Size(430, 0);   // <-- This prevents cutting
            labelWelcomeRight.Text = "Welcome back!";
            labelUsername.AutoSize = true;
            labelUsername.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            labelUsername.Location = new Point(430, 160);
            labelUsername.Text = "Username";

            txtUsername.Font = new Font("Segoe UI", 11F);
            txtUsername.Location = new Point(430, 190);
            txtUsername.Size = new Size(420, 32);

            labelPassword.AutoSize = true;
            labelPassword.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            labelPassword.Location = new Point(430, 240);
            labelPassword.Text = "Password";

            txtPassword.Font = new Font("Segoe UI", 11F);
            txtPassword.Location = new Point(430, 270);
            txtPassword.Size = new Size(420, 32);
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.KeyDown += txtPassword_KeyDown;

            chkShowPassword.AutoSize = true;
            chkShowPassword.Font = new Font("Segoe UI", 10F);
            chkShowPassword.Location = new Point(430, 310);
            chkShowPassword.Text = "Show Password";
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;

            btnLogin.BackColor = Color.FromArgb(0, 122, 204);
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(430, 370);
            btnLogin.Size = new Size(200, 48);
            btnLogin.Text = "🔑 Login";
            btnLogin.Click += btnLogin_Click;

            btnExit.BackColor = Color.FromArgb(220, 53, 69);
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Segoe UI", 12F);
            btnExit.ForeColor = Color.White;
            btnExit.Location = new Point(650, 370);
            btnExit.Size = new Size(200, 48);
            btnExit.Text = "✕ Exit";
            btnExit.Click += btnExit_Click;

            // Form Settings
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(920, 620);
            BackColor = Color.FromArgb(245, 248, 252);

            Controls.Add(panelLeft);
            panelLeft.Controls.Add(labelTitle);
            panelLeft.Controls.Add(labelWelcomeBlue);
            panelLeft.Controls.Add(lblRoleInfo);
            panelLeft.Controls.Add(pictureBoxIcon);

            Controls.Add(labelWelcomeRight);
            Controls.Add(labelUsername);
            Controls.Add(txtUsername);
            Controls.Add(labelPassword);
            Controls.Add(txtPassword);
            Controls.Add(chkShowPassword);
            Controls.Add(btnLogin);
            Controls.Add(btnExit);

            Name = "LoginForm";
            Text = "College Management System - Login";

            ResumeLayout(false);
            PerformLayout();
            panelLeft.ResumeLayout(false);
            panelLeft.PerformLayout();
        }

        #endregion

        private Label labelTitle;
        private Label labelWelcomeBlue;
        private Label lblRoleInfo;
        private PictureBox pictureBoxIcon;
        private Panel panelLeft;

        private Label labelWelcomeRight;
        private Label labelUsername;
        private Label labelPassword;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private CheckBox chkShowPassword;
        private Button btnLogin;
        private Button btnExit;
    }
}