using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    partial class IssueBookForm
    {
        private System.ComponentModel.IContainer components = null;
        internal ComboBox cmbBook, cmbMember;
        internal DateTimePicker dtpIssue, dtpDue;
        private Button btnIssue, btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.Text = "Issue Book";
            this.Size = new Size(480, 380);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 10f);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            var header = new Panel { Dock = DockStyle.Top, Height = 55, BackColor = Color.FromArgb(255, 140, 0) };
            var lblH = new Label { Text = "➕  Issue Book", Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = Color.White, Location = new Point(20, 12), Size = new Size(300, 30) };
            header.Controls.Add(lblH);

            int lx = 30, cx = 180, w = 250, y = 80, rowH = 50;

            void AddRow(string label, Control ctrl)
            {
                var lbl = new Label { Text = label, Location = new Point(lx, y + 5), Size = new Size(145, 25), Font = new Font("Segoe UI", 9, FontStyle.Bold), ForeColor = Color.FromArgb(60, 70, 90) };
                ctrl.Location = new Point(cx, y);
                ctrl.Size = new Size(w, 32);
                this.Controls.Add(lbl);
                this.Controls.Add(ctrl);
                y += rowH;
            }

            cmbBook = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            AddRow("Select Book:", cmbBook);

            cmbMember = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            AddRow("Select Member:", cmbMember);

            dtpIssue = new DateTimePicker { Value = DateTime.Today, Format = DateTimePickerFormat.Short };
            AddRow("Issue Date:", dtpIssue);

            dtpDue = new DateTimePicker { Value = DateTime.Today.AddDays(14), Format = DateTimePickerFormat.Short };
            AddRow("Due Date:", dtpDue);

            btnIssue = new Button { Text = "✅  Issue Book", Location = new Point(180, y + 10), Size = new Size(140, 40) };
            btnIssue.BackColor = Color.FromArgb(255, 140, 0);
            btnIssue.ForeColor = Color.White;
            btnIssue.FlatStyle = FlatStyle.Flat;
            btnIssue.FlatAppearance.BorderSize = 0;
            btnIssue.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnIssue.Cursor = Cursors.Hand;
            btnIssue.Click += btnIssue_Click;

            btnCancel = new Button { Text = "Cancel", Location = new Point(328, y + 10), Size = new Size(100, 40) };
            btnCancel.BackColor = Color.FromArgb(220, 225, 235);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Click += btnCancel_Click;

            this.Controls.AddRange(new Control[] { header, btnIssue, btnCancel });
            this.ClientSize = new Size(460, y + 70);
        }
    }
}