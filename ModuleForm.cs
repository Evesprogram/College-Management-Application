using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Printing;

namespace CollegeApp
{
    public partial class ModuleForm : Form
    {
        private int selectedModuleID = 0;

        public ModuleForm()
        {
            InitializeComponent();
        }

        private void ModuleForm_Load(object sender, EventArgs e)
        {
            UIHelper.ApplyModernStyle(this);
            LoadCourses();
            LoadModules();
        }

        private void LoadCourses()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    SqlDataAdapter da = new SqlDataAdapter("SELECT CourseID, CourseName FROM Course ORDER BY CourseName", con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbCourse.DataSource = dt;
                    cmbCourse.DisplayMember = "CourseName";
                    cmbCourse.ValueMember = "CourseID";
                    cmbCourse.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading courses: " + ex.Message, "Database Error");
            }
        }

        private void LoadModules()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    // Using CourseID for proper relations
                    string query = @"
                        SELECT m.ModuleID, m.ModuleName, m.Credits, c.CourseName, m.CourseID
                        FROM Module m
                        LEFT JOIN Course c ON m.CourseID = c.CourseID
                        ORDER BY m.ModuleName";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvModule.DataSource = dt;
                    
                    if (dgvModule.Columns["CourseID"] != null)
                        dgvModule.Columns["CourseID"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                // Fallback for old schema if columns don't exist yet
                try {
                    using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                    {
                        string query = "SELECT * FROM Module";
                        SqlDataAdapter da = new SqlDataAdapter(query, con);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvModule.DataSource = dt;
                    }
                } catch {
                    MessageBox.Show("Error loading modules: " + ex.Message, "Database Error");
                }
            }
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtModuleName.Text))
            {
                MessageBox.Show("Please enter a module name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    string query = @"INSERT INTO Module (ModuleName, Credits, CourseID) 
                                     VALUES (@Name, @Credits, @CourseID)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Name", txtModuleName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Credits", 3); // Default credits
                        cmd.Parameters.AddWithValue("@CourseID", cmbCourse.SelectedValue ?? DBNull.Value);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Module added successfully!", "Success");
                LoadModules();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding module: " + ex.Message, "Error");
            }
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (selectedModuleID == 0)
            {
                MessageBox.Show("Please select a module to update first.", "Warning");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    string query = @"UPDATE Module 
                                     SET ModuleName = @Name, 
                                         CourseID = @CourseID 
                                     WHERE ModuleID = @ID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Name", txtModuleName.Text.Trim());
                        cmd.Parameters.AddWithValue("@CourseID", cmbCourse.SelectedValue ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@ID", selectedModuleID);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Module updated successfully!", "Success");
                LoadModules();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating module: " + ex.Message, "Error");
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (selectedModuleID == 0)
            {
                MessageBox.Show("Please select a module to delete first.", "Warning");
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this module?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand("DELETE FROM Module WHERE ModuleID=@ID", con))
                        {
                            cmd.Parameters.AddWithValue("@ID", selectedModuleID);
                            con.Open();
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Module deleted successfully!", "Success");
                    LoadModules();
                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting module: " + ex.Message, "Error");
                }
            }
        }

        private void dgvModule_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    DataGridViewRow row = dgvModule.Rows[e.RowIndex];
                    selectedModuleID = Convert.ToInt32(row.Cells["ModuleID"].Value);
                    txtModuleName.Text = row.Cells["ModuleName"].Value?.ToString() ?? "";

                    if (row.Cells["CourseID"] != null && row.Cells["CourseID"].Value != DBNull.Value)
                    {
                        cmbCourse.SelectedValue = row.Cells["CourseID"].Value;
                    }
                    else
                    {
                        cmbCourse.SelectedIndex = -1;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error selecting module: " + ex.Message);
                }
            }
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtModuleName.Clear();
            cmbCourse.SelectedIndex = -1;
            selectedModuleID = 0;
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

            e.Graphics.DrawString("Module List Report", new Font("Segoe UI", 20, FontStyle.Bold), Brushes.DarkBlue, 250, y);
            y += 60;

            e.Graphics.DrawString("ID", new Font("Segoe UI", 10, FontStyle.Bold), Brushes.Black, 50, y);
            e.Graphics.DrawString("Module Name", new Font("Segoe UI", 10, FontStyle.Bold), Brushes.Black, 150, y);
            e.Graphics.DrawString("Course", new Font("Segoe UI", 10, FontStyle.Bold), Brushes.Black, 450, y);
            e.Graphics.DrawLine(Pens.Black, 50, y + 20, 750, y + 20);
            y += 30;

            foreach (DataGridViewRow row in dgvModule.Rows)
            {
                if (row.IsNewRow) continue;

                e.Graphics.DrawString(row.Cells["ModuleID"].Value?.ToString() ?? "", new Font("Segoe UI", 10), Brushes.Black, 50, y);
                e.Graphics.DrawString(row.Cells["ModuleName"].Value?.ToString() ?? "", new Font("Segoe UI", 10), Brushes.Black, 150, y);
                e.Graphics.DrawString(row.Cells["CourseName"].Value?.ToString() ?? "", new Font("Segoe UI", 10), Brushes.Black, 450, y);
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
                sfd.FileName = "ModuleList.csv";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (System.IO.StreamWriter sw = new System.IO.StreamWriter(sfd.FileName))
                    {
                        sw.WriteLine("ID,Module Name,Course");
                        foreach (DataGridViewRow row in dgvModule.Rows)
                        {
                            if (row.IsNewRow) continue;
                            sw.WriteLine($"{row.Cells["ModuleID"].Value},{row.Cells["ModuleName"].Value},{row.Cells["CourseName"].Value}");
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
