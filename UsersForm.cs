using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;

namespace CollegeApp
{
    public partial class UsersForm : Form
    {
        private int selectedUserID = 0;

        public UsersForm()
        {
            InitializeComponent();
        }

        private void UsersForm_Load(object sender, EventArgs e)
        {
            UIHelper.ApplyModernStyle(this);
            LoadRoles();
            LoadUsers();
        }

        private void LoadRoles()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    SqlDataAdapter da = new SqlDataAdapter("SELECT RoleID, RoleName FROM Role ORDER BY RoleName", con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbRole.DataSource = dt;
                    cmbRole.DisplayMember = "RoleName";
                    cmbRole.ValueMember = "RoleID";
                    cmbRole.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading roles: " + ex.Message, "Database Error");
            }
        }

        private void LoadUsers()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    string query = @"SELECT u.UserID, u.Username, u.PasswordHash, r.RoleName, u.FullName, u.RoleID
                                     FROM [User] u
                                     LEFT JOIN Role r ON u.RoleID = r.RoleID";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvUsers.DataSource = dt;

                    if (dgvUsers.Columns["PasswordHash"] != null)
                        dgvUsers.Columns["PasswordHash"].Visible = false;
                    if (dgvUsers.Columns["RoleID"] != null)
                        dgvUsers.Columns["RoleID"].Visible = false;

