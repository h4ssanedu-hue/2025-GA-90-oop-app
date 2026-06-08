using MySql.Data.MySqlClient;
using Org.BouncyCastle.Asn1.Cmp;
using System;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Runtime.CompilerServices.RuntimeHelpers;

namespace LibraryManagementSystem
{
    public partial class AddEditMemberForm : Form
    {
        private int memberId = 0;

        public AddEditMemberForm(int id = 0)
        {
            InitializeComponent();
            memberId = id;
            if (id > 0) { this.Text = "Edit Member"; LoadMember(id); }
            else { this.Text = "Add New Member"; GenerateMemberCode(); }
        }

        private void GenerateMemberCode()
        {
            txtCode.Text = "MEM" + DateTime.Now.ToString("yyMMddHHmm");
        }

        private void LoadMember(int id)
        {
            try
            {
                using (var con = DBHelper.GetConnection())
                {
                    con.Open();
                    var cmd = new MySqlCommand("SELECT * FROM Members WHERE MemberID=@id", con);
                    cmd.Parameters.AddWithValue("@id", id);
                    using (var r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            txtCode.Text = r["MemberCode"].ToString();
                            txtName.Text = r["FullName"].ToString();
                            txtEmail.Text = r["Email"].ToString();
                            txtPhone.Text = r["Phone"].ToString();
                            txtAddress.Text = r["Address"].ToString();
                            dtpMembership.Value = Convert.ToDateTime(r["MembershipDate"]);
                            dtpExpiry.Value = Convert.ToDateTime(r["ExpiryDate"]);
                            cmbStatus.Text = r["Status"].ToString();
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtName.Text)) { MessageBox.Show("Name is required."); return; }
            try
            {
                using (var con = DBHelper.GetConnection())
                {
                    con.Open();
                    string q = memberId == 0
                        ? "INSERT INTO Members (MemberCode,FullName,Email,Phone,Address,MembershipDate,ExpiryDate,Status) VALUES(@c,@n,@e,@p,@a,@md,@ed,@s)"
                        : "UPDATE Members SET MemberCode=@c,FullName=@n,Email=@e,Phone=@p,Address=@a,MembershipDate=@md,ExpiryDate=@ed,Status=@s WHERE MemberID=@id";
                    var cmd = new MySqlCommand(q, con);
                    cmd.Parameters.AddWithValue("@c", txtCode.Text);
                    cmd.Parameters.AddWithValue("@n", txtName.Text);
                    cmd.Parameters.AddWithValue("@e", txtEmail.Text);
                    cmd.Parameters.AddWithValue("@p", txtPhone.Text);
                    cmd.Parameters.AddWithValue("@a", txtAddress.Text);
                    cmd.Parameters.AddWithValue("@md", dtpMembership.Value.Date);
                    cmd.Parameters.AddWithValue("@ed", dtpExpiry.Value.Date);
                    cmd.Parameters.AddWithValue("@s", cmbStatus.Text);
                    if (memberId > 0) cmd.Parameters.AddWithValue("@id", memberId);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show(memberId == 0 ? "Member added!" : "Member updated!");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void btnCancel_Click(object sender, EventArgs e) => this.Close();
    }
}