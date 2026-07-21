using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;

namespace CollegeApp
{
    public partial class TimetableForm : Form
    {
        private int selectedTimetableID = 0;

        public TimetableForm()
        {
            InitializeComponent();
        }

        private void TimetableForm_Load(object sender, EventArgs e)
        {
            UIHelper.ApplyModernStyle(this);
            LoadModules();
            LoadLecturers();
            LoadTimetableData();
            cmbDayOfWeek.Items.Clear();
            cmbDayOfWeek.Items.AddRange(new object[] { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" });
            cmbDayOfWeek.SelectedIndex = -1;
            
            // Note: CourseID was removed from the Timetable table in the latest schema
            if (cmbCourse != null) cmbCourse.Enabled = false;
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

        private void LoadTimetableData()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    // CourseID removed to match schema
                    string query = @"SELECT t.TimetableID, m.ModuleName, l.FirstName + ' ' + l.LastName AS LecturerName, 
                                     t.Room, t.DayOfWeek, t.StartTime, t.EndTime, 
                                     t.ModuleID, t.LecturerID
                                     FROM Timetable t
                                     LEFT JOIN Module m ON t.ModuleID = m.ModuleID
                                     LEFT JOIN Lecturer l ON t.LecturerID = l.LecturerID";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvTimetable.DataSource = dt;

                    if (dgvTimetable.Columns["ModuleID"] != null) dgvTimetable.Columns["ModuleID"].Visible = false;
                    if (dgvTimetable.Columns["LecturerID"] != null) dgvTimetable.Columns["LecturerID"].Visible = false;

                    lblTotal.Text = $"Total: {dt.Rows.Count}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading timetable data: " + ex.Message, "Database Error");
            }
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (cmbModule.SelectedValue == null || cmbLecturer.SelectedValue == null || cmbDayOfWeek.SelectedItem == null || string.IsNullOrWhiteSpace(txtRoom.Text))
            {
                MessageBox.Show("Please fill all required fields.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    string query = "INSERT INTO Timetable (ModuleID, LecturerID, Room, DayOfWeek, StartTime, EndTime) VALUES (@ModuleID, @LecturerID, @Room, @DayOfWeek, @StartTime, @EndTime)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@ModuleID", cmbModule.SelectedValue);
                        cmd.Parameters.AddWithValue("@LecturerID", cmbLecturer.SelectedValue);
                        cmd.Parameters.AddWithValue("@Room", txtRoom.Text.Trim());
                        cmd.Parameters.AddWithValue("@DayOfWeek", cmbDayOfWeek.SelectedItem?.ToString() ?? ""); 
                        cmd.Parameters.AddWithValue("@StartTime", dtpStartTime.Value.TimeOfDay);
                        cmd.Parameters.AddWithValue("@EndTime", dtpEndTime.Value.TimeOfDay);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Timetable entry added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadTimetableData();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding timetable entry: " + ex.Message, "Error");
            }
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (selectedTimetableID == 0)
            {
                MessageBox.Show("Please select an entry to update first.", "Warning");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    string query = "UPDATE Timetable SET ModuleID=@ModuleID, LecturerID=@LecturerID, Room=@Room, DayOfWeek=@DayOfWeek, StartTime=@StartTime, EndTime=@EndTime WHERE TimetableID=@ID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@ModuleID", cmbModule.SelectedValue);
                        cmd.Parameters.AddWithValue("@LecturerID", cmbLecturer.SelectedValue);
                        cmd.Parameters.AddWithValue("@Room", txtRoom.Text.Trim());
                        cmd.Parameters.AddWithValue("@DayOfWeek", cmbDayOfWeek.SelectedItem?.ToString() ?? "");
                        cmd.Parameters.AddWithValue("@StartTime", dtpStartTime.Value.TimeOfDay);
                        cmd.Parameters.AddWithValue("@EndTime", dtpEndTime.Value.TimeOfDay);
                        cmd.Parameters.AddWithValue("@ID", selectedTimetableID);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Timetable entry updated successfully.", "Success");
                LoadTimetableData();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating timetable entry: " + ex.Message, "Error");
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (selectedTimetableID == 0)
            {
                MessageBox.Show("Please select an entry to delete first.", "Warning");
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this entry?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand("DELETE FROM Timetable WHERE TimetableID=@ID", con))
                        {
                            cmd.Parameters.AddWithValue("@ID", selectedTimetableID);
                            con.Open();
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Timetable entry deleted successfully.", "Success");
                    LoadTimetableData();
                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting entry: " + ex.Message, "Error");
                }
            }
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            cmbModule.SelectedIndex = -1;
            cmbLecturer.SelectedIndex = -1;
            txtRoom.Clear();
            cmbDayOfWeek.SelectedIndex = -1;
            dtpStartTime.Value = DateTime.Now.Date.AddHours(8); 
            dtpEndTime.Value = DateTime.Now.Date.AddHours(9);   
            selectedTimetableID = 0;
        }

