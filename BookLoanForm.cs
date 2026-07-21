using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;

namespace CollegeApp
{
    public partial class BookLoanForm : Form
    {
        private int selectedLoanID = 0;

        public BookLoanForm()
        {
            InitializeComponent();
        }

        private void BookLoanForm_Load(object sender, EventArgs e)
        {
            UIHelper.ApplyModernStyle(this);
            LoadBooks();
            LoadStudents();
            LoadBookLoanData();
            cmbStatus.Items.Clear();
            cmbStatus.Items.AddRange(new object[] { "On Loan", "Returned", "Overdue" });
            cmbStatus.SelectedIndex = -1;
        }

        private void LoadBooks()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    SqlDataAdapter da = new SqlDataAdapter("SELECT BookID, Title FROM Book ORDER BY Title", con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbBook.DataSource = dt;
                    cmbBook.DisplayMember = "Title";
                    cmbBook.ValueMember = "BookID";
                    cmbBook.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading books: " + ex.Message, "Database Error");
            }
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

        private void LoadBookLoanData()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    string query = @"SELECT bl.LoanID, b.Title AS BookTitle, s.FirstName + ' ' + s.LastName AS StudentName, 
                                     bl.LoanDate, bl.DueDate, bl.ReturnedDate, bl.Status, bl.BookID, bl.StudentID
                                     FROM BookLoan bl
                                     LEFT JOIN Book b ON bl.BookID = b.BookID
                                     LEFT JOIN Student s ON bl.StudentID = s.StudentID";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvBookLoan.DataSource = dt;

                    if (dgvBookLoan.Columns["BookID"] != null)
                        dgvBookLoan.Columns["BookID"].Visible = false;
                    if (dgvBookLoan.Columns["StudentID"] != null)
                        dgvBookLoan.Columns["StudentID"].Visible = false;

