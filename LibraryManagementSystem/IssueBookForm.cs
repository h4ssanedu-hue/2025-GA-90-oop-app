using System;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace LibraryManagementSystem
{
    public partial class IssueBookForm : Form
    {
        public IssueBookForm() { InitializeComponent(); LoadDropdowns(); }

        private void LoadDropdowns()
        {
            try
            {
                using (var con = DBHelper.GetConnection())
                {
                    con.Open();
                    var cmd = new MySqlCommand("SELECT BookID, CONCAT(Title,' [',AvailableCopies,' avail]') as BookName FROM Books WHERE AvailableCopies > 0 ORDER BY Title", con);
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                            cmbBook.Items.Add(new ComboItem(r.GetInt32(0), r.GetString(1)));
                    }
                    cmd = new MySqlCommand("SELECT MemberID, CONCAT(MemberCode,' - ',FullName) FROM Members WHERE Status='Active' ORDER BY FullName", con);
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                            cmbMember.Items.Add(new ComboItem(r.GetInt32(0), r.GetString(1)));
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void btnIssue_Click(object sender, EventArgs e)
        {
            if (cmbBook.SelectedItem == null || cmbMember.SelectedItem == null)
            {
                MessageBox.Show("Please select both book and member.");
                return;
            }

            int bookId = ((ComboItem)cmbBook.SelectedItem).ID;
            int memberId = ((ComboItem)cmbMember.SelectedItem).ID;

            try
            {
                using (var con = DBHelper.GetConnection())
                {
                    con.Open();
                    var chk = new MySqlCommand("SELECT COUNT(*) FROM IssuedBooks WHERE BookID=@b AND MemberID=@m AND Status='Issued'", con);
                    chk.Parameters.AddWithValue("@b", bookId);
                    chk.Parameters.AddWithValue("@m", memberId);
                    if (Convert.ToInt32(chk.ExecuteScalar()) > 0)
                    {
                        MessageBox.Show("This member already has this book issued.");
                        return;
                    }

                    var cmd = new MySqlCommand(@"INSERT INTO IssuedBooks (BookID,MemberID,IssuedBy,IssueDate,DueDate,Status)
                                                VALUES(@b,@m,@u,@issue,@due,'Issued')", con);
                    cmd.Parameters.AddWithValue("@b", bookId);
                    cmd.Parameters.AddWithValue("@m", memberId);
                    cmd.Parameters.AddWithValue("@u", Session.UserID);
                    cmd.Parameters.AddWithValue("@issue", dtpIssue.Value.Date);
                    cmd.Parameters.AddWithValue("@due", dtpDue.Value.Date);
                    cmd.ExecuteNonQuery();

                    new MySqlCommand($"UPDATE Books SET AvailableCopies=AvailableCopies-1 WHERE BookID={bookId}", con).ExecuteNonQuery();

                    MessageBox.Show("✅ Book issued successfully!", "Success");
                    this.Close();
                }
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void btnCancel_Click(object sender, EventArgs e) => this.Close();
    }

    public class ComboItem
    {
        public int ID { get; }
        public string Name { get; }
        public ComboItem(int id, string name) { ID = id; Name = name; }
        public override string ToString() => Name;
    }
}