using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace LibraryManagementSystem
{
    public partial class BooksForm : Form
    {
        public BooksForm()
        {
            InitializeComponent();
            PlaceholderHelper.Set(txtSearch, "Search books...");  
            LoadBooks();
        }

        private void LoadBooks(string search = "")
        {
            try
            {
                using (var con = DBHelper.GetConnection())
                {
                    con.Open();
                    string query = @"SELECT BookID, ISBN, Title, Author, Publisher, 
                                    Category, TotalCopies, AvailableCopies, ShelfLocation 
                                    FROM Books WHERE Title LIKE @s OR Author LIKE @s OR ISBN LIKE @s
                                    ORDER BY Title";
                    var da = new MySqlDataAdapter(query, con);
                    da.SelectCommand.Parameters.AddWithValue("@s", $"%{search}%");
                    var dt = new DataTable();
                    da.Fill(dt);
                    dgvBooks.DataSource = dt;
                    lblCount.Text = $"Total: {dt.Rows.Count} books";
                }
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

     
        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var frm = new AddEditBookForm())
            {
                if (frm.ShowDialog() == DialogResult.OK) LoadBooks();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvBooks.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a book.");
                return;
            }
            int id = Convert.ToInt32(dgvBooks.SelectedRows[0].Cells["BookID"].Value);
            using (var frm = new AddEditBookForm(id))
            {
                if (frm.ShowDialog() == DialogResult.OK) LoadBooks();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvBooks.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a book.");
                return;
            }
            if (MessageBox.Show("Do you want to delete this book?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            int id = Convert.ToInt32(dgvBooks.SelectedRows[0].Cells["BookID"].Value);
            try
            {
                using (var con = DBHelper.GetConnection())
                {
                    con.Open();
                    new MySqlCommand($"DELETE FROM Books WHERE BookID={id}", con).ExecuteNonQuery();
                    LoadBooks();
                    MessageBox.Show("✅ Book successfully deleted!");
                }
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadBooks(txtSearch.Text);
        }
    }
}