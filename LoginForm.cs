using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace CollegeApp
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            StyleLoginForm();
        }

        private void StyleLoginForm()
        {
            this.Text = "College Management System - Login";
            this.Size = new Size(920, 620);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            UIHelper.ApplyModernStyle(this);
            panelLeft.BackColor = UIHelper.PrimaryColor;
            btnLogin.BackColor = UIHelper.PrimaryColor;
            btnExit.BackColor = UIHelper.DangerColor;
        }

        private void btnLogin_Click(object? sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter both Username and Password.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    string query = @"SELECT UserID, FullName, Role 
                                     FROM Users 
                                     WHERE Username = @user 
                                       AND Password = @pass 
                                       AND Role IN ('Admin', 'Lecturer')";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@user", username);
                        cmd.Parameters.AddWithValue("@pass", password);

                        con.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                CurrentUser.UserID = Convert.ToInt32(reader["UserID"]);
                                CurrentUser.Username = username;
                                CurrentUser.FullName = reader["FullName"]?.ToString() ?? "";
                                CurrentUser.Role = reader["Role"]?.ToString() ?? "";

                                MessageBox.Show($"Welcome back, {CurrentUser.FullName}!\n\nYou are now logged in as {CurrentUser.Role}.",
                                    "Login Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                this.Hide();
                                new DashboardForm().Show();
                            }
                            else
                            {
                                MessageBox.Show("Invalid username or password.\n\nOnly Admin and Lecturer accounts are allowed to log in.",
                                    "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database connection error:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExit_Click(object? sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to exit the application?", "Confirm Exit",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void txtPassword_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                btnLogin.PerformClick();
        }

        private void chkShowPassword_CheckedChanged(object? sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }
    }
}