        private void dgvTimetable_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    DataGridViewRow row = dgvTimetable.Rows[e.RowIndex];
                    selectedTimetableID = Convert.ToInt32(row.Cells["TimetableID"].Value);

                    if (row.Cells["ModuleID"].Value != DBNull.Value) cmbModule.SelectedValue = row.Cells["ModuleID"].Value;
                    if (row.Cells["LecturerID"].Value != DBNull.Value) cmbLecturer.SelectedValue = row.Cells["LecturerID"].Value;

                    txtRoom.Text = row.Cells["Room"].Value?.ToString() ?? "";
                    cmbDayOfWeek.SelectedItem = row.Cells["DayOfWeek"].Value?.ToString();
                    
                    if (row.Cells["StartTime"].Value != DBNull.Value)
                    {
                        TimeSpan st = (TimeSpan)row.Cells["StartTime"].Value;
                        dtpStartTime.Value = DateTime.Today.Add(st);
                    }
                    if (row.Cells["EndTime"].Value != DBNull.Value)
                    {
                        TimeSpan et = (TimeSpan)row.Cells["EndTime"].Value;
                        dtpEndTime.Value = DateTime.Today.Add(et);
                    }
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
            SearchTimetable();
        }

        private void SearchTimetable()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    string searchTerm = "%" + txtSearch.Text.Trim() + "%";
                    string query = @"SELECT t.TimetableID, m.ModuleName, l.FirstName + ' ' + l.LastName AS LecturerName, 
                                     t.Room, t.DayOfWeek, t.StartTime, t.EndTime, 
                                     t.ModuleID, t.LecturerID
                                     FROM Timetable t
                                     LEFT JOIN Module m ON t.ModuleID = m.ModuleID
                                     LEFT JOIN Lecturer l ON t.LecturerID = l.LecturerID
                                     WHERE m.ModuleName LIKE @Search OR l.FirstName LIKE @Search OR l.LastName LIKE @Search OR t.Room LIKE @Search OR t.DayOfWeek LIKE @Search";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    da.SelectCommand.Parameters.AddWithValue("@Search", searchTerm);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvTimetable.DataSource = dt;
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

            e.Graphics.DrawString("Timetable Report", new Font("Segoe UI", 20, FontStyle.Bold), Brushes.DarkBlue, 250, y);
            y += 60;

            e.Graphics.DrawString("Module", new Font("Segoe UI", 10, FontStyle.Bold), Brushes.Black, 50, y);
            e.Graphics.DrawString("Lecturer", new Font("Segoe UI", 10, FontStyle.Bold), Brushes.Black, 200, y);
            e.Graphics.DrawString("Day", new Font("Segoe UI", 10, FontStyle.Bold), Brushes.Black, 350, y);
            e.Graphics.DrawString("Time", new Font("Segoe UI", 10, FontStyle.Bold), Brushes.Black, 500, y);
            e.Graphics.DrawString("Room", new Font("Segoe UI", 10, FontStyle.Bold), Brushes.Black, 650, y);
            e.Graphics.DrawLine(Pens.Black, 50, y + 20, 750, y + 20);
            y += 30;

            foreach (DataGridViewRow row in dgvTimetable.Rows)
            {
                if (row.IsNewRow) continue;

                e.Graphics.DrawString(row.Cells["ModuleName"].Value?.ToString() ?? "", new Font("Segoe UI", 10), Brushes.Black, 50, y);
                e.Graphics.DrawString(row.Cells["LecturerName"].Value?.ToString() ?? "", new Font("Segoe UI", 10), Brushes.Black, 200, y);
                e.Graphics.DrawString(row.Cells["DayOfWeek"].Value?.ToString() ?? "", new Font("Segoe UI", 10), Brushes.Black, 350, y);
                e.Graphics.DrawString($"{row.Cells["StartTime"].Value} - {row.Cells["EndTime"].Value}", new Font("Segoe UI", 10), Brushes.Black, 500, y);
                e.Graphics.DrawString(row.Cells["Room"].Value?.ToString() ?? "", new Font("Segoe UI", 10), Brushes.Black, 650, y);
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
                sfd.FileName = "Timetable.csv";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (StreamWriter sw = new StreamWriter(sfd.FileName))
                    {
                        sw.WriteLine("Module,Lecturer,Day,StartTime,EndTime,Room");
                        foreach (DataGridViewRow row in dgvTimetable.Rows)
                        {
                            if (row.IsNewRow) continue;
                            sw.WriteLine($"{row.Cells["ModuleName"].Value},{row.Cells["LecturerName"].Value},{row.Cells["DayOfWeek"].Value},{row.Cells["StartTime"].Value},{row.Cells["EndTime"].Value},{row.Cells["Room"].Value}");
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
