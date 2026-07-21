using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Printing;

namespace CollegeApp
{
    public partial class LecturerForm : Form
    {
        private int selectedLecturerID = 0;

        public LecturerForm()
        {
            InitializeComponent();
        }

        private void LecturerForm_Load(object sender, EventArgs e)
        {
            UIHelper.ApplyModernStyle(this);
            LoadDepartments();
            LoadLecturers();
        }

        private void LoadDepartments()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    SqlDataAdapter da = new SqlDataAdapter("SELECT DepartmentID, DepartmentName FROM Department ORDER BY DepartmentName", con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbDepartment.DataSource = dt;
                    cmbDepartment.DisplayMember = "DepartmentName";
                    cmbDepartment.ValueMember = "DepartmentID";
                    cmbDepartment.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading departments: " + ex.Message, "Error");
            }
        }

        private void LoadLecturers()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    string query = @"SELECT 
                                l.LecturerID, 
                                l.FirstName, 
                                l.LastName, 
                                d.DepartmentName AS [Department],
                                l.DepartmentID
                             FROM Lecturer l 
                             LEFT JOIN Department d ON l.DepartmentID = d.DepartmentID
                             ORDER BY l.FirstName";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvLecturer.DataSource = dt;

                    if (dgvLecturer.Columns["LecturerID"] != null) dgvLecturer.Columns["LecturerID"].HeaderText = "ID";
                    if (dgvLecturer.Columns["FirstName"] != null) dgvLecturer.Columns["FirstName"].HeaderText = "First Name";
                    if (dgvLecturer.Columns["LastName"] != null) dgvLecturer.Columns["LastName"].HeaderText = "Last Name";
                    if (dgvLecturer.Columns["Department"] != null) dgvLecturer.Columns["Department"].HeaderText = "Department";
                    if (dgvLecturer.Columns["DepartmentID"] != null) dgvLecturer.Columns["DepartmentID"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading lecturers: " + ex.Message);
            }
        }

        private void dgvLecturer_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvLecturer.Rows[e.RowIndex];

                selectedLecturerID = Convert.ToInt32(row.Cells["LecturerID"].Value);
                txtFirstName.Text = row.Cells["FirstName"].Value?.ToString() ?? "";
                txtLastName.Text = row.Cells["LastName"].Value?.ToString() ?? "";

                if (row.Cells["DepartmentID"] != null && row.Cells["DepartmentID"].Value != DBNull.Value)
                {
                    cmbDepartment.SelectedValue = row.Cells["DepartmentID"].Value;
                }
                else
                {
                    cmbDepartment.SelectedIndex = -1;
                }
            }
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) || string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Please enter First Name and Last Name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    string query = "INSERT INTO Lecturer (FirstName, LastName, DepartmentID) VALUES (@F, @L, @Dept)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@F", txtFirstName.Text.Trim());
                        cmd.Parameters.AddWithValue("@L", txtLastName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Dept", cmbDepartment.SelectedValue ?? DBNull.Value);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Lecturer added successfully!", "Success");
                LoadLecturers();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding lecturer: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (selectedLecturerID == 0)
            {
                MessageBox.Show("Please select a lecturer first.", "Warning");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    string query = "UPDATE Lecturer SET FirstName=@F, LastName=@L, DepartmentID=@Dept WHERE LecturerID=@ID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@F", txtFirstName.Text.Trim());
                        cmd.Parameters.AddWithValue("@L", txtLastName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Dept", cmbDepartment.SelectedValue ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@ID", selectedLecturerID);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Lecturer updated successfully!", "Success");
                LoadLecturers();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating lecturer: " + ex.Message);
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (selectedLecturerID == 0)
            {
                MessageBox.Show("Please select a lecturer to delete.", "Warning");
                return;
            }

            if (MessageBox.Show("Delete this lecturer?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand("DELETE FROM Lecturer WHERE LecturerID=@ID", con))
                        {
                            cmd.Parameters.AddWithValue("@ID", selectedLecturerID);
                            con.Open();
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Lecturer deleted successfully!", "Success");
                    LoadLecturers();
                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting lecturer: " + ex.Message);
                }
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

            e.Graphics.DrawString("Lecturer List Report", new Font("Segoe UI", 20, FontStyle.Bold), Brushes.DarkBlue, 250, y);
            y += 60;

            e.Graphics.DrawString("ID", new Font("Segoe UI", 10, FontStyle.Bold), Brushes.Black, 50, y);
            e.Graphics.DrawString("First Name", new Font("Segoe UI", 10, FontStyle.Bold), Brushes.Black, 150, y);
            e.Graphics.DrawString("Last Name", new Font("Segoe UI", 10, FontStyle.Bold), Brushes.Black, 300, y);
            e.Graphics.DrawString("Department", new Font("Segoe UI", 10, FontStyle.Bold), Brushes.Black, 500, y);
            e.Graphics.DrawLine(Pens.Black, 50, y + 20, 750, y + 20);
            y += 30;

            foreach (DataGridViewRow row in dgvLecturer.Rows)
            {
                if (row.IsNewRow) continue;

                e.Graphics.DrawString(row.Cells["LecturerID"].Value?.ToString() ?? "", new Font("Segoe UI", 10), Brushes.Black, 50, y);
                e.Graphics.DrawString(row.Cells["FirstName"].Value?.ToString() ?? "", new Font("Segoe UI", 10), Brushes.Black, 150, y);
                e.Graphics.DrawString(row.Cells["LastName"].Value?.ToString() ?? "", new Font("Segoe UI", 10), Brushes.Black, 300, y);
                e.Graphics.DrawString(row.Cells["Department"].Value?.ToString() ?? "", new Font("Segoe UI", 10), Brushes.Black, 500, y);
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
                sfd.FileName = "LecturerList.csv";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (System.IO.StreamWriter sw = new System.IO.StreamWriter(sfd.FileName))
                    {
                        // Headers
                        sw.WriteLine("ID,First Name,Last Name,Department");
                        foreach (DataGridViewRow row in dgvLecturer.Rows)
                        {
                            if (row.IsNewRow) continue;
                            sw.WriteLine($"{row.Cells["LecturerID"].Value},{row.Cells["FirstName"].Value},{row.Cells["LastName"].Value},{row.Cells["Department"].Value}");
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

        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtFirstName.Clear();
            txtLastName.Clear();
            cmbDepartment.SelectedIndex = -1;
            selectedLecturerID = 0;
        }

        private void btnBack_Click(object? sender, EventArgs e)
        {
            this.Close();
        }
    }
}
