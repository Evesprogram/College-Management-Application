using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using System.Drawing.Printing;
using System.IO;

namespace CollegeApp
{
    public partial class StudentForm : Form
    {
        public StudentForm()
        {
            InitializeComponent();
        }

        private void Student_Load(object sender, EventArgs e)
        {
            UIHelper.ApplyModernStyle(this);
            LoadCourses();
            LoadStudents();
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
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error loading courses: " + ex.Message);
            }
        }

        private void LoadStudents()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    string query = @"SELECT 
                                        s.StudentID, 
                                        s.FirstName, 
                                        s.LastName, 
                                        s.Age, 
                                        c.CourseName,
                                        s.CourseID
                                     FROM Student s
                                     LEFT JOIN Course c ON s.CourseID = c.CourseID";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    dgvStudents.DataSource = table;
                    
                    if (dgvStudents.Columns["CourseID"] != null)
                        dgvStudents.Columns["CourseID"].Visible = false;

                    UpdateTotalStudents();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading students: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("First Name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    string query = @"INSERT INTO Student (FirstName, LastName, Age) 
                                     VALUES (@first, @last, @age)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@first", txtFirstName.Text.Trim());
                        cmd.Parameters.AddWithValue("@last", txtLastName.Text.Trim());
                        
                        if (int.TryParse(txtAge.Text, out int age))
                            cmd.Parameters.AddWithValue("@age", age);
                        else
                            cmd.Parameters.AddWithValue("@age", DBNull.Value);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Student added successfully!", "Success");
                LoadStudents();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding student: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtStudentID.Text))
            {
                MessageBox.Show("Please select a student to update first.", "Warning");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    string query = @"UPDATE Student 
                                     SET FirstName=@first, LastName=@last, Age=@age 
                                     WHERE StudentID=@id";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", txtStudentID.Text);
                        cmd.Parameters.AddWithValue("@first", txtFirstName.Text.Trim());
                        cmd.Parameters.AddWithValue("@last", txtLastName.Text.Trim());
                        
                        if (int.TryParse(txtAge.Text, out int age))
                            cmd.Parameters.AddWithValue("@age", age);
                        else
                            cmd.Parameters.AddWithValue("@age", DBNull.Value);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Student updated successfully!", "Success");
                LoadStudents();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating student: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtStudentID.Text))
            {
                MessageBox.Show("Please select a student to delete first.", "Warning");
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this student?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand("DELETE FROM Student WHERE StudentID=@id", conn))
                        {
                            cmd.Parameters.AddWithValue("@id", txtStudentID.Text);
                            conn.Open();
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Student deleted successfully!", "Success");
                    LoadStudents();
                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting student: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dataGridView1_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    DataGridViewRow row = dgvStudents.Rows[e.RowIndex];

                    txtStudentID.Text = row.Cells["StudentID"].Value?.ToString() ?? "";
                    txtFirstName.Text = row.Cells["FirstName"].Value?.ToString() ?? "";
                    txtLastName.Text = row.Cells["LastName"].Value?.ToString() ?? "";
                    txtAge.Text = row.Cells["Age"].Value?.ToString() ?? "";
                    txtCourseName.Text = row.Cells["CourseName"].Value?.ToString() ?? "";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error selecting student: " + ex.Message);
                }
            }
        }

        private void txtSearch_TextChanged(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                LoadStudents();
            }
            else
            {
                SearchStudent();
            }
        }

        private void SearchStudent()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    string query = @"SELECT s.StudentID, s.FirstName, s.LastName, s.Age, c.CourseName 
                                     FROM Student s
                                     LEFT JOIN Course c ON s.CourseID = c.CourseID
                                     WHERE s.FirstName LIKE @search 
                                        OR s.LastName LIKE @search 
                                        OR c.CourseName LIKE @search";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@search", "%" + txtSearch.Text.Trim() + "%");

                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        dgvStudents.DataSource = table;
                    }
                }

                UpdateTotalStudents();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching students: " + ex.Message, "Error");
            }
        }

        private void UpdateTotalStudents()
        {
            int total = dgvStudents.Rows.Count;
            lblTotal.Text = $"Total Students: {total}";
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtStudentID.Clear();
            txtFirstName.Clear();
            txtLastName.Clear();
            txtAge.Clear();
            txtCourseName.Clear();
            txtSearch.Clear();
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

            e.Graphics.DrawString("Student List Report", new Font("Segoe UI", 20, FontStyle.Bold), Brushes.DarkBlue, 250, y);
            y += 60;

            e.Graphics.DrawString("ID", new Font("Segoe UI", 10, FontStyle.Bold), Brushes.Black, 50, y);
            e.Graphics.DrawString("First Name", new Font("Segoe UI", 10, FontStyle.Bold), Brushes.Black, 150, y);
            e.Graphics.DrawString("Last Name", new Font("Segoe UI", 10, FontStyle.Bold), Brushes.Black, 300, y);
            e.Graphics.DrawString("Course", new Font("Segoe UI", 10, FontStyle.Bold), Brushes.Black, 500, y);
            e.Graphics.DrawLine(Pens.Black, 50, y + 20, 750, y + 20);
            y += 30;

            foreach (DataGridViewRow row in dgvStudents.Rows)
            {
                if (row.IsNewRow) continue;

                e.Graphics.DrawString(row.Cells["StudentID"].Value?.ToString() ?? "", new Font("Segoe UI", 10), Brushes.Black, 50, y);
                e.Graphics.DrawString(row.Cells["FirstName"].Value?.ToString() ?? "", new Font("Segoe UI", 10), Brushes.Black, 150, y);
                e.Graphics.DrawString(row.Cells["LastName"].Value?.ToString() ?? "", new Font("Segoe UI", 10), Brushes.Black, 300, y);
                e.Graphics.DrawString(row.Cells["CourseName"].Value?.ToString() ?? "", new Font("Segoe UI", 10), Brushes.Black, 500, y);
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
                sfd.FileName = "StudentList.csv";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (StreamWriter sw = new StreamWriter(sfd.FileName))
                    {
                        sw.WriteLine("ID,First Name,Last Name,Age,Course");
                        foreach (DataGridViewRow row in dgvStudents.Rows)
                        {
                            if (row.IsNewRow) continue;
                            sw.WriteLine($"{row.Cells["StudentID"].Value},{row.Cells["FirstName"].Value},{row.Cells["LastName"].Value},{row.Cells["Age"].Value},{row.Cells["CourseName"].Value}");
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
