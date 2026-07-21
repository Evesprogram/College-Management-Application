using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;

namespace CollegeApp
{
    public partial class FinanceForm : Form
    {
        private int selectedInvoiceID = 0;

        public FinanceForm()
        {
            InitializeComponent();
        }

        private void FinanceForm_Load(object sender, EventArgs e)
        {
            UIHelper.ApplyModernStyle(this);
            LoadStudents();
            LoadFinanceData();
            cmbStatus.Items.Clear();
            cmbStatus.Items.AddRange(new object[] { "Unpaid", "Paid", "PartiallyPaid" });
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

        private void LoadFinanceData()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    string query = @"SELECT f.InvoiceID, s.FirstName + ' ' + s.LastName AS StudentName, f.Amount, 
                                     f.DueDate, f.PaidDate, f.Status, f.Description, f.StudentID
                                     FROM Finance f
                                     LEFT JOIN Student s ON f.StudentID = s.StudentID";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvFinance.DataSource = dt;

                    if (dgvFinance.Columns["StudentID"] != null)
                        dgvFinance.Columns["StudentID"].Visible = false;

                    lblTotal.Text = $"Total: {dt.Rows.Count}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading finance data: " + ex.Message, "Database Error");
            }
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (cmbStudent.SelectedValue == null || !decimal.TryParse(txtAmount.Text, out decimal amount) || cmbStatus.SelectedItem == null)
            {
                MessageBox.Show("Please fill all required fields (Student, Amount, Status) and ensure Amount is a valid number.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    string query = "INSERT INTO Finance (StudentID, Amount, DueDate, PaidDate, Status, Description) VALUES (@StudentID, @Amount, @DueDate, @PaidDate, @Status, @Description)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@StudentID", cmbStudent.SelectedValue);
                        cmd.Parameters.AddWithValue("@Amount", amount);
                        cmd.Parameters.AddWithValue("@DueDate", dtpDueDate.Value);
                        cmd.Parameters.AddWithValue("@PaidDate", dtpPaidDate.Checked ? (object)dtpPaidDate.Value : DBNull.Value);
                        cmd.Parameters.AddWithValue("@Status", cmbStatus.SelectedItem?.ToString() ?? "Unpaid");
                        cmd.Parameters.AddWithValue("@Description", txtDescription.Text.Trim());

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Finance record added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadFinanceData();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding finance record: " + ex.Message, "Error");
            }
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (selectedInvoiceID == 0)
            {
                MessageBox.Show("Please select a finance record to update first.", "Warning");
                return;
            }

            if (cmbStudent.SelectedValue == null || !decimal.TryParse(txtAmount.Text, out decimal amount) || cmbStatus.SelectedItem == null)
            {
                MessageBox.Show("Please fill all required fields (Student, Amount, Status) and ensure Amount is a valid number.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    string query = "UPDATE Finance SET StudentID=@StudentID, Amount=@Amount, DueDate=@DueDate, PaidDate=@PaidDate, Status=@Status, Description=@Description WHERE InvoiceID=@ID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@StudentID", cmbStudent.SelectedValue);
                        cmd.Parameters.AddWithValue("@Amount", amount);
                        cmd.Parameters.AddWithValue("@DueDate", dtpDueDate.Value);
                        cmd.Parameters.AddWithValue("@PaidDate", dtpPaidDate.Checked ? (object)dtpPaidDate.Value : DBNull.Value);
                        cmd.Parameters.AddWithValue("@Status", cmbStatus.SelectedItem?.ToString() ?? "Unpaid");
                        cmd.Parameters.AddWithValue("@Description", txtDescription.Text.Trim());
                        cmd.Parameters.AddWithValue("@ID", selectedInvoiceID);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Finance record updated successfully.", "Success");
                LoadFinanceData();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating finance record: " + ex.Message, "Error");
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (selectedInvoiceID == 0)
            {
                MessageBox.Show("Please select a finance record to delete first.", "Warning");
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this finance record?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand("DELETE FROM Finance WHERE InvoiceID=@ID", con))
                        {
                            cmd.Parameters.AddWithValue("@ID", selectedInvoiceID);
                            con.Open();
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Finance record deleted successfully.", "Success");
                    LoadFinanceData();
                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting finance record: " + ex.Message, "Error");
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
            txtAmount.Clear();
            dtpDueDate.Value = DateTime.Now;
            dtpPaidDate.Value = DateTime.Now;
            dtpPaidDate.Checked = false;
            cmbStatus.SelectedIndex = -1;
            txtDescription.Clear();
            selectedInvoiceID = 0;
        }

        private void dgvFinance_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    DataGridViewRow row = dgvFinance.Rows[e.RowIndex];
                    selectedInvoiceID = Convert.ToInt32(row.Cells["InvoiceID"].Value);

                    if (row.Cells["StudentID"].Value != DBNull.Value)
                    {
                        cmbStudent.SelectedValue = row.Cells["StudentID"].Value;
                    }
                    else
                    {
                        cmbStudent.SelectedIndex = -1;
                    }

                    txtAmount.Text = row.Cells["Amount"].Value?.ToString() ?? "";
                    dtpDueDate.Value = Convert.ToDateTime(row.Cells["DueDate"].Value);
                    if (row.Cells["PaidDate"].Value != DBNull.Value)
                    {
                        dtpPaidDate.Value = Convert.ToDateTime(row.Cells["PaidDate"].Value);
                        dtpPaidDate.Checked = true;
                    }
                    else
                    {
                        dtpPaidDate.Checked = false;
                    }
                    cmbStatus.SelectedItem = row.Cells["Status"].Value?.ToString() ?? "";
                    txtDescription.Text = row.Cells["Description"].Value?.ToString() ?? "";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error selecting finance record: " + ex.Message);
                }
            }
        }