                    lblTotal.Text = $"Total: {dt.Rows.Count}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading users: " + ex.Message, "Database Error");
            }
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text) || cmbRole.SelectedValue == null)
            {
                MessageBox.Show("Please fill all required fields (Username, Password, Role).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    string query = "INSERT INTO [User] (Username, PasswordHash, RoleID, FullName) VALUES (@Username, @PasswordHash, @RoleID, @FullName)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Username", txtUsername.Text.Trim());
                        cmd.Parameters.AddWithValue("@PasswordHash", txtPassword.Text); 
                        cmd.Parameters.AddWithValue("@RoleID", cmbRole.SelectedValue);
                        cmd.Parameters.AddWithValue("@FullName", (txtFirstName.Text.Trim() + " " + txtLastName.Text.Trim()).Trim());

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("User added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUsers();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding user: " + ex.Message, "Error");
            }
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (selectedUserID == 0)
            {
                MessageBox.Show("Please select a user to update first.", "Warning");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text) || cmbRole.SelectedValue == null)
            {
                MessageBox.Show("Please fill all required fields (Username, Password, Role).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    string query = "UPDATE [User] SET Username=@Username, PasswordHash=@PasswordHash, RoleID=@RoleID, FullName=@FullName WHERE UserID=@ID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Username", txtUsername.Text.Trim());
                        cmd.Parameters.AddWithValue("@PasswordHash", txtPassword.Text);
                        cmd.Parameters.AddWithValue("@RoleID", cmbRole.SelectedValue);
                        cmd.Parameters.AddWithValue("@FullName", (txtFirstName.Text.Trim() + " " + txtLastName.Text.Trim()).Trim());
                        cmd.Parameters.AddWithValue("@ID", selectedUserID);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("User updated successfully.", "Success");
                LoadUsers();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating user: " + ex.Message, "Error");
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (selectedUserID == 0)
            {
                MessageBox.Show("Please select a user to delete first.", "Warning");
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this user?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand("DELETE FROM [User] WHERE UserID=@ID", con))
                        {
                            cmd.Parameters.AddWithValue("@ID", selectedUserID);
                            con.Open();
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("User deleted successfully.", "Success");
                    LoadUsers();
                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting user: " + ex.Message, "Error");
                }
            }
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtUsername.Clear();
            txtPassword.Clear();
            cmbRole.SelectedIndex = -1;
            txtFirstName.Clear();
            txtLastName.Clear();
            if (txtEmail != null) txtEmail.Clear();
            if (txtPhone != null) txtPhone.Clear();
            if (txtAddress != null) txtAddress.Clear();
            selectedUserID = 0;
        }

        private void dgvUsers_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    DataGridViewRow row = dgvUsers.Rows[e.RowIndex];
                    selectedUserID = Convert.ToInt32(row.Cells["UserID"].Value);
                    txtUsername.Text = row.Cells["Username"].Value?.ToString() ?? "";
                    txtPassword.Text = row.Cells["PasswordHash"].Value?.ToString() ?? "";
                    if (row.Cells["RoleID"].Value != DBNull.Value)
                    {
                        cmbRole.SelectedValue = row.Cells["RoleID"].Value;
                    }
                    else
                    {
                        cmbRole.SelectedIndex = -1;
                    }
                    
                    string fullName = row.Cells["FullName"].Value?.ToString() ?? "";
                    string[] names = fullName.Split(' ');
                    if (names.Length >= 1) txtFirstName.Text = names[0];
                    if (names.Length >= 2) txtLastName.Text = string.Join(" ", names, 1, names.Length - 1);
                    else txtLastName.Clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error selecting user: " + ex.Message);
                }
            }
        }

        private void btnBack_Click(object? sender, EventArgs e)
        {
            this.Close();
        }

        private void txtSearch_TextChanged(object? sender, EventArgs e)
        {
            SearchUsers();
        }

        private void SearchUsers()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    string searchTerm = "%" + txtSearch.Text.Trim() + "%";
                    string query = @"SELECT u.UserID, u.Username, u.PasswordHash, r.RoleName, u.FullName, u.RoleID
                                     FROM [User] u
                                     LEFT JOIN Role r ON u.RoleID = r.RoleID
                                     WHERE u.Username LIKE @SearchTerm OR r.RoleName LIKE @SearchTerm OR u.FullName LIKE @SearchTerm";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    da.SelectCommand.Parameters.AddWithValue("@SearchTerm", searchTerm);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvUsers.DataSource = dt;
                    lblTotal.Text = $"Total: {dt.Rows.Count}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching users: " + ex.Message, "Database Error");
            }
        }

        private void btnPrint_Click(object? sender, EventArgs e)
        {
            PrintDialog printDialog = new PrintDialog();
            PrintDocument printDoc = new PrintDocument();
            printDoc.PrintPage += PrintDoc_PrintPage;
            printDialog.Document = printDoc;

            if (printDialog.ShowDialog() == DialogResult.OK)
            {
                printDoc.Print();
            }
        }

        private void PrintDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            float y = 50;
            if (e.Graphics == null) return;

            e.Graphics.DrawString("Users List Report", new Font("Segoe UI", 20, FontStyle.Bold), Brushes.DarkBlue, 250, y);
            y += 60;

            e.Graphics.DrawString("ID", new Font("Segoe UI", 10, FontStyle.Bold), Brushes.Black, 50, y);
            e.Graphics.DrawString("Username", new Font("Segoe UI", 10, FontStyle.Bold), Brushes.Black, 100, y);
            e.Graphics.DrawString("Role", new Font("Segoe UI", 10, FontStyle.Bold), Brushes.Black, 250, y);
            e.Graphics.DrawString("Full Name", new Font("Segoe UI", 10, FontStyle.Bold), Brushes.Black, 400, y);
            e.Graphics.DrawLine(Pens.Black, 50, y + 20, 750, y + 20);
            y += 30;

            foreach (DataGridViewRow row in dgvUsers.Rows)
            {
                if (row.IsNewRow) continue;

                e.Graphics.DrawString(row.Cells["UserID"].Value?.ToString() ?? "", new Font("Segoe UI", 10), Brushes.Black, 50, y);
                e.Graphics.DrawString(row.Cells["Username"].Value?.ToString() ?? "", new Font("Segoe UI", 10), Brushes.Black, 100, y);
                e.Graphics.DrawString(row.Cells["RoleName"].Value?.ToString() ?? "", new Font("Segoe UI", 10), Brushes.Black, 250, y);
                e.Graphics.DrawString(row.Cells["FullName"].Value?.ToString() ?? "", new Font("Segoe UI", 10), Brushes.Black, 400, y);
                y += 25;

                if (y > e.MarginBounds.Bottom)
                {
                    e.HasMorePages = true;
                    return;
                }
            }
        }

        private void btnExport_Click(object? sender, EventArgs e)
        {
            try
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "CSV File|*.csv";
                sfd.FileName = "UsersList.csv";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (StreamWriter sw = new StreamWriter(sfd.FileName))
                    {
                        sw.WriteLine("UserID,Username,RoleName,FullName");
                        foreach (DataGridViewRow row in dgvUsers.Rows)
                        {
                            if (row.IsNewRow) continue;
                            sw.WriteLine($"{row.Cells["UserID"].Value},{row.Cells["Username"].Value},{row.Cells["RoleName"].Value},{row.Cells["FullName"].Value}");
                        }
                    }
                    MessageBox.Show("Data exported successfully to CSV!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Export error: " + ex.Message);
            }
        }
    }
}
