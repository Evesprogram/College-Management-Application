using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;

namespace CollegeApp
{
    public partial class GradesForm : Form
    {
        private int selectedGradeID = 0;

        public GradesForm()
        {
            InitializeComponent();
        }

        private void GradesForm_Load(object sender, EventArgs e)
        {
            UIHelper.ApplyModernStyle(this);
            LoadStudents();
            LoadModules();
            LoadLecturers();
            LoadGradesData();
            
            // Adjust labels for Assessment table structure
            // Using the actual label names from designer
            label5.Text = "Assessment Type:";
            label6.Text = "Marks Obtained:";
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

        private void LoadModules()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    SqlDataAdapter da = new SqlDataAdapter("SELECT ModuleID, ModuleName FROM Module ORDER BY ModuleName", con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbModule.DataSource = dt;
                    cmbModule.DisplayMember = "ModuleName";
                    cmbModule.ValueMember = "ModuleID";
                    cmbModule.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading modules: " + ex.Message, "Database Error");
            }
        }

        private void LoadLecturers()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    SqlDataAdapter da = new SqlDataAdapter("SELECT LecturerID, FirstName + ' ' + LastName AS FullName FROM Lecturer ORDER BY FullName", con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbLecturer.DataSource = dt;
                    cmbLecturer.DisplayMember = "FullName";
                    cmbLecturer.ValueMember = "LecturerID";
                    cmbLecturer.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading lecturers: " + ex.Message, "Database Error");
            }
        }

        private void LoadGradesData()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    string query = @"SELECT a.AssessmentID AS GradeID, s.FirstName + ' ' + s.LastName AS StudentName, m.ModuleName, 
                                     l.FirstName + ' ' + l.LastName AS LecturerName, a.AssessmentType AS GradeValue, a.MarksObtained AS NumericMark, 
                                     a.AssessmentDate AS DateAwarded, a.Remarks AS Comments, a.StudentID, a.ModuleID, a.LecturerID, a.TotalMarks
                                     FROM Assessment a
                                     LEFT JOIN Student s ON a.StudentID = s.StudentID
                                     LEFT JOIN Module m ON a.ModuleID = m.ModuleID
                                     LEFT JOIN Lecturer l ON a.LecturerID = l.LecturerID";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvGrades.DataSource = dt;

                    if (dgvGrades.Columns["StudentID"] != null) dgvGrades.Columns["StudentID"].Visible = false;
                    if (dgvGrades.Columns["ModuleID"] != null) dgvGrades.Columns["ModuleID"].Visible = false;
                    if (dgvGrades.Columns["LecturerID"] != null) dgvGrades.Columns["LecturerID"].Visible = false;

