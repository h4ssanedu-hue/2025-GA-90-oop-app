using System;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace LibraryManagementSystem
{
    public partial class ReturnBookForm : Form
    {
        public ReturnBookForm() { InitializeComponent(); LoadIssuedBooks(); }

        private void LoadIssuedBooks()
        {
            try
            {
                using (var con = DBHelper.GetConnection())
                {
                    con.Open();
                    string q = @"SELECT ib.IssueID, b.Title, m.FullName, m.MemberCode,
                                        ib.IssueDate, ib.DueDate,
                                        CASE WHEN ib.DueDate < CURDATE() THEN 'Overdue' ELSE 'On Time' END as DueStatus
                                 FROM IssuedBooks ib
                                 JOIN Books b ON ib.BookID=b.BookID
                                 JOIN Members m ON ib.MemberID=m.MemberID
                                 WHERE ib.Status='Issued'
                                 ORDER BY ib.DueDate";
                    var da = new MySqlDataAdapter(q, con);
                    var dt = new System.Data.DataTable();
                    da.Fill(dt);
                    dgvIssued.DataSource = dt;
                }
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            if (dgvIssued.SelectedRows.Count == 0) { MessageBox.Show("Select a record."); return; }

            int issueId = Convert.ToInt32(dgvIssued.SelectedRows[0].Cells["IssueID"].Value);
            DateTime dueDate = Convert.ToDateTime(dgvIssued.SelectedRows[0].Cells["DueDate"].Value);
            DateTime returnDate = DateTime.Today;

            decimal fine = 0;
            if (returnDate > dueDate)
                fine = (decimal)(returnDate - dueDate).TotalDays * 5;

            string msg = fine > 0 ? $"Fine: Rs. {fine}\nProceed with return?" : "Return this book?";
            if (MessageBox.Show(msg, "Return Book", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            try
            {
                using (var con = DBHelper.GetConnection())
                {
                    con.Open();
                    var getBook = new MySqlCommand("SELECT BookID FROM IssuedBooks WHERE IssueID=@id", con);
                    getBook.Parameters.AddWithValue("@id", issueId);
                    int bookId = Convert.ToInt32(getBook.ExecuteScalar());

                    var cmd = new MySqlCommand(@"UPDATE IssuedBooks SET ReturnDate=@r, FineAmount=@f, Status='Returned'
                                               WHERE IssueID=@id", con);
                    cmd.Parameters.AddWithValue("@r", returnDate);
                    cmd.Parameters.AddWithValue("@f", fine);
                    cmd.Parameters.AddWithValue("@id", issueId);
                    cmd.ExecuteNonQuery();

                    new MySqlCommand($"UPDATE Books SET AvailableCopies=AvailableCopies+1 WHERE BookID={bookId}", con).ExecuteNonQuery();

                    MessageBox.Show($"✅ Book returned successfully!\nFine Collected: Rs. {fine}", "Success");
                    LoadIssuedBooks();
                }
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }
    }
}