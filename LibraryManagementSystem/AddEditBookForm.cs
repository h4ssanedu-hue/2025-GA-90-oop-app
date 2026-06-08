using System;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace LibraryManagementSystem
{
    public partial class AddEditBookForm : Form
    {
        private int bookId = 0;

        public AddEditBookForm(int id = 0)
        {
            InitializeComponent();
            bookId = id;
            if (id > 0) { this.Text = "Edit Book"; LoadBook(id); }
            else this.Text = "Add New Book";
        }

        private void LoadBook(int id)
        {
            try
            {
                using (var con = DBHelper.GetConnection())
                {
                    con.Open();
                    var cmd = new MySqlCommand("SELECT * FROM Books WHERE BookID=@id", con);
                    cmd.Parameters.AddWithValue("@id", id);
                    using (var r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            txtISBN.Text = r["ISBN"].ToString();
                            txtTitle.Text = r["Title"].ToString();
                            txtAuthor.Text = r["Author"].ToString();
                            txtPublisher.Text = r["Publisher"].ToString();
                            cmbCategory.Text = r["Category"].ToString();
                            numTotal.Value = Convert.ToInt32(r["TotalCopies"]);
                            numAvailable.Value = Convert.ToInt32(r["AvailableCopies"]);
                            txtShelf.Text = r["ShelfLocation"].ToString();
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTitle.Text)) { MessageBox.Show("Title is required."); return; }

            try
            {
                using (var con = DBHelper.GetConnection())
                {
                    con.Open();
                    string query;
                    if (bookId == 0)
                        query = @"INSERT INTO Books (ISBN,Title,Author,Publisher,Category,TotalCopies,AvailableCopies,ShelfLocation)
                                  VALUES(@isbn,@title,@author,@pub,@cat,@total,@avail,@shelf)";
                    else
                        query = @"UPDATE Books SET ISBN=@isbn,Title=@title,Author=@author,Publisher=@pub,
                                  Category=@cat,TotalCopies=@total,AvailableCopies=@avail,ShelfLocation=@shelf
                                  WHERE BookID=@id";

                    var cmd = new MySqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@isbn", txtISBN.Text);
                    cmd.Parameters.AddWithValue("@title", txtTitle.Text);
                    cmd.Parameters.AddWithValue("@author", txtAuthor.Text);
                    cmd.Parameters.AddWithValue("@pub", txtPublisher.Text);
                    cmd.Parameters.AddWithValue("@cat", cmbCategory.Text);
                    cmd.Parameters.AddWithValue("@total", numTotal.Value);
                    cmd.Parameters.AddWithValue("@avail", numAvailable.Value);
                    cmd.Parameters.AddWithValue("@shelf", txtShelf.Text);
                    if (bookId > 0) cmd.Parameters.AddWithValue("@id", bookId);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show(bookId == 0 ? "Book added!" : "Book updated!");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void btnCancel_Click(object sender, EventArgs e) => this.Close();
    }
}