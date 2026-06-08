using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace LibraryManagementSystem
{
    public partial class ReportsForm : Form
    {
        public ReportsForm() { InitializeComponent(); }

        private void btnAllIssued_Click(object sender, EventArgs e) => LoadReport(
            @"SELECT ib.IssueID, b.Title, m.FullName as Member, m.MemberCode,
                     ib.IssueDate, ib.DueDate, ib.ReturnDate, ib.FineAmount, ib.Status
              FROM IssuedBooks ib JOIN Books b ON ib.BookID=b.BookID JOIN Members m ON ib.MemberID=m.MemberID
              ORDER BY ib.IssueDate DESC", "All Issued Books");

        private void btnOverdue_Click(object sender, EventArgs e) => LoadReport(
            @"SELECT ib.IssueID, b.Title, m.FullName, m.Phone,
                     ib.IssueDate, ib.DueDate, DATEDIFF(CURDATE(),ib.DueDate) as DaysOverdue,
                     DATEDIFF(CURDATE(),ib.DueDate)*5 as EstimatedFine
              FROM IssuedBooks ib JOIN Books b ON ib.BookID=b.BookID JOIN Members m ON ib.MemberID=m.MemberID
              WHERE ib.Status='Issued' AND ib.DueDate < CURDATE()
              ORDER BY ib.DueDate", "Overdue Books");

        private void btnPopular_Click(object sender, EventArgs e) => LoadReport(
            @"SELECT b.Title, b.Author, COUNT(ib.IssueID) as TimesIssued, b.AvailableCopies
              FROM Books b LEFT JOIN IssuedBooks ib ON b.BookID=ib.BookID
              GROUP BY b.BookID ORDER BY TimesIssued DESC", "Most Popular Books");

        private void LoadReport(string query, string title)
        {
            lblReportTitle.Text = title;
            try
            {
                using (var con = DBHelper.GetConnection())
                {
                    con.Open();
                    var da = new MySqlDataAdapter(query, con);
                    var dt = new DataTable();
                    da.Fill(dt);
                    dgvReport.DataSource = dt;
                    lblCount.Text = $"{dt.Rows.Count} records";
                }
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }
    }
}