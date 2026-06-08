using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace LibraryManagementSystem
{
    public partial class MembersForm : Form
    {
        public MembersForm()
        {
            InitializeComponent();
            PlaceholderHelper.Set(txtSearch, "Search by name or code...");
            LoadMembers();
        }

        private void LoadMembers(string search = "")
        {
            try
            {
                using (var con = DBHelper.GetConnection())
                {
                    con.Open();
                    string q = @"SELECT MemberID, MemberCode, FullName, Email, 
                                        Phone, MembershipDate, ExpiryDate, Status 
                                 FROM Members 
                                 WHERE FullName LIKE @s OR MemberCode LIKE @s 
                                 ORDER BY FullName";
                    var da = new MySqlDataAdapter(q, con);
                    da.SelectCommand.Parameters.AddWithValue("@s", $"%{search}%");
                    var dt = new DataTable();
                    da.Fill(dt);
                    dgvMembers.DataSource = dt;
                    lblCount.Text = $"Total: {dt.Rows.Count} members";
                }
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var frm = new AddEditMemberForm())
                if (frm.ShowDialog() == DialogResult.OK) LoadMembers();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvMembers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a member.");
                return;
            }
            int id = Convert.ToInt32(dgvMembers.SelectedRows[0].Cells["MemberID"].Value);
            using (var frm = new AddEditMemberForm(id))
                if (frm.ShowDialog() == DialogResult.OK) LoadMembers();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvMembers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a member.");
                return;
            }
            if (MessageBox.Show("Do you want to delete thi member?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            int id = Convert.ToInt32(dgvMembers.SelectedRows[0].Cells["MemberID"].Value);
            try
            {
                using (var con = DBHelper.GetConnection())
                {
                    con.Open();
                    new MySqlCommand($"DELETE FROM Members WHERE MemberID={id}", con).ExecuteNonQuery();
                    LoadMembers();
                    MessageBox.Show("✅ Member successfully deleted!");
                }
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadMembers(txtSearch.Text);
        }
    }
}