                    lblTotal.Text = $"Total: {dt.Rows.Count}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading book loan data: " + ex.Message, "Database Error");
            }
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (cmbBook.SelectedValue == null || cmbStudent.SelectedValue == null || dtpLoanDate.Value > dtpDueDate.Value)
            {
                MessageBox.Show("Please fill all required fields (Book, Student, Loan Date, Due Date) and ensure Due Date is after Loan Date.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    con.Open();

                    // Check available copies
                    SqlCommand checkCmd = new SqlCommand("SELECT CopiesAvailable FROM Book WHERE BookID = @BookID", con);
                    checkCmd.Parameters.AddWithValue("@BookID", cmbBook.SelectedValue);
                    object result = checkCmd.ExecuteScalar();
                    int copiesAvailable = (result != null && result != DBNull.Value) ? (int)result : 0;

                    if (copiesAvailable <= 0)
                    {
                        MessageBox.Show("Cannot issue loan: no copies available for this book.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Insert loan record
                    string insertQuery = "INSERT INTO BookLoan (BookID, StudentID, LoanDate, DueDate, ReturnedDate, Status) VALUES (@BookID, @StudentID, @LoanDate, @DueDate, @ReturnedDate, @Status)";
                    using (SqlCommand cmd = new SqlCommand(insertQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@BookID", cmbBook.SelectedValue);
                        cmd.Parameters.AddWithValue("@StudentID", cmbStudent.SelectedValue);
                        cmd.Parameters.AddWithValue("@LoanDate", dtpLoanDate.Value);
                        cmd.Parameters.AddWithValue("@DueDate", dtpDueDate.Value);
                        cmd.Parameters.AddWithValue("@ReturnedDate", dtpReturnedDate.Checked ? (object)dtpReturnedDate.Value : DBNull.Value);
                        cmd.Parameters.AddWithValue("@Status", cmbStatus.SelectedItem?.ToString() ?? "On Loan");
                        cmd.ExecuteNonQuery();
                    }

                    // Decrease available copies
                    SqlCommand updateBookCmd = new SqlCommand("UPDATE Book SET CopiesAvailable = CopiesAvailable - 1 WHERE BookID = @BookID", con);
                    updateBookCmd.Parameters.AddWithValue("@BookID", cmbBook.SelectedValue);
                    updateBookCmd.ExecuteNonQuery();
                }

                MessageBox.Show("Book loan added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadBookLoanData();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding book loan: " + ex.Message, "Error");
            }
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (selectedLoanID == 0)
            {
                MessageBox.Show("Please select a book loan to update first.", "Warning");
                return;
            }

            if (cmbBook.SelectedValue == null || cmbStudent.SelectedValue == null || dtpLoanDate.Value > dtpDueDate.Value)
            {
                MessageBox.Show("Please fill all required fields (Book, Student, Loan Date, Due Date) and ensure Due Date is after Loan Date.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    con.Open();

                    // Get old status and new status to adjust book copies
                    SqlCommand getOldStatusCmd = new SqlCommand("SELECT Status, BookID FROM BookLoan WHERE LoanID = @LoanID", con);
                    getOldStatusCmd.Parameters.AddWithValue("@LoanID", selectedLoanID);
                    SqlDataReader reader = getOldStatusCmd.ExecuteReader();
                    string oldStatus = "";
                    int oldBookID = 0;
                    if (reader.Read())
                    {
                        oldStatus = reader["Status"].ToString();
                        oldBookID = Convert.ToInt32(reader["BookID"]);
                    }
                    reader.Close();

                    string newStatus = cmbStatus.SelectedItem?.ToString() ?? "On Loan";

                    // Update loan record
                    string updateQuery = "UPDATE BookLoan SET BookID=@BookID, StudentID=@StudentID, LoanDate=@LoanDate, DueDate=@DueDate, ReturnedDate=@ReturnedDate, Status=@Status WHERE LoanID=@ID";
                    using (SqlCommand cmd = new SqlCommand(updateQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@BookID", cmbBook.SelectedValue);
                        cmd.Parameters.AddWithValue("@StudentID", cmbStudent.SelectedValue);
                        cmd.Parameters.AddWithValue("@LoanDate", dtpLoanDate.Value);
                        cmd.Parameters.AddWithValue("@DueDate", dtpDueDate.Value);
                        cmd.Parameters.AddWithValue("@ReturnedDate", dtpReturnedDate.Checked ? (object)dtpReturnedDate.Value : DBNull.Value);
                        cmd.Parameters.AddWithValue("@Status", newStatus);
                        cmd.Parameters.AddWithValue("@ID", selectedLoanID);
                        cmd.ExecuteNonQuery();
                    }

                    // Adjust book copies based on status change
                    if (oldStatus == "On Loan" && newStatus == "Returned")
                    {
                        SqlCommand updateBookCmd = new SqlCommand("UPDATE Book SET CopiesAvailable = CopiesAvailable + 1 WHERE BookID = @BookID", con);
                        updateBookCmd.Parameters.AddWithValue("@BookID", oldBookID);
                        updateBookCmd.ExecuteNonQuery();
                    }
                    else if (oldStatus == "Returned" && newStatus == "On Loan")
                    {
                        SqlCommand checkCmd = new SqlCommand("SELECT CopiesAvailable FROM Book WHERE BookID = @BookID", con);
                        checkCmd.Parameters.AddWithValue("@BookID", cmbBook.SelectedValue);
                        object result = checkCmd.ExecuteScalar();
                        int copiesAvailable = (result != null && result != DBNull.Value) ? (int)result : 0;

                        if (copiesAvailable <= 0)
                        {
                            MessageBox.Show("Cannot change status to 'On Loan': no copies available for this book.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            // Revert status in DB if validation fails
                            SqlCommand revertStatusCmd = new SqlCommand("UPDATE BookLoan SET Status = @OldStatus WHERE LoanID = @LoanID", con);
                            revertStatusCmd.Parameters.AddWithValue("@OldStatus", oldStatus);
                            revertStatusCmd.Parameters.AddWithValue("@LoanID", selectedLoanID);
                            revertStatusCmd.ExecuteNonQuery();
                            return;
                        }
                        SqlCommand updateBookCmd = new SqlCommand("UPDATE Book SET CopiesAvailable = CopiesAvailable - 1 WHERE BookID = @BookID", con);
                        updateBookCmd.Parameters.AddWithValue("@BookID", cmbBook.SelectedValue);
                        updateBookCmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Book loan updated successfully.", "Success");
                LoadBookLoanData();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating book loan: " + ex.Message, "Error");
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (selectedLoanID == 0)
            {
                MessageBox.Show("Please select a book loan to delete first.", "Warning");
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this book loan?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                    {
                        con.Open();

                        // Get status and book ID before deleting to adjust book copies
                        SqlCommand getStatusCmd = new SqlCommand("SELECT Status, BookID FROM BookLoan WHERE LoanID = @LoanID", con);
                        getStatusCmd.Parameters.AddWithValue("@LoanID", selectedLoanID);
                        SqlDataReader reader = getStatusCmd.ExecuteReader();
                        string status = "";
                        int bookID = 0;
                        if (reader.Read())
                        {
                            status = reader["Status"].ToString();
                            bookID = Convert.ToInt32(reader["BookID"]);
                        }
                        reader.Close();

                        using (SqlCommand cmd = new SqlCommand("DELETE FROM BookLoan WHERE LoanID=@ID", con))
                        {
                            cmd.Parameters.AddWithValue("@ID", selectedLoanID);
                            cmd.ExecuteNonQuery();
                        }

                        // If the book was on loan, increase available copies
                        if (status == "On Loan")
                        {
                            SqlCommand updateBookCmd = new SqlCommand("UPDATE Book SET CopiesAvailable = CopiesAvailable + 1 WHERE BookID = @BookID", con);
                            updateBookCmd.Parameters.AddWithValue("@BookID", bookID);
                            updateBookCmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Book loan deleted successfully.", "Success");
                    LoadBookLoanData();
                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting book loan: " + ex.Message, "Error");
                }
            }
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            cmbBook.SelectedIndex = -1;
            cmbStudent.SelectedIndex = -1;
            dtpLoanDate.Value = DateTime.Now;
            dtpDueDate.Value = DateTime.Now.AddDays(14); // Default due date 2 weeks from now
            dtpReturnedDate.Value = DateTime.Now;
            dtpReturnedDate.Checked = false;
            cmbStatus.SelectedIndex = -1;
            selectedLoanID = 0;
        }

        private void dgvBookLoan_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    DataGridViewRow row = dgvBookLoan.Rows[e.RowIndex];
                    selectedLoanID = Convert.ToInt32(row.Cells["LoanID"].Value);

                    if (row.Cells["BookID"].Value != DBNull.Value)
                    {
                        cmbBook.SelectedValue = row.Cells["BookID"].Value;
                    }
                    else
                    {
                        cmbBook.SelectedIndex = -1;
                    }

                    if (row.Cells["StudentID"].Value != DBNull.Value)
                    {
                        cmbStudent.SelectedValue = row.Cells["StudentID"].Value;
                    }
                    else
                    {
                        cmbStudent.SelectedIndex = -1;
                    }

                    dtpLoanDate.Value = Convert.ToDateTime(row.Cells["LoanDate"].Value);
                    dtpDueDate.Value = Convert.ToDateTime(row.Cells["DueDate"].Value);

                    if (row.Cells["ReturnedDate"].Value != DBNull.Value)
                    {
                        dtpReturnedDate.Value = Convert.ToDateTime(row.Cells["ReturnedDate"].Value);
                        dtpReturnedDate.Checked = true;
                    }
                    else
                    {
                        dtpReturnedDate.Checked = false;
                    }

                    cmbStatus.SelectedItem = row.Cells["Status"].Value?.ToString() ?? "";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error selecting book loan: " + ex.Message);
                }
            }
        }

        private void btnBack_Click(object? sender, EventArgs e)
        {
            this.Close();
        }

        private void txtSearch_TextChanged(object? sender, EventArgs e)
        {
            SearchBookLoan();
        }

        private void SearchBookLoan()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    string searchTerm = "%" + txtSearch.Text.Trim() + "%";
                    string query = @"SELECT bl.LoanID, b.Title AS BookTitle, s.FirstName + ' ' + s.LastName AS StudentName, 
                                     bl.LoanDate, bl.DueDate, bl.ReturnedDate, bl.Status, bl.BookID, bl.StudentID
                                     FROM BookLoan bl
                                     LEFT JOIN Book b ON bl.BookID = b.BookID
                                     LEFT JOIN Student s ON bl.StudentID = s.StudentID
                                     WHERE b.Title LIKE @SearchTerm OR s.FirstName LIKE @SearchTerm OR s.LastName LIKE @SearchTerm OR bl.Status LIKE @SearchTerm";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    da.SelectCommand.Parameters.AddWithValue("@SearchTerm", searchTerm);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvBookLoan.DataSource = dt;
                    lblTotal.Text = $"Total: {dt.Rows.Count}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching book loan data: " + ex.Message, "Database Error");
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

            e.Graphics.DrawString("Book Loan List Report", new Font("Segoe UI", 20, FontStyle.Bold), Brushes.DarkBlue, 250, y);
            y += 60;

            e.Graphics.DrawString("ID", new Font("Segoe UI", 10, FontStyle.Bold), Brushes.Black, 50, y);
            e.Graphics.DrawString("Book Title", new Font("Segoe UI", 10, FontStyle.Bold), Brushes.Black, 100, y);
            e.Graphics.DrawString("Student Name", new Font("Segoe UI", 10, FontStyle.Bold), Brushes.Black, 300, y);
            e.Graphics.DrawString("Due Date", new Font("Segoe UI", 10, FontStyle.Bold), Brushes.Black, 500, y);
            e.Graphics.DrawString("Status", new Font("Segoe UI", 10, FontStyle.Bold), Brushes.Black, 650, y);
            e.Graphics.DrawLine(Pens.Black, 50, y + 20, 750, y + 20);
            y += 30;

            foreach (DataGridViewRow row in dgvBookLoan.Rows)
            {
                if (row.IsNewRow) continue;

                e.Graphics.DrawString(row.Cells["LoanID"].Value?.ToString() ?? "", new Font("Segoe UI", 10), Brushes.Black, 50, y);
                e.Graphics.DrawString(row.Cells["BookTitle"].Value?.ToString() ?? "", new Font("Segoe UI", 10), Brushes.Black, 100, y);
                e.Graphics.DrawString(row.Cells["StudentName"].Value?.ToString() ?? "", new Font("Segoe UI", 10), Brushes.Black, 300, y);
                e.Graphics.DrawString(Convert.ToDateTime(row.Cells["DueDate"].Value).ToShortDateString(), new Font("Segoe UI", 10), Brushes.Black, 500, y);
                e.Graphics.DrawString(row.Cells["Status"].Value?.ToString() ?? "", new Font("Segoe UI", 10), Brushes.Black, 650, y);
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
                sfd.FileName = "BookLoanList.csv";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (StreamWriter sw = new StreamWriter(sfd.FileName))
                    {
                        sw.WriteLine("LoanID,BookTitle,StudentName,LoanDate,DueDate,Status");
                        foreach (DataGridViewRow row in dgvBookLoan.Rows)
                        {
                            if (row.IsNewRow) continue;
                            sw.WriteLine($"{row.Cells["LoanID"].Value},{row.Cells["BookTitle"].Value},{row.Cells["StudentName"].Value},{Convert.ToDateTime(row.Cells["LoanDate"].Value).ToShortDateString()},{Convert.ToDateTime(row.Cells["DueDate"].Value).ToShortDateString()},{row.Cells["Status"].Value}");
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
