using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;

namespace CollegeApp
{
    public partial class EnrollmentForm : Form
    {
        private int selectedEnrollmentID = 0;

        public EnrollmentForm()
        {
            InitializeComponent();
        }

        private void EnrollmentForm_Load(object sender, EventArgs e)
        {
            UIHelper.ApplyModernStyle(this);
            LoadStudents();
            LoadCourses();
            LoadEnrollmentData();
            cmbStatus.Items.Clear();
            cmbStatus.Items.AddRange(new object[] { "Enrolled", "Pending", "Completed", "Withdrawn" });
            cmbStatus.SelectedIndex = -1;
        }

        private void LoadStudents()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    SqlDataAdapter da = new SqlDataAdapter("SELECT StudentID, FirstName + ' ' + LastName AS FullName FROM Student ORDER BY FullName", con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbStudent.DataSource = dt;
                    cmbStudent.DisplayMember = "FullName";
                    cmbStudent.ValueMember = "StudentID";
                    cmbStudent.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading students: " + ex.Message, "Database Error");
            }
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

        private void LoadEnrollmentData()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    string query = @"SELECT e.EnrollmentID, s.FirstName + ' ' + s.LastName AS StudentName, c.CourseName, 
                                     e.EnrollmentDate, e.Status, e.Semester, e.StudentID, e.CourseID
                                     FROM Enrollment e
                                     LEFT JOIN Student s ON e.StudentID = s.StudentID
                                     LEFT JOIN Course c ON e.CourseID = c.CourseID";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvEnrollment.DataSource = dt;

                    if (dgvEnrollment.Columns["StudentID"] != null)
                        dgvEnrollment.Columns["StudentID"].Visible = false;
                    if (dgvEnrollment.Columns["CourseID"] != null)
                        dgvEnrollment.Columns["CourseID"].Visible = false;