        private void btnBack_Click(object? sender, EventArgs e)
        {
            this.Close();
        }

        private void txtSearch_TextChanged(object? sender, EventArgs e)
        {
            SearchFinance();
        }

        private void SearchFinance()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    string searchTerm = "%" + txtSearch.Text.Trim() + "%";
                    string query = @"SELECT f.InvoiceID, s.FirstName + ' ' + s.LastName AS StudentName, f.Amount, 
                                     f.DueDate, f.PaidDate, f.Status, f.Description, f.StudentID
                                     FROM Finance f
                                     LEFT JOIN Student s ON f.StudentID = s.StudentID
                                     WHERE s.FirstName LIKE @SearchTerm OR s.LastName LIKE @SearchTerm OR f.Status LIKE @SearchTerm OR f.Description LIKE @SearchTerm";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    da.SelectCommand.Parameters.AddWithValue("@SearchTerm", searchTerm);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvFinance.DataSource = dt;
                    lblTotal.Text = $"Total: {dt.Rows.Count}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching finance data: " + ex.Message, "Database Error");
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

            e.Graphics.DrawString("Finance Records Report", new Font("Segoe UI", 20, FontStyle.Bold), Brushes.DarkBlue, 250, y);
            y += 60;

            e.Graphics.DrawString("ID", new Font("Segoe UI", 10, FontStyle.Bold), Brushes.Black, 50, y);
            e.Graphics.DrawString("Student Name", new Font("Segoe UI", 10, FontStyle.Bold), Brushes.Black, 100, y);
            e.Graphics.DrawString("Amount", new Font("Segoe UI", 10, FontStyle.Bold), Brushes.Black, 250, y);
            e.Graphics.DrawString("Due Date", new Font("Segoe UI", 10, FontStyle.Bold), Brushes.Black, 350, y);
            e.Graphics.DrawString("Paid Date", new Font("Segoe UI", 10, FontStyle.Bold), Brushes.Black, 450, y);
            e.Graphics.DrawString("Status", new Font("Segoe UI", 10, FontStyle.Bold), Brushes.Black, 550, y);
            e.Graphics.DrawString("Description", new Font("Segoe UI", 10, FontStyle.Bold), Brushes.Black, 650, y);
            e.Graphics.DrawLine(Pens.Black, 50, y + 20, 750, y + 20);
            y += 30;

            foreach (DataGridViewRow row in dgvFinance.Rows)
            {
                if (row.IsNewRow) continue;

                e.Graphics.DrawString(row.Cells["InvoiceID"].Value?.ToString() ?? "", new Font("Segoe UI", 10), Brushes.Black, 50, y);
                e.Graphics.DrawString(row.Cells["StudentName"].Value?.ToString() ?? "", new Font("Segoe UI", 10), Brushes.Black, 100, y);
                e.Graphics.DrawString(Convert.ToDecimal(row.Cells["Amount"].Value).ToString("C"), new Font("Segoe UI", 10), Brushes.Black, 250, y);
                e.Graphics.DrawString(Convert.ToDateTime(row.Cells["DueDate"].Value).ToShortDateString(), new Font("Segoe UI", 10), Brushes.Black, 350, y);
                e.Graphics.DrawString(row.Cells["PaidDate"].Value == DBNull.Value ? "N/A" : Convert.ToDateTime(row.Cells["PaidDate"].Value).ToShortDateString(), new Font("Segoe UI", 10), Brushes.Black, 450, y);
                e.Graphics.DrawString(row.Cells["Status"].Value?.ToString() ?? "", new Font("Segoe UI", 10), Brushes.Black, 550, y);
                e.Graphics.DrawString(row.Cells["Description"].Value?.ToString() ?? "", new Font("Segoe UI", 10), Brushes.Black, 650, y);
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
                sfd.FileName = "FinanceReport.csv";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (StreamWriter sw = new StreamWriter(sfd.FileName))
                    {
                        sw.WriteLine("InvoiceID,StudentName,Amount,DueDate,PaidDate,Status,Description");
                        foreach (DataGridViewRow row in dgvFinance.Rows)
                        {
                            if (row.IsNewRow) continue;
                            sw.WriteLine($"{row.Cells["InvoiceID"].Value},{row.Cells["StudentName"].Value},{row.Cells["Amount"].Value},{Convert.ToDateTime(row.Cells["DueDate"].Value).ToShortDateString()},{ (row.Cells["PaidDate"].Value == DBNull.Value ? "N/A" : Convert.ToDateTime(row.Cells["PaidDate"].Value).ToShortDateString()) },{row.Cells["Status"].Value},{row.Cells["Description"].Value}");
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
