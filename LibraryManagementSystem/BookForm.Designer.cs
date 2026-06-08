using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    partial class BooksForm
    {
        private System.ComponentModel.IContainer components = null;
        private DataGridView dgvBooks;
        private TextBox txtSearch;
        private Button btnAdd, btnEdit, btnDelete;
        private Label lblCount;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.Text = "LibraX — Manage Books";
            this.Size = new Size(1000, 620);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(245, 247, 252);
            this.Font = new Font("Segoe UI", 9.5f);

         
            var topBar = new Panel();
            topBar.Dock = DockStyle.Top;
            topBar.Height = 65;
            topBar.BackColor = Color.White;

            var lblTitle = new Label();
            lblTitle.Text = "📖  Book Management";
            lblTitle.Font = new Font("Segoe UI", 15, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(15, 32, 65);
            lblTitle.Location = new Point(20, 15);
            lblTitle.Size = new Size(350, 35);

            txtSearch = new TextBox();
            txtSearch.Location = new Point(550, 18);
            txtSearch.Size = new Size(250, 30);
            txtSearch.Font = new Font("Segoe UI", 10);
            
            txtSearch.TextChanged += txtSearch_TextChanged;

            btnAdd = CreateBtn("+ Add Book", Color.FromArgb(41, 98, 255), 820, 18);
            btnAdd.Click += btnAdd_Click;

            topBar.Controls.AddRange(new Control[] { lblTitle, txtSearch, btnAdd });

         
            dgvBooks = new DataGridView();
            dgvBooks.Location = new Point(20, 80);
            dgvBooks.Size = new Size(950, 430);
            dgvBooks.BackgroundColor = Color.White;
            dgvBooks.BorderStyle = BorderStyle.None;
            dgvBooks.RowHeadersVisible = false;
            dgvBooks.AllowUserToAddRows = false;
            dgvBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBooks.ReadOnly = true;
            dgvBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBooks.Font = new Font("Segoe UI", 9.5f);
            dgvBooks.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 32, 65);
            dgvBooks.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvBooks.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvBooks.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 255);
            dgvBooks.GridColor = Color.FromArgb(220, 225, 240);
            dgvBooks.RowTemplate.Height = 35;

            lblCount = new Label();
            lblCount.Location = new Point(20, 525);
            lblCount.Size = new Size(200, 25);
            lblCount.Font = new Font("Segoe UI", 9);
            lblCount.ForeColor = Color.Gray;

            btnEdit = CreateBtn("✏ Edit", Color.FromArgb(0, 168, 120), 700, 520);
            btnEdit.Click += btnEdit_Click;

            btnDelete = CreateBtn("🗑 Delete", Color.FromArgb(220, 50, 50), 810, 520);
            btnDelete.Click += btnDelete_Click;

            this.Controls.AddRange(new Control[] { topBar, dgvBooks, lblCount, btnEdit, btnDelete });
        }

        private Button CreateBtn(string text, Color color, int x, int y)
        {
            var btn = new Button();
            btn.Text = text;
            btn.Location = new Point(x, y);
            btn.Size = new Size(100, 34);
            btn.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btn.BackColor = color;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;
            return btn;
        }
    }
}