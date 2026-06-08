using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    partial class ReportsForm
    {
        private System.ComponentModel.IContainer components = null;
        internal DataGridView dgvReport;
        internal Label lblReportTitle, lblCount;
        private Button btnAllIssued, btnOverdue, btnPopular;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.Text = "LibraX — Reports";
            this.Size = new Size(1050, 620);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(245, 247, 252);
            this.Font = new Font("Segoe UI", 9.5f);

            var top = new Panel { Dock = DockStyle.Top, Height = 65, BackColor = Color.White };
            var lbl = new Label { Text = "📊  Reports", Font = new Font("Segoe UI", 15, FontStyle.Bold), ForeColor = Color.FromArgb(15, 32, 65), Location = new Point(20, 15), Size = new Size(250, 35) };
            top.Controls.Add(lbl);

            var btnPanel = new Panel { Location = new Point(15, 70), Size = new Size(1010, 50), BackColor = Color.FromArgb(245, 247, 252) };

            btnAllIssued = CreateRptBtn("📋  All Issued", Color.FromArgb(41, 98, 255), 0);
            btnAllIssued.Click += btnAllIssued_Click;
            btnOverdue = CreateRptBtn("⚠  Overdue Books", Color.FromArgb(220, 50, 50), 160);
            btnOverdue.Click += btnOverdue_Click;
            btnPopular = CreateRptBtn("⭐  Popular Books", Color.FromArgb(100, 60, 200), 340);
            btnPopular.Click += btnPopular_Click;

            btnPanel.Controls.AddRange(new Control[] { btnAllIssued, btnOverdue, btnPopular });

            lblReportTitle = new Label { Text = "Select a report above", Location = new Point(20, 130), Size = new Size(500, 30), Font = new Font("Segoe UI", 13, FontStyle.Bold), ForeColor = Color.FromArgb(15, 32, 65) };
            lblCount = new Label { Location = new Point(850, 130), Size = new Size(180, 30), Font = new Font("Segoe UI", 9), ForeColor = Color.Gray, TextAlign = System.Drawing.ContentAlignment.MiddleRight };

            dgvReport = new DataGridView { Location = new Point(15, 165), Size = new Size(1010, 400), BackgroundColor = Color.White, BorderStyle = BorderStyle.None, RowHeadersVisible = false, AllowUserToAddRows = false, ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, Font = new Font("Segoe UI", 9.5f), SelectionMode = DataGridViewSelectionMode.FullRowSelect };
            dgvReport.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(100, 60, 200);
            dgvReport.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvReport.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvReport.RowTemplate.Height = 35;

            this.Controls.AddRange(new Control[] { top, btnPanel, lblReportTitle, lblCount, dgvReport });
        }

        private Button CreateRptBtn(string text, Color color, int x)
        {
            var btn = new Button { Text = text, Location = new System.Drawing.Point(x, 8), Size = new System.Drawing.Size(150, 36), BackColor = color, ForeColor = System.Drawing.Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold), Cursor = Cursors.Hand };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }
    }
}