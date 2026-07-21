using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;

namespace CollegeApp
{
    public partial class AttendanceForm : Form
    {
        private int selectedAttendanceID = 0;

        public AttendanceForm()
        {
            InitializeComponent();
        }

        private void AttendanceForm_Load(object sender, EventArgs e)
        {
            UIHelper.ApplyModernStyle(this);
            LoadStudents();
            LoadModules();
            LoadAttendanceData();
            cmbStatus.Items.Clear();
            cmbStatus.Items.AddRange(new object[] { "Present", "Absent", "Late", "Excused" });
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

        private void LoadAttendanceData()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    string query = @"SELECT a.AttendanceID, s.FirstName + ' ' + s.LastName AS StudentName, m.ModuleName, 
                                     a.AttendanceDate, a.Status, a.Remarks, a.StudentID, a.ModuleID
                                     FROM Attendance a
                                     LEFT JOIN Student s ON a.StudentID = s.StudentID
                                     LEFT JOIN Module m ON a.ModuleID = m.ModuleID";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvAttendance.DataSource = dt;

                    if (dgvAttendance.Columns["StudentID"] != null) dgvAttendance.Columns["StudentID"].Visible = false;
                    if (dgvAttendance.Columns["ModuleID"] != null) dgvAttendance.Columns["ModuleID"].Visible = false;

                    lblTotal.Text = $"Total: {dt.Rows.Count}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading attendance data: " + ex.Message, "Database Error");
            }
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (cmbStudent.SelectedValue == null || cmbModule.SelectedValue == null || cmbStatus.SelectedItem == null)
            {
                MessageBox.Show("Please fill all required fields.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    string query = "INSERT INTO Attendance (StudentID, ModuleID, AttendanceDate, Status, Remarks) VALUES (@StudentID, @ModuleID, @Date, @Status, @Remarks)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@StudentID", cmbStudent.SelectedValue);
                        cmd.Parameters.AddWithValue("@ModuleID", cmbModule.SelectedValue);
                        cmd.Parameters.AddWithValue("@Date", dtpDateTaken.Value.Date);
                        cmd.Parameters.AddWithValue("@Status", cmbStatus.SelectedItem?.ToString() ?? "Present");
                        cmd.Parameters.AddWithValue("@Remarks", txtRemarks.Text.Trim());

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Attendance added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAttendanceData();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding attendance: " + ex.Message, "Error");
            }
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (selectedAttendanceID == 0)
            {
                MessageBox.Show("Please select a record to update first.", "Warning");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    string query = "UPDATE Attendance SET StudentID=@StudentID, ModuleID=@ModuleID, AttendanceDate=@Date, Status=@Status, Remarks=@Remarks WHERE AttendanceID=@ID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@StudentID", cmbStudent.SelectedValue);
                        cmd.Parameters.AddWithValue("@ModuleID", cmbModule.SelectedValue);
                        cmd.Parameters.AddWithValue("@Date", dtpDateTaken.Value.Date);
                        cmd.Parameters.AddWithValue("@Status", cmbStatus.SelectedItem?.ToString() ?? "Present");
                        cmd.Parameters.AddWithValue("@Remarks", txtRemarks.Text.Trim());
                        cmd.Parameters.AddWithValue("@ID", selectedAttendanceID);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Attendance updated successfully.", "Success");
                LoadAttendanceData();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating attendance: " + ex.Message, "Error");
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (selectedAttendanceID == 0)
            {
                MessageBox.Show("Please select a record to delete first.", "Warning");
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this record?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand("DELETE FROM Attendance WHERE AttendanceID=@ID", con))
                        {
                            cmd.Parameters.AddWithValue("@ID", selectedAttendanceID);
                            con.Open();
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Attendance deleted successfully.", "Success");
                    LoadAttendanceData();
                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting attendance: " + ex.Message, "Error");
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
            dtpDateTaken.Value = DateTime.Now;
            cmbStatus.SelectedIndex = -1;
            txtRemarks.Clear();
            selectedAttendanceID = 0;
        }

        private void dgvAttendance_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    DataGridViewRow row = dgvAttendance.Rows[e.RowIndex];
                    selectedAttendanceID = Convert.ToInt32(row.Cells["AttendanceID"].Value);

                    if (row.Cells["StudentID"].Value != DBNull.Value) cmbStudent.SelectedValue = row.Cells["StudentID"].Value;
                    if (row.Cells["ModuleID"].Value != DBNull.Value) cmbModule.SelectedValue = row.Cells["ModuleID"].Value;

                    dtpDateTaken.Value = Convert.ToDateTime(row.Cells["AttendanceDate"].Value);
                    cmbStatus.SelectedItem = row.Cells["Status"].Value?.ToString();
                    txtRemarks.Text = row.Cells["Remarks"].Value?.ToString() ?? "";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error selecting record: " + ex.Message);
                }
            }
        }

        private void btnBack_Click(object? sender, EventArgs e)
        {
            this.Close();
        }

        private void txtSearch_TextChanged(object? sender, EventArgs e)
        {
            SearchAttendance();
        }

        private void SearchAttendance()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    string searchTerm = "%" + txtSearch.Text.Trim() + "%";
                    string query = @"SELECT a.AttendanceID, s.FirstName + ' ' + s.LastName AS StudentName, m.ModuleName, 
                                     a.AttendanceDate, a.Status, a.Remarks, a.StudentID, a.ModuleID
                                     FROM Attendance a
                                     LEFT JOIN Student s ON a.StudentID = s.StudentID
                                     LEFT JOIN Module m ON a.ModuleID = m.ModuleID
                                     WHERE s.FirstName LIKE @Search OR s.LastName LIKE @Search OR m.ModuleName LIKE @Search OR a.Status LIKE @Search";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    da.SelectCommand.Parameters.AddWithValue("@Search", searchTerm);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvAttendance.DataSource = dt;
                    lblTotal.Text = $"Total: {dt.Rows.Count}";
                }
            }
            catch (Exception ex) { MessageBox.Show("Error searching: " + ex.Message); }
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

            e.Graphics.DrawString("Attendance Report", new Font("Segoe UI", 20, FontStyle.Bold), Brushes.DarkBlue, 250, y);
            y += 60;

            e.Graphics.DrawString("Student", new Font("Segoe UI", 10, FontStyle.Bold), Brushes.Black, 50, y);
            e.Graphics.DrawString("Module", new Font("Segoe UI", 10, FontStyle.Bold), Brushes.Black, 250, y);
            e.Graphics.DrawString("Date", new Font("Segoe UI", 10, FontStyle.Bold), Brushes.Black, 450, y);
            e.Graphics.DrawString("Status", new Font("Segoe UI", 10, FontStyle.Bold), Brushes.Black, 600, y);
            e.Graphics.DrawLine(Pens.Black, 50, y + 20, 750, y + 20);
            y += 30;

            foreach (DataGridViewRow row in dgvAttendance.Rows)
            {
                if (row.IsNewRow) continue;

                e.Graphics.DrawString(row.Cells["StudentName"].Value?.ToString() ?? "", new Font("Segoe UI", 10), Brushes.Black, 50, y);
                e.Graphics.DrawString(row.Cells["ModuleName"].Value?.ToString() ?? "", new Font("Segoe UI", 10), Brushes.Black, 250, y);
                e.Graphics.DrawString(Convert.ToDateTime(row.Cells["AttendanceDate"].Value).ToShortDateString(), new Font("Segoe UI", 10), Brushes.Black, 450, y);
                e.Graphics.DrawString(row.Cells["Status"].Value?.ToString() ?? "", new Font("Segoe UI", 10), Brushes.Black, 600, y);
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
                sfd.FileName = "Attendance.csv";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (StreamWriter sw = new StreamWriter(sfd.FileName))
                    {
                        sw.WriteLine("Student,Module,Date,Status,Remarks");
                        foreach (DataGridViewRow row in dgvAttendance.Rows)
                        {
                            if (row.IsNewRow) continue;
                            sw.WriteLine($"{row.Cells["StudentName"].Value},{row.Cells["ModuleName"].Value},{row.Cells["AttendanceDate"].Value},{row.Cells["Status"].Value},{row.Cells["Remarks"].Value}");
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
