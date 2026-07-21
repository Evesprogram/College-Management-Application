using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Printing;

namespace CollegeApp
{
    public partial class CourseForm : Form
    {
        private int selectedCourseID = 0;

        public CourseForm()
        {
            InitializeComponent();
        }

        private void CourseForm_Load(object sender, EventArgs e)
        {
            UIHelper.ApplyModernStyle(this);
            LoadDepartments();
            LoadCourses();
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
                MessageBox.Show("Error loading departments: " + ex.Message, "Database Error");
            }
        }

        private void LoadCourses()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    string query = @"SELECT c.CourseID, c.CourseName, d.DepartmentName, c.DepartmentID 
                                     FROM Course c 
                                     LEFT JOIN Department d ON c.DepartmentID = d.DepartmentID";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvCourse.DataSource = dt;
                    
                    if (dgvCourse.Columns["DepartmentID"] != null)
                        dgvCourse.Columns["DepartmentID"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading courses: " + ex.Message, "Database Error");
            }
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCourseName.Text))
            {
                MessageBox.Show("Please enter a course name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    string query = "INSERT INTO Course (CourseName, DepartmentID) VALUES (@Name, @Dept)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Name", txtCourseName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Dept", cmbDepartment.SelectedValue ?? DBNull.Value);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Course added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadCourses();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding course: " + ex.Message, "Error");
            }
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (selectedCourseID == 0)
            {
                MessageBox.Show("Please select a course to update first.", "Warning");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    string query = "UPDATE Course SET CourseName=@Name, DepartmentID=@Dept WHERE CourseID=@ID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Name", txtCourseName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Dept", cmbDepartment.SelectedValue ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@ID", selectedCourseID);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Course updated successfully.", "Success");
                LoadCourses();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating course: " + ex.Message, "Error");
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (selectedCourseID == 0)
            {
                MessageBox.Show("Please select a course to delete first.", "Warning");
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this course?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand("DELETE FROM Course WHERE CourseID=@ID", con))
                        {
                            cmd.Parameters.AddWithValue("@ID", selectedCourseID);
                            con.Open();
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Course deleted successfully.", "Success");
                    LoadCourses();
                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting course: " + ex.Message, "Error");
                }
            }
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtCourseName.Clear();
            cmbDepartment.SelectedIndex = -1;
            selectedCourseID = 0;
        }

        private void dgvCourse_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    DataGridViewRow row = dgvCourse.Rows[e.RowIndex];
                    selectedCourseID = Convert.ToInt32(row.Cells["CourseID"].Value);
                    txtCourseName.Text = row.Cells["CourseName"].Value?.ToString() ?? "";

                    if (row.Cells["DepartmentID"] != null && row.Cells["DepartmentID"].Value != DBNull.Value)
                    {
                        cmbDepartment.SelectedValue = row.Cells["DepartmentID"].Value;
                    }
                    else
                    {
                        cmbDepartment.SelectedIndex = -1;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error selecting course: " + ex.Message);
                }
            }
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

            e.Graphics.DrawString("Course List Report", new Font("Segoe UI", 20, FontStyle.Bold), Brushes.DarkBlue, 250, y);
            y += 60;

            e.Graphics.DrawString("ID", new Font("Segoe UI", 10, FontStyle.Bold), Brushes.Black, 50, y);
            e.Graphics.DrawString("Course Name", new Font("Segoe UI", 10, FontStyle.Bold), Brushes.Black, 150, y);
            e.Graphics.DrawString("Department", new Font("Segoe UI", 10, FontStyle.Bold), Brushes.Black, 450, y);
            e.Graphics.DrawLine(Pens.Black, 50, y + 20, 750, y + 20);
            y += 30;

            foreach (DataGridViewRow row in dgvCourse.Rows)
            {
                if (row.IsNewRow) continue;

                e.Graphics.DrawString(row.Cells["CourseID"].Value?.ToString() ?? "", new Font("Segoe UI", 10), Brushes.Black, 50, y);
                e.Graphics.DrawString(row.Cells["CourseName"].Value?.ToString() ?? "", new Font("Segoe UI", 10), Brushes.Black, 150, y);
                e.Graphics.DrawString(row.Cells["DepartmentName"].Value?.ToString() ?? "", new Font("Segoe UI", 10), Brushes.Black, 450, y);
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
                sfd.FileName = "CourseList.csv";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (System.IO.StreamWriter sw = new System.IO.StreamWriter(sfd.FileName))
                    {
                        sw.WriteLine("ID,Course Name,Department");
                        foreach (DataGridViewRow row in dgvCourse.Rows)
                        {
                            if (row.IsNewRow) continue;
                            sw.WriteLine($"{row.Cells["CourseID"].Value},{row.Cells["CourseName"].Value},{row.Cells["DepartmentName"].Value}");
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
