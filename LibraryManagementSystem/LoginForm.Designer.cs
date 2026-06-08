namespace LibraryManagementSystem
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.Label lblAppName;
        private System.Windows.Forms.Label lblTagline;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.CheckBox chkShowPassword;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panelLeft = new System.Windows.Forms.Panel();
            this.panelRight = new System.Windows.Forms.Panel();
            this.lblAppName = new System.Windows.Forms.Label();
            this.lblTagline = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.lblError = new System.Windows.Forms.Label();
            this.chkShowPassword = new System.Windows.Forms.CheckBox();

            this.Text = "LibraX — Login";
            this.Size = new System.Drawing.Size(900, 560);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = System.Drawing.Color.White;
            this.Font = new System.Drawing.Font("Segoe UI", 9.5f);

            panelLeft.Size = new System.Drawing.Size(380, 560);
            panelLeft.Location = new System.Drawing.Point(0, 0);
            panelLeft.BackColor = System.Drawing.Color.FromArgb(15, 32, 65);

            lblAppName.Text = "📚 LibraX";
            lblAppName.Font = new System.Drawing.Font("Segoe UI", 28, System.Drawing.FontStyle.Bold);
            lblAppName.ForeColor = System.Drawing.Color.White;
            lblAppName.Location = new System.Drawing.Point(40, 160);
            lblAppName.Size = new System.Drawing.Size(300, 60);

            lblTagline.Text = "Modern Library\nManagement System";
            lblTagline.Font = new System.Drawing.Font("Segoe UI", 13);
            lblTagline.ForeColor = System.Drawing.Color.FromArgb(160, 190, 230);
            lblTagline.Location = new System.Drawing.Point(40, 235);
            lblTagline.Size = new System.Drawing.Size(300, 60);

            var lblVersion = new System.Windows.Forms.Label();
            lblVersion.Text = "Version 1.0  •  MySQL Powered";
            lblVersion.Font = new System.Drawing.Font("Segoe UI", 8);
            lblVersion.ForeColor = System.Drawing.Color.FromArgb(100, 130, 170);
            lblVersion.Location = new System.Drawing.Point(40, 495);
            lblVersion.Size = new System.Drawing.Size(300, 20);

            panelLeft.Controls.Add(lblAppName);
            panelLeft.Controls.Add(lblTagline);
            panelLeft.Controls.Add(lblVersion);

            panelRight.Size = new System.Drawing.Size(520, 560);
            panelRight.Location = new System.Drawing.Point(380, 0);
            panelRight.BackColor = System.Drawing.Color.White;

            lblWelcome.Text = "Welcome Back";
            lblWelcome.Font = new System.Drawing.Font("Segoe UI", 22, System.Drawing.FontStyle.Bold);
            lblWelcome.ForeColor = System.Drawing.Color.FromArgb(15, 32, 65);
            lblWelcome.Location = new System.Drawing.Point(60, 100);
            lblWelcome.Size = new System.Drawing.Size(380, 45);

            lblSubtitle.Text = "Sign in to your account";
            lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10);
            lblSubtitle.ForeColor = System.Drawing.Color.Gray;
            lblSubtitle.Location = new System.Drawing.Point(60, 148);
            lblSubtitle.Size = new System.Drawing.Size(300, 25);

            var lblU = new System.Windows.Forms.Label();
            lblU.Text = "USERNAME";
            lblU.Font = new System.Drawing.Font("Segoe UI", 8, System.Drawing.FontStyle.Bold);
            lblU.ForeColor = System.Drawing.Color.FromArgb(80, 80, 100);
            lblU.Location = new System.Drawing.Point(60, 210);
            lblU.Size = new System.Drawing.Size(200, 20);

            txtUsername.Location = new System.Drawing.Point(60, 232);
            txtUsername.Size = new System.Drawing.Size(380, 38);
            txtUsername.Font = new System.Drawing.Font("Segoe UI", 11);
            txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtUsername.BackColor = System.Drawing.Color.FromArgb(245, 247, 252);

            var lblP = new System.Windows.Forms.Label();
            lblP.Text = "PASSWORD";
            lblP.Font = new System.Drawing.Font("Segoe UI", 8, System.Drawing.FontStyle.Bold);
            lblP.ForeColor = System.Drawing.Color.FromArgb(80, 80, 100);
            lblP.Location = new System.Drawing.Point(60, 290);
            lblP.Size = new System.Drawing.Size(200, 20);

            txtPassword.Location = new System.Drawing.Point(60, 312);
            txtPassword.Size = new System.Drawing.Size(380, 38);
            txtPassword.Font = new System.Drawing.Font("Segoe UI", 11);
            txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtPassword.BackColor = System.Drawing.Color.FromArgb(245, 247, 252);
            txtPassword.PasswordChar = '●';
            txtPassword.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtPassword_KeyDown);

            chkShowPassword.Text = "Show Password";
            chkShowPassword.Location = new System.Drawing.Point(60, 358);
            chkShowPassword.Font = new System.Drawing.Font("Segoe UI", 9);
            chkShowPassword.ForeColor = System.Drawing.Color.Gray;
   
            btnLogin.Text = "SIGN IN  →";
            btnLogin.Location = new System.Drawing.Point(60, 400);
            btnLogin.Size = new System.Drawing.Size(380, 48);
            btnLogin.Font = new System.Drawing.Font("Segoe UI", 11, System.Drawing.FontStyle.Bold);
            btnLogin.BackColor = System.Drawing.Color.FromArgb(15, 32, 65);
            btnLogin.ForeColor = System.Drawing.Color.White;
            btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            btnLogin.Click += new System.EventHandler(this.btnLogin_Click);

            lblError.Text = "";
            lblError.Location = new System.Drawing.Point(60, 460);
            lblError.Size = new System.Drawing.Size(380, 25);
            lblError.Font = new System.Drawing.Font("Segoe UI", 9);
            lblError.ForeColor = System.Drawing.Color.FromArgb(200, 50, 50);
            lblError.Visible = false;

            panelRight.Controls.Add(lblWelcome);
            panelRight.Controls.Add(lblSubtitle);
            panelRight.Controls.Add(lblU);
            panelRight.Controls.Add(txtUsername);
            panelRight.Controls.Add(lblP);
            panelRight.Controls.Add(txtPassword);
            panelRight.Controls.Add(chkShowPassword);
            panelRight.Controls.Add(btnLogin);
            panelRight.Controls.Add(lblError);

            this.Controls.Add(panelLeft);
            this.Controls.Add(panelRight);
        }
    }
}