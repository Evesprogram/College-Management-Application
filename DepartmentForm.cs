using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Printing;

namespace CollegeApp
{
    public partial class DepartmentForm : Form
    {
        private int selectedDepartmentID = 0;

        public DepartmentForm()
        {
            InitializeComponent();
        }

        private void DepartmentForm_Load(object sender, EventArgs e)
        {
            UIHelper.ApplyModernStyle(this);
            LoadDepartments();
        }

        private void LoadDepartments()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    string query = "SELECT DepartmentID, DepartmentName, Building FROM Department ORDER BY DepartmentName";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvDepartment.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading departments: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDepartmentName.Text))
            {
                MessageBox.Show("Please enter a department name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    string query = "INSERT INTO Department (DepartmentName, Building) VALUES (@Name, @Building)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Name", txtDepartmentName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Building", txtBuilding.Text.Trim());

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Department added successfully!", "Success");
                LoadDepartments();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding department: " + ex.Message, "Error");
            }
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (selectedDepartmentID == 0)
            {
                MessageBox.Show("Please select a department to update first.", "Warning");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    string query = @"UPDATE Department 
                                     SET DepartmentName = @Name, Building = @Building 
                                     WHERE DepartmentID = @ID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Name", txtDepartmentName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Building", txtBuilding.Text.Trim());
                        cmd.Parameters.AddWithValue("@ID", selectedDepartmentID);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Department updated successfully!", "Success");
                LoadDepartments();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating department: " + ex.Message, "Error");
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (selectedDepartmentID == 0)
            {
                MessageBox.Show("Please select a department to delete first.", "Warning");
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this department?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand("DELETE FROM Department WHERE DepartmentID=@ID", con))
                        {
                            cmd.Parameters.AddWithValue("@ID", selectedDepartmentID);
                            con.Open();
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Department deleted successfully!", "Success");
                    LoadDepartments();
                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting department: " + ex.Message, "Error");
                }
            }
        }

        private void dgvDepartment_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    DataGridViewRow row = dgvDepartment.Rows[e.RowIndex];
                    if (row.Cells["DepartmentID"].Value != null && row.Cells["DepartmentID"].Value != DBNull.Value)
                    {
                        selectedDepartmentID = Convert.ToInt32(row.Cells["DepartmentID"].Value);
                        txtDepartmentName.Text = row.Cells["DepartmentName"].Value?.ToString() ?? "";
                        txtBuilding.Text = row.Cells["Building"].Value?.ToString() ?? "";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error reading row: " + ex.Message);
                }
            }
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtDepartmentName.Clear();
            txtBuilding.Clear();
            selectedDepartmentID = 0;
        }

        private void btnBack_Click(object? sender, EventArgs e)
        {
            this.Close();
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

            e.Graphics.DrawString("Department List Report", new Font("Segoe UI", 20, FontStyle.Bold), Brushes.DarkBlue, 250, y);
            y += 60;

            e.Graphics.DrawString("ID", new Font("Segoe UI", 10, FontStyle.Bold), Brushes.Black, 50, y);
            e.Graphics.DrawString("Department Name", new Font("Segoe UI", 10, FontStyle.Bold), Brushes.Black, 150, y);
            e.Graphics.DrawString("Building", new Font("Segoe UI", 10, FontStyle.Bold), Brushes.Black, 450, y);
            e.Graphics.DrawLine(Pens.Black, 50, y + 20, 750, y + 20);
            y += 30;

            foreach (DataGridViewRow row in dgvDepartment.Rows)
            {
                if (row.IsNewRow) continue;

                e.Graphics.DrawString(row.Cells["DepartmentID"].Value?.ToString() ?? "", new Font("Segoe UI", 10), Brushes.Black, 50, y);
                e.Graphics.DrawString(row.Cells["DepartmentName"].Value?.ToString() ?? "", new Font("Segoe UI", 10), Brushes.Black, 150, y);
                e.Graphics.DrawString(row.Cells["Building"].Value?.ToString() ?? "", new Font("Segoe UI", 10), Brushes.Black, 450, y);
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
                sfd.FileName = "DepartmentList.csv";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (System.IO.StreamWriter sw = new System.IO.StreamWriter(sfd.FileName))
                    {
                        sw.WriteLine("ID,Department Name,Building");
                        foreach (DataGridViewRow row in dgvDepartment.Rows)
                        {
                            if (row.IsNewRow) continue;
                            sw.WriteLine($"{row.Cells["DepartmentID"].Value},{row.Cells["DepartmentName"].Value},{row.Cells["Building"].Value}");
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
