using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    partial class MembersForm
    {
        private System.ComponentModel.IContainer components = null;
        internal DataGridView dgvMembers;
        internal TextBox txtSearch;
        internal Label lblCount;
        private Button btnAdd, btnEdit, btnDelete;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.Text = "LibraX — Members";
            this.Size = new Size(1050, 630);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(245, 247, 252);
            this.Font = new Font("Segoe UI", 9.5f);

            var top = new Panel();
            top.Dock = DockStyle.Top;
            top.Height = 65;
            top.BackColor = Color.White;

            var lblTitle = new Label();
            lblTitle.Text = "👥  Member Management";
            lblTitle.Font = new Font("Segoe UI", 15, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(15, 32, 65);
            lblTitle.Location = new Point(20, 15);
            lblTitle.Size = new Size(380, 35);

            txtSearch = new TextBox();
            txtSearch.Location = new Point(530, 18);
            txtSearch.Size = new Size(260, 30);
            txtSearch.Font = new Font("Segoe UI", 10);
            txtSearch.TextChanged += txtSearch_TextChanged;

            btnAdd = MakeBtn("+ Add Member", Color.FromArgb(0, 168, 120), 805, 18, 140);
            btnAdd.Click += btnAdd_Click;

            top.Controls.Add(lblTitle);
            top.Controls.Add(txtSearch);
            top.Controls.Add(btnAdd);

            dgvMembers = new DataGridView();
            dgvMembers.Location = new Point(15, 80);
            dgvMembers.Size = new Size(1010, 435);
            dgvMembers.BackgroundColor = Color.White;
            dgvMembers.BorderStyle = BorderStyle.None;
            dgvMembers.RowHeadersVisible = false;
            dgvMembers.AllowUserToAddRows = false;
            dgvMembers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMembers.ReadOnly = true;
            dgvMembers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMembers.Font = new Font("Segoe UI", 9.5f);
            dgvMembers.RowTemplate.Height = 36;
            dgvMembers.GridColor = Color.FromArgb(220, 230, 240);
            dgvMembers.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 255, 250);

            dgvMembers.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 168, 120);
            dgvMembers.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvMembers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvMembers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvMembers.ColumnHeadersHeight = 38;

            lblCount = new Label();
            lblCount.Location = new Point(20, 528);
            lblCount.Size = new Size(250, 25);
            lblCount.Font = new Font("Segoe UI", 9);
            lblCount.ForeColor = Color.Gray;

            btnEdit = MakeBtn("✏  Edit", Color.FromArgb(41, 98, 255), 760, 523, 120);
            btnEdit.Click += btnEdit_Click;

            btnDelete = MakeBtn("🗑  Delete", Color.FromArgb(220, 50, 50), 888, 523, 120);
            btnDelete.Click += btnDelete_Click;

            this.Controls.Add(top);
            this.Controls.Add(dgvMembers);
            this.Controls.Add(lblCount);
            this.Controls.Add(btnEdit);
            this.Controls.Add(btnDelete);
        }

        private Button MakeBtn(string text, Color color, int x, int y, int width = 100)
        {
            var btn = new Button();
            btn.Text = text;
            btn.Location = new Point(x, y);
            btn.Size = new Size(width, 34);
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