                    lblTotal.Text = $"Total: {dt.Rows.Count}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading enrollment data: " + ex.Message, "Database Error");
            }
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (cmbStudent.SelectedValue == null || cmbCourse.SelectedValue == null || string.IsNullOrWhiteSpace(txtSemester.Text) || cmbStatus.SelectedItem == null)
            {
                MessageBox.Show("Please fill all required fields (Student, Course, Semester, Status).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    string query = "INSERT INTO Enrollment (StudentID, CourseID, EnrollmentDate, Status, Semester) VALUES (@StudentID, @CourseID, @EnrollmentDate, @Status, @Semester)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@StudentID", cmbStudent.SelectedValue);
                        cmd.Parameters.AddWithValue("@CourseID", cmbCourse.SelectedValue);
                        cmd.Parameters.AddWithValue("@EnrollmentDate", dtpEnrollmentDate.Value);
                        cmd.Parameters.AddWithValue("@Status", cmbStatus.SelectedItem?.ToString() ?? "Enrolled");
                        cmd.Parameters.AddWithValue("@Semester", txtSemester.Text.Trim());

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Enrollment added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadEnrollmentData();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding enrollment: " + ex.Message, "Error");
            }
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (selectedEnrollmentID == 0)
            {
                MessageBox.Show("Please select an enrollment to update first.", "Warning");
                return;
            }

            if (cmbStudent.SelectedValue == null || cmbCourse.SelectedValue == null || string.IsNullOrWhiteSpace(txtSemester.Text) || cmbStatus.SelectedItem == null)
            {
                MessageBox.Show("Please fill all required fields (Student, Course, Semester, Status).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    string query = "UPDATE Enrollment SET StudentID=@StudentID, CourseID=@CourseID, EnrollmentDate=@EnrollmentDate, Status=@Status, Semester=@Semester WHERE EnrollmentID=@ID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@StudentID", cmbStudent.SelectedValue);
                        cmd.Parameters.AddWithValue("@CourseID", cmbCourse.SelectedValue);
                        cmd.Parameters.AddWithValue("@EnrollmentDate", dtpEnrollmentDate.Value);
                        cmd.Parameters.AddWithValue("@Status", cmbStatus.SelectedItem?.ToString() ?? "Enrolled");
                        cmd.Parameters.AddWithValue("@Semester", txtSemester.Text.Trim());
                        cmd.Parameters.AddWithValue("@ID", selectedEnrollmentID);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Enrollment updated successfully.", "Success");
                LoadEnrollmentData();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating enrollment: " + ex.Message, "Error");
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (selectedEnrollmentID == 0)
            {
                MessageBox.Show("Please select an enrollment to delete first.", "Warning");
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this enrollment?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand("DELETE FROM Enrollment WHERE EnrollmentID=@ID", con))
                        {
                            cmd.Parameters.AddWithValue("@ID", selectedEnrollmentID);
                            con.Open();
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Enrollment deleted successfully.", "Success");
                    LoadEnrollmentData();
                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting enrollment: " + ex.Message, "Error");
                }
            }
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            cmbStudent.SelectedIndex = -1;
            cmbCourse.SelectedIndex = -1;
            dtpEnrollmentDate.Value = DateTime.Now;
            cmbStatus.SelectedIndex = -1;
            txtSemester.Clear();
            selectedEnrollmentID = 0;
        }

        private void dgvEnrollment_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    DataGridViewRow row = dgvEnrollment.Rows[e.RowIndex];
                    selectedEnrollmentID = Convert.ToInt32(row.Cells["EnrollmentID"].Value);
                    
                    if (row.Cells["StudentID"].Value != DBNull.Value)
                    {
                        cmbStudent.SelectedValue = row.Cells["StudentID"].Value;
                    }
                    else
                    {
                        cmbStudent.SelectedIndex = -1;
                    }

                    if (row.Cells["CourseID"].Value != DBNull.Value)
                    {
                        cmbCourse.SelectedValue = row.Cells["CourseID"].Value;
                    }
                    else
                    {
                        cmbCourse.SelectedIndex = -1;
                    }

                    dtpEnrollmentDate.Value = Convert.ToDateTime(row.Cells["EnrollmentDate"].Value);
                    cmbStatus.SelectedItem = row.Cells["Status"].Value?.ToString() ?? "";
                    txtSemester.Text = row.Cells["Semester"].Value?.ToString() ?? "";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error selecting enrollment: " + ex.Message);
                }
            }
        }

        private void btnBack_Click(object? sender, EventArgs e)
        {
            this.Close();
        }

        private void txtSearch_TextChanged(object? sender, EventArgs e)
        {
            SearchEnrollment();
        }

        private void SearchEnrollment()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    string searchTerm = "%" + txtSearch.Text.Trim() + "%";
                    string query = @"SELECT e.EnrollmentID, s.FirstName + ' ' + s.LastName AS StudentName, c.CourseName, 
                                     e.EnrollmentDate, e.Status, e.Semester, e.StudentID, e.CourseID
                                     FROM Enrollment e
                                     LEFT JOIN Student s ON e.StudentID = s.StudentID
                                     LEFT JOIN Course c ON e.CourseID = c.CourseID
                                     WHERE s.FirstName LIKE @SearchTerm OR s.LastName LIKE @SearchTerm OR c.CourseName LIKE @SearchTerm OR e.Status LIKE @SearchTerm OR e.Semester LIKE @SearchTerm";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    da.SelectCommand.Parameters.AddWithValue("@SearchTerm", searchTerm);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvEnrollment.DataSource = dt;
                    lblTotal.Text = $"Total: {dt.Rows.Count}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching enrollment data: " + ex.Message, "Database Error");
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

            e.Graphics.DrawString("Enrollment List Report", new Font("Segoe UI", 20, FontStyle.Bold), Brushes.DarkBlue, 250, y);
            y += 60;

            e.Graphics.DrawString("ID", new Font("Segoe UI", 10, FontStyle.Bold), Brushes.Black, 50, y);
            e.Graphics.DrawString("Student Name", new Font("Segoe UI", 10, FontStyle.Bold), Brushes.Black, 100, y);
            e.Graphics.DrawString("Course Name", new Font("Segoe UI", 10, FontStyle.Bold), Brushes.Black, 250, y);
            e.Graphics.DrawString("Enroll Date", new Font("Segoe UI", 10, FontStyle.Bold), Brushes.Black, 400, y);
            e.Graphics.DrawString("Status", new Font("Segoe UI", 10, FontStyle.Bold), Brushes.Black, 550, y);
            e.Graphics.DrawString("Semester", new Font("Segoe UI", 10, FontStyle.Bold), Brushes.Black, 650, y);
            e.Graphics.DrawLine(Pens.Black, 50, y + 20, 750, y + 20);
            y += 30;

            foreach (DataGridViewRow row in dgvEnrollment.Rows)
            {
                if (row.IsNewRow) continue;

                e.Graphics.DrawString(row.Cells["EnrollmentID"].Value?.ToString() ?? "", new Font("Segoe UI", 10), Brushes.Black, 50, y);
                e.Graphics.DrawString(row.Cells["StudentName"].Value?.ToString() ?? "", new Font("Segoe UI", 10), Brushes.Black, 100, y);
                e.Graphics.DrawString(row.Cells["CourseName"].Value?.ToString() ?? "", new Font("Segoe UI", 10), Brushes.Black, 250, y);
                e.Graphics.DrawString(Convert.ToDateTime(row.Cells["EnrollmentDate"].Value).ToShortDateString(), new Font("Segoe UI", 10), Brushes.Black, 400, y);
                e.Graphics.DrawString(row.Cells["Status"].Value?.ToString() ?? "", new Font("Segoe UI", 10), Brushes.Black, 550, y);
                e.Graphics.DrawString(row.Cells["Semester"].Value?.ToString() ?? "", new Font("Segoe UI", 10), Brushes.Black, 650, y);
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
                sfd.FileName = "EnrollmentList.csv";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (StreamWriter sw = new StreamWriter(sfd.FileName))
                    {
                        sw.WriteLine("EnrollmentID,StudentName,CourseName,EnrollmentDate,Status,Semester");
                        foreach (DataGridViewRow row in dgvEnrollment.Rows)
                        {
                            if (row.IsNewRow) continue;
                            sw.WriteLine($"{row.Cells["EnrollmentID"].Value},{row.Cells["StudentName"].Value},{row.Cells["CourseName"].Value},{Convert.ToDateTime(row.Cells["EnrollmentDate"].Value).ToShortDateString()},{row.Cells["Status"].Value},{row.Cells["Semester"].Value}");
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
