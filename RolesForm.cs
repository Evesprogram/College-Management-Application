using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;

namespace CollegeApp
{
    public partial class RolesForm : Form
    {
        private int selectedRoleID = 0;

        public RolesForm()
        {
            InitializeComponent();
        }

        private void RolesForm_Load(object sender, EventArgs e)
        {
            UIHelper.ApplyModernStyle(this);
            LoadRoles();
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

                    dgvRoles.DataSource = dt;
                    lblTotal.Text = $"Total: {dt.Rows.Count}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading roles: " + ex.Message, "Database Error");
            }
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRoleName.Text))
            {
                MessageBox.Show("Please enter a role name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    string query = "INSERT INTO Role (RoleName) VALUES (@RoleName)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@RoleName", txtRoleName.Text.Trim());

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Role added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadRoles();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding role: " + ex.Message, "Error");
            }
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (selectedRoleID == 0)
            {
                MessageBox.Show("Please select a role to update first.", "Warning");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtRoleName.Text))
            {
                MessageBox.Show("Please enter a role name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    string query = "UPDATE Role SET RoleName=@RoleName WHERE RoleID=@ID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@RoleName", txtRoleName.Text.Trim());
                        cmd.Parameters.AddWithValue("@ID", selectedRoleID);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Role updated successfully.", "Success");
                LoadRoles();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating role: " + ex.Message, "Error");
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (selectedRoleID == 0)
            {
                MessageBox.Show("Please select a role to delete first.", "Warning");
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this role?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand("DELETE FROM Role WHERE RoleID=@ID", con))
                        {
                            cmd.Parameters.AddWithValue("@ID", selectedRoleID);
                            con.Open();
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Role deleted successfully.", "Success");
                    LoadRoles();
                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting role: " + ex.Message, "Error");
                }
            }
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtRoleName.Clear();
            selectedRoleID = 0;
        }

        private void dgvRoles_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    DataGridViewRow row = dgvRoles.Rows[e.RowIndex];
                    selectedRoleID = Convert.ToInt32(row.Cells["RoleID"].Value);
                    txtRoleName.Text = row.Cells["RoleName"].Value?.ToString() ?? "";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error selecting role: " + ex.Message);
                }
            }
        }

        private void btnBack_Click(object? sender, EventArgs e)
        {
            this.Close();
        }

        private void txtSearch_TextChanged(object? sender, EventArgs e)
        {
            SearchRoles();
        }

        private void SearchRoles()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    string searchTerm = "%" + txtSearch.Text.Trim() + "%";
                    string query = "SELECT RoleID, RoleName FROM Role WHERE RoleName LIKE @SearchTerm";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    da.SelectCommand.Parameters.AddWithValue("@SearchTerm", searchTerm);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvRoles.DataSource = dt;
                    lblTotal.Text = $"Total: {dt.Rows.Count}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching roles: " + ex.Message, "Database Error");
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

            e.Graphics.DrawString("Roles List Report", new Font("Segoe UI", 20, FontStyle.Bold), Brushes.DarkBlue, 250, y);
            y += 60;

            e.Graphics.DrawString("ID", new Font("Segoe UI", 10, FontStyle.Bold), Brushes.Black, 50, y);
            e.Graphics.DrawString("Role Name", new Font("Segoe UI", 10, FontStyle.Bold), Brushes.Black, 150, y);
            e.Graphics.DrawLine(Pens.Black, 50, y + 20, 750, y + 20);
            y += 30;

            foreach (DataGridViewRow row in dgvRoles.Rows)
            {
                if (row.IsNewRow) continue;

                e.Graphics.DrawString(row.Cells["RoleID"].Value?.ToString() ?? "", new Font("Segoe UI", 10), Brushes.Black, 50, y);
                e.Graphics.DrawString(row.Cells["RoleName"].Value?.ToString() ?? "", new Font("Segoe UI", 10), Brushes.Black, 150, y);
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
                sfd.FileName = "RolesList.csv";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (StreamWriter sw = new StreamWriter(sfd.FileName))
                    {
                        sw.WriteLine("RoleID,RoleName");
                        foreach (DataGridViewRow row in dgvRoles.Rows)
                        {
                            if (row.IsNewRow) continue;
                            sw.WriteLine($"{row.Cells["RoleID"].Value},{row.Cells["RoleName"].Value}");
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
