using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    partial class ReturnBookForm
    {
        private System.ComponentModel.IContainer components = null;
        internal DataGridView dgvIssued;
        private Button btnReturn;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.Text = "Return Book";
            this.Size = new Size(900, 560);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(245, 247, 252);
            this.Font = new Font("Segoe UI", 9.5f);

            var header = new Panel { Dock = DockStyle.Top, Height = 55, BackColor = Color.FromArgb(220, 50, 50) };
            var lblH = new Label { Text = "↩  Return Book", Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = Color.White, Location = new Point(20, 12), Size = new Size(300, 30) };
            header.Controls.Add(lblH);

            var lblNote = new Label { Text = "Fine: Rs. 5/day after due date", Location = new Point(20, 65), Size = new Size(400, 20), Font = new Font("Segoe UI", 9, FontStyle.Italic), ForeColor = Color.FromArgb(150, 60, 60) };

            dgvIssued = new DataGridView();
            dgvIssued.Location = new Point(15, 90);
            dgvIssued.Size = new Size(860, 370);
            dgvIssued.BackgroundColor = Color.White;
            dgvIssued.BorderStyle = BorderStyle.None;
            dgvIssued.RowHeadersVisible = false;
            dgvIssued.AllowUserToAddRows = false;
            dgvIssued.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvIssued.ReadOnly = true;
            dgvIssued.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvIssued.Font = new Font("Segoe UI", 9.5f);
            dgvIssued.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(220, 50, 50);
            dgvIssued.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvIssued.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvIssued.RowTemplate.Height = 35;

            btnReturn = new Button { Text = "↩  Return Selected Book", Location = new Point(630, 475), Size = new Size(200, 40) };
            btnReturn.BackColor = Color.FromArgb(220, 50, 50);
            btnReturn.ForeColor = Color.White;
            btnReturn.FlatStyle = FlatStyle.Flat;
            btnReturn.FlatAppearance.BorderSize = 0;
            btnReturn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnReturn.Cursor = Cursors.Hand;
            btnReturn.Click += btnReturn_Click;

            this.Controls.AddRange(new Control[] { header, lblNote, dgvIssued, btnReturn });
        }
    }
}