                    lblTotal.Text = $"Total: {dt.Rows.Count}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading assessment data: " + ex.Message, "Database Error");
            }
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (cmbStudent.SelectedValue == null || cmbModule.SelectedValue == null || cmbLecturer.SelectedValue == null || string.IsNullOrWhiteSpace(txtGradeValue.Text))
            {
                MessageBox.Show("Please fill all required fields.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtNumericMark.Text, out decimal numericMark))
            {
                MessageBox.Show("Marks Obtained must be a valid number.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    string query = @"INSERT INTO Assessment (StudentID, ModuleID, LecturerID, AssessmentType, MarksObtained, TotalMarks, AssessmentDate, Remarks) 
                                     VALUES (@StudentID, @ModuleID, @LecturerID, @Type, @Marks, @Total, @Date, @Remarks)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@StudentID", cmbStudent.SelectedValue);
                        cmd.Parameters.AddWithValue("@ModuleID", cmbModule.SelectedValue);
                        cmd.Parameters.AddWithValue("@LecturerID", cmbLecturer.SelectedValue);
                        cmd.Parameters.AddWithValue("@Type", txtGradeValue.Text.Trim());
                        cmd.Parameters.AddWithValue("@Marks", numericMark);
                        cmd.Parameters.AddWithValue("@Total", 100);
                        cmd.Parameters.AddWithValue("@Date", dtpDateAwarded.Value);
                        cmd.Parameters.AddWithValue("@Remarks", txtComments.Text.Trim());

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Assessment added successfully.", "Success");
                LoadGradesData();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding assessment: " + ex.Message, "Error");
            }
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (selectedGradeID == 0)
            {
                MessageBox.Show("Please select an assessment to update first.", "Warning");
                return;
            }

            if (cmbStudent.SelectedValue == null || cmbModule.SelectedValue == null || cmbLecturer.SelectedValue == null || string.IsNullOrWhiteSpace(txtGradeValue.Text))
            {
                MessageBox.Show("Please fill all required fields.", "Validation");
                return;
            }

            if (!decimal.TryParse(txtNumericMark.Text, out decimal numericMark))
            {
                MessageBox.Show("Marks Obtained must be a valid number.", "Validation");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    string query = @"UPDATE Assessment SET StudentID=@StudentID, ModuleID=@ModuleID, LecturerID=@LecturerID, 
                                     AssessmentType=@Type, MarksObtained=@Marks, AssessmentDate=@Date, Remarks=@Remarks 
                                     WHERE AssessmentID=@ID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@StudentID", cmbStudent.SelectedValue);
                        cmd.Parameters.AddWithValue("@ModuleID", cmbModule.SelectedValue);
                        cmd.Parameters.AddWithValue("@LecturerID", cmbLecturer.SelectedValue);
                        cmd.Parameters.AddWithValue("@Type", txtGradeValue.Text.Trim());
                        cmd.Parameters.AddWithValue("@Marks", numericMark);
                        cmd.Parameters.AddWithValue("@Date", dtpDateAwarded.Value);
                        cmd.Parameters.AddWithValue("@Remarks", txtComments.Text.Trim());
                        cmd.Parameters.AddWithValue("@ID", selectedGradeID);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Assessment updated successfully.", "Success");
                LoadGradesData();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating assessment: " + ex.Message, "Error");
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (selectedGradeID == 0) return;

            if (MessageBox.Show("Are you sure you want to delete this record?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand("DELETE FROM Assessment WHERE AssessmentID=@ID", con))
                        {
                            cmd.Parameters.AddWithValue("@ID", selectedGradeID);
                            con.Open();
                            cmd.ExecuteNonQuery();
                        }
                    }
                    LoadGradesData();
                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting: " + ex.Message);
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
            cmbModule.SelectedIndex = -1;
            cmbLecturer.SelectedIndex = -1;
            txtGradeValue.Clear();
            txtNumericMark.Clear();
            dtpDateAwarded.Value = DateTime.Now;
            txtComments.Clear();
            selectedGradeID = 0;
        }

        private void dgvGrades_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    DataGridViewRow row = dgvGrades.Rows[e.RowIndex];
                    selectedGradeID = Convert.ToInt32(row.Cells["GradeID"].Value);

                    if (row.Cells["StudentID"].Value != DBNull.Value) cmbStudent.SelectedValue = row.Cells["StudentID"].Value;
                    if (row.Cells["ModuleID"].Value != DBNull.Value) cmbModule.SelectedValue = row.Cells["ModuleID"].Value;
                    if (row.Cells["LecturerID"].Value != DBNull.Value) cmbLecturer.SelectedValue = row.Cells["LecturerID"].Value;

                    txtGradeValue.Text = row.Cells["GradeValue"].Value?.ToString() ?? "";
                    txtNumericMark.Text = row.Cells["NumericMark"].Value?.ToString() ?? "";
                    dtpDateAwarded.Value = Convert.ToDateTime(row.Cells["DateAwarded"].Value);
                    txtComments.Text = row.Cells["Comments"].Value?.ToString() ?? "";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error selecting: " + ex.Message);
                }
            }
        }

        private void btnBack_Click(object? sender, EventArgs e)
        {
            this.Close();
        }

        private void txtSearch_TextChanged(object? sender, EventArgs e)
        {
            SearchGrades();
        }

        private void SearchGrades()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    string searchTerm = "%" + txtSearch.Text.Trim() + "%";
                    string query = @"SELECT a.AssessmentID AS GradeID, s.FirstName + ' ' + s.LastName AS StudentName, m.ModuleName, 
                                     l.FirstName + ' ' + l.LastName AS LecturerName, a.AssessmentType AS GradeValue, a.MarksObtained AS NumericMark, 
                                     a.AssessmentDate AS DateAwarded, a.Remarks AS Comments, a.StudentID, a.ModuleID, a.LecturerID
                                     FROM Assessment a
                                     LEFT JOIN Student s ON a.StudentID = s.StudentID
                                     LEFT JOIN Module m ON a.ModuleID = m.ModuleID
                                     LEFT JOIN Lecturer l ON a.LecturerID = l.LecturerID
                                     WHERE s.FirstName LIKE @Search OR s.LastName LIKE @Search OR m.ModuleName LIKE @Search OR a.AssessmentType LIKE @Search";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    da.SelectCommand.Parameters.AddWithValue("@Search", searchTerm);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvGrades.DataSource = dt;
                    lblTotal.Text = $"Total: {dt.Rows.Count}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching: " + ex.Message);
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

            e.Graphics.DrawString("Assessment Report", new Font("Segoe UI", 20, FontStyle.Bold), Brushes.DarkBlue, 250, y);
            y += 60;

            e.Graphics.DrawString("Student", new Font("Segoe UI", 10, FontStyle.Bold), Brushes.Black, 50, y);
            e.Graphics.DrawString("Module", new Font("Segoe UI", 10, FontStyle.Bold), Brushes.Black, 250, y);
            e.Graphics.DrawString("Assessment", new Font("Segoe UI", 10, FontStyle.Bold), Brushes.Black, 450, y);
            e.Graphics.DrawString("Mark", new Font("Segoe UI", 10, FontStyle.Bold), Brushes.Black, 650, y);
            e.Graphics.DrawLine(Pens.Black, 50, y + 20, 750, y + 20);
            y += 30;

            foreach (DataGridViewRow row in dgvGrades.Rows)
            {
                if (row.IsNewRow) continue;

                e.Graphics.DrawString(row.Cells["StudentName"].Value?.ToString() ?? "", new Font("Segoe UI", 10), Brushes.Black, 50, y);
                e.Graphics.DrawString(row.Cells["ModuleName"].Value?.ToString() ?? "", new Font("Segoe UI", 10), Brushes.Black, 250, y);
                e.Graphics.DrawString(row.Cells["GradeValue"].Value?.ToString() ?? "", new Font("Segoe UI", 10), Brushes.Black, 450, y);
                e.Graphics.DrawString(row.Cells["NumericMark"].Value?.ToString() ?? "", new Font("Segoe UI", 10), Brushes.Black, 650, y);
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
                sfd.FileName = "Assessments.csv";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (StreamWriter sw = new StreamWriter(sfd.FileName))
                    {
                        sw.WriteLine("Student,Module,AssessmentType,Marks,Date");
                        foreach (DataGridViewRow row in dgvGrades.Rows)
                        {
                            if (row.IsNewRow) continue;
                            sw.WriteLine($"{row.Cells["StudentName"].Value},{row.Cells["ModuleName"].Value},{row.Cells["GradeValue"].Value},{row.Cells["NumericMark"].Value},{row.Cells["DateAwarded"].Value}");
                        }
                    }
                    MessageBox.Show("Data exported successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Export error: " + ex.Message);
            }
        }
    }
}
