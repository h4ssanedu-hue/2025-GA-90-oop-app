using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    partial class DashboardForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel panelSidebar, panelMain, panelTopBar;
        internal Label lblUser;
        private Button btnBooks, btnMembers, btnIssue, btnReturn, btnReports, btnLogout, btnRefresh;
        internal StatCard cardTotalBooks, cardMembers, cardIssued, cardOverdue;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.Text = "LibraX — Dashboard";
            this.Size = new Size(1200, 720);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 247, 252);
            this.Font = new Font("Segoe UI", 9.5f);
            this.MinimumSize = new Size(1100, 680);

            panelSidebar = new Panel();
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Width = 230;
            panelSidebar.BackColor = Color.FromArgb(15, 32, 65);

            var lblLogo = new Label();
            lblLogo.Text = "LibraX";
            lblLogo.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblLogo.ForeColor = Color.White;
            lblLogo.Location = new Point(20, 28);
            lblLogo.Size = new Size(190, 42);

            var divLine = new Panel();
            divLine.Size = new Size(190, 2);
            divLine.Location = new Point(20, 78);
            divLine.BackColor = Color.FromArgb(50, 80, 130);

            var lblMenu = new Label();
            lblMenu.Text = "NAVIGATION";
            lblMenu.Font = new Font("Segoe UI", 7.5f, FontStyle.Bold);
            lblMenu.ForeColor = Color.FromArgb(100, 130, 170);
            lblMenu.Location = new Point(20, 95);
            lblMenu.Size = new Size(190, 20);

         
            btnBooks = new Button();
            btnBooks.Text = "Manage Books";
            btnBooks.Location = new Point(15, 125);
            btnBooks.Size = new Size(200, 42);
            btnBooks.Font = new Font("Segoe UI", 10);
            btnBooks.ForeColor = Color.FromArgb(180, 200, 230);
            btnBooks.BackColor = Color.Transparent;
            btnBooks.FlatStyle = FlatStyle.Flat;
            btnBooks.FlatAppearance.BorderSize = 0;
            btnBooks.TextAlign = ContentAlignment.MiddleLeft;
            btnBooks.Cursor = Cursors.Hand;
            btnBooks.Click += btnBooks_Click;

            btnMembers = new Button();
            btnMembers.Text = "Members";
            btnMembers.Location = new Point(15, 172);
            btnMembers.Size = new Size(200, 42);
            btnMembers.Font = new Font("Segoe UI", 10);
            btnMembers.ForeColor = Color.FromArgb(180, 200, 230);
            btnMembers.BackColor = Color.Transparent;
            btnMembers.FlatStyle = FlatStyle.Flat;
            btnMembers.FlatAppearance.BorderSize = 0;
            btnMembers.TextAlign = ContentAlignment.MiddleLeft;
            btnMembers.Cursor = Cursors.Hand;
            btnMembers.Click += btnMembers_Click;

            btnIssue = new Button();
            btnIssue.Text = "Issue Book";
            btnIssue.Location = new Point(15, 219);
            btnIssue.Size = new Size(200, 42);
            btnIssue.Font = new Font("Segoe UI", 10);
            btnIssue.ForeColor = Color.FromArgb(180, 200, 230);
            btnIssue.BackColor = Color.Transparent;
            btnIssue.FlatStyle = FlatStyle.Flat;
            btnIssue.FlatAppearance.BorderSize = 0;
            btnIssue.TextAlign = ContentAlignment.MiddleLeft;
            btnIssue.Cursor = Cursors.Hand;
            btnIssue.Click += btnIssue_Click;

            btnReturn = new Button();
            btnReturn.Text = "Return Book";
            btnReturn.Location = new Point(15, 266);
            btnReturn.Size = new Size(200, 42);
            btnReturn.Font = new Font("Segoe UI", 10);
            btnReturn.ForeColor = Color.FromArgb(180, 200, 230);
            btnReturn.BackColor = Color.Transparent;
            btnReturn.FlatStyle = FlatStyle.Flat;
            btnReturn.FlatAppearance.BorderSize = 0;
            btnReturn.TextAlign = ContentAlignment.MiddleLeft;
            btnReturn.Cursor = Cursors.Hand;
            btnReturn.Click += btnReturn_Click;

            btnReports = new Button();
            btnReports.Text = "Reports";
            btnReports.Location = new Point(15, 313);
            btnReports.Size = new Size(200, 42);
            btnReports.Font = new Font("Segoe UI", 10);
            btnReports.ForeColor = Color.FromArgb(180, 200, 230);
            btnReports.BackColor = Color.Transparent;
            btnReports.FlatStyle = FlatStyle.Flat;
            btnReports.FlatAppearance.BorderSize = 0;
            btnReports.TextAlign = ContentAlignment.MiddleLeft;
            btnReports.Cursor = Cursors.Hand;
            btnReports.Click += btnReports_Click;

            btnLogout = new Button();
            btnLogout.Text = "Logout";
            btnLogout.Location = new Point(15, 630);
            btnLogout.Size = new Size(200, 42);
            btnLogout.Font = new Font("Segoe UI", 10);
            btnLogout.ForeColor = Color.FromArgb(255, 100, 100);
            btnLogout.BackColor = Color.FromArgb(30, 50, 90);
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.Click += btnLogout_Click;

            panelSidebar.Controls.AddRange(new Control[] {
                lblLogo, divLine, lblMenu,
                btnBooks, btnMembers, btnIssue, btnReturn, btnReports, btnLogout
            });

            panelTopBar = new Panel();
            panelTopBar.Dock = DockStyle.Top;
            panelTopBar.Height = 65;
            panelTopBar.BackColor = Color.White;

            var lblTitle = new Label();
            lblTitle.Text = "Dashboard Overview";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(15, 32, 65);
            lblTitle.Location = new Point(28, 16);
            lblTitle.Size = new Size(350, 35);

            lblUser = new Label();
            lblUser.Font = new Font("Segoe UI", 9);
            lblUser.ForeColor = Color.FromArgb(80, 80, 100);
            lblUser.Location = new Point(580, 22);
            lblUser.Size = new Size(460, 25);
            lblUser.TextAlign = ContentAlignment.MiddleRight;

            btnRefresh = new Button();
            btnRefresh.Text = "Refresh";
            btnRefresh.Location = new Point(490, 17);
            btnRefresh.Size = new Size(85, 32);
            btnRefresh.Font = new Font("Segoe UI", 9);
            btnRefresh.BackColor = Color.FromArgb(240, 244, 255);
            btnRefresh.ForeColor = Color.FromArgb(15, 32, 65);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(200, 210, 230);
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.Click += btnRefresh_Click;

            panelTopBar.Controls.AddRange(new Control[] { lblTitle, lblUser, btnRefresh });

            panelMain = new Panel();
            panelMain.Dock = DockStyle.Fill;
            panelMain.BackColor = Color.FromArgb(245, 247, 252);

            var lblStats = new Label();
            lblStats.Text = "Key Statistics";
            lblStats.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            lblStats.ForeColor = Color.FromArgb(30, 40, 70);
            lblStats.Location = new Point(28, 80);
            lblStats.Size = new Size(250, 28);

            cardTotalBooks = new StatCard("Total Books", "0", Color.FromArgb(41, 98, 255), "");
            cardTotalBooks.Location = new Point(28, 115);

            cardMembers = new StatCard("Active Members", "0", Color.FromArgb(0, 168, 120), "");
            cardMembers.Location = new Point(242, 115);

            cardIssued = new StatCard("Books Issued", "0", Color.FromArgb(255, 140, 0), "");
            cardIssued.Location = new Point(456, 115);

            cardOverdue = new StatCard("Overdue Books", "0", Color.FromArgb(220, 50, 50), "");
            cardOverdue.Location = new Point(670, 115);

            var lblQuick = new Label();
            lblQuick.Text = "Quick Actions";
            lblQuick.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            lblQuick.ForeColor = Color.FromArgb(30, 40, 70);
            lblQuick.Location = new Point(28, 270);
            lblQuick.Size = new Size(250, 28);

            var qBooks = new Button();
            qBooks.Text = "Manage Books";
            qBooks.Location = new Point(28, 308);
            qBooks.Size = new Size(160, 90);
            qBooks.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            qBooks.ForeColor = Color.White;
            qBooks.BackColor = Color.FromArgb(41, 98, 255);
            qBooks.FlatStyle = FlatStyle.Flat;
            qBooks.FlatAppearance.BorderSize = 0;
            qBooks.Cursor = Cursors.Hand;
            qBooks.Click += btnBooks_Click;

            var qMembers = new Button();
            qMembers.Text = "Members";
            qMembers.Location = new Point(200, 308);
            qMembers.Size = new Size(160, 90);
            qMembers.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            qMembers.ForeColor = Color.White;
            qMembers.BackColor = Color.FromArgb(0, 168, 120);
            qMembers.FlatStyle = FlatStyle.Flat;
            qMembers.FlatAppearance.BorderSize = 0;
            qMembers.Cursor = Cursors.Hand;
            qMembers.Click += btnMembers_Click;

            var qIssue = new Button();
            qIssue.Text = "Issue Book";
            qIssue.Location = new Point(372, 308);
            qIssue.Size = new Size(160, 90);
            qIssue.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            qIssue.ForeColor = Color.White;
            qIssue.BackColor = Color.FromArgb(255, 140, 0);
            qIssue.FlatStyle = FlatStyle.Flat;
            qIssue.FlatAppearance.BorderSize = 0;
            qIssue.Cursor = Cursors.Hand;
            qIssue.Click += btnIssue_Click;

            var qReturn = new Button();
            qReturn.Text = "Return Book";
            qReturn.Location = new Point(544, 308);
            qReturn.Size = new Size(160, 90);
            qReturn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            qReturn.ForeColor = Color.White;
            qReturn.BackColor = Color.FromArgb(220, 50, 50);
            qReturn.FlatStyle = FlatStyle.Flat;
            qReturn.FlatAppearance.BorderSize = 0;
            qReturn.Cursor = Cursors.Hand;
            qReturn.Click += btnReturn_Click;

            var qReports = new Button();
            qReports.Text = "Reports";
            qReports.Location = new Point(716, 308);
            qReports.Size = new Size(160, 90);
            qReports.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            qReports.ForeColor = Color.White;
            qReports.BackColor = Color.FromArgb(100, 60, 200);
            qReports.FlatStyle = FlatStyle.Flat;
            qReports.FlatAppearance.BorderSize = 0;
            qReports.Cursor = Cursors.Hand;
            qReports.Click += btnReports_Click;

            panelMain.Controls.AddRange(new Control[] {
                lblStats,
                cardTotalBooks, cardMembers, cardIssued, cardOverdue,
                lblQuick,
                qBooks, qMembers, qIssue, qReturn, qReports
            });

            this.Controls.Add(panelMain);
            this.Controls.Add(panelTopBar);
            this.Controls.Add(panelSidebar);
        }
    }
}