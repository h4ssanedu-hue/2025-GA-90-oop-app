using System;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace LibraryManagementSystem
{
    public partial class DashboardForm : Form
    {
        public DashboardForm()
        {
            InitializeComponent();
            lblUser.Text = $"  {Session.FullName}  |  {Session.Role}";
            LoadStats();
        }

        private void LoadStats()
        {
            try
            {
                using (var con = DBHelper.GetConnection())
                {
                    con.Open();
                    cardTotalBooks.SetValue(GetCount(con, "SELECT COUNT(*) FROM Books"));
                    cardMembers.SetValue(GetCount(con, "SELECT COUNT(*) FROM Members WHERE Status='Active'"));
                    cardIssued.SetValue(GetCount(con, "SELECT COUNT(*) FROM IssuedBooks WHERE Status='Issued'"));
                    cardOverdue.SetValue(GetCount(con, "SELECT COUNT(*) FROM IssuedBooks WHERE Status='Issued' AND DueDate < CURDATE()"));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading stats: " + ex.Message);
            }
        }

        private int GetCount(MySqlConnection con, string query)
        {
            using (var cmd = new MySqlCommand(query, con))
                return Convert.ToInt32(cmd.ExecuteScalar());
        }

        private void btnBooks_Click(object sender, EventArgs e)
        {
            new BooksForm().ShowDialog();
            LoadStats();
        }

        private void btnMembers_Click(object sender, EventArgs e)
        {
            new MembersForm().ShowDialog();
            LoadStats();
        }

        private void btnIssue_Click(object sender, EventArgs e)
        {
            new IssueBookForm().ShowDialog();
            LoadStats();
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            new ReturnBookForm().ShowDialog();
            LoadStats();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            new ReportsForm().ShowDialog();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadStats();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to logout?", "Logout",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                this.Close();
        }
    }
}