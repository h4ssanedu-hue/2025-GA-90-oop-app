using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    partial class AddEditMemberForm
    {
        private System.ComponentModel.IContainer components = null;
        internal TextBox txtCode, txtName, txtEmail, txtPhone, txtAddress;
        internal DateTimePicker dtpMembership, dtpExpiry;
        internal ComboBox cmbStatus;
        private Button btnSave, btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.Size = new Size(500, 540);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 10f);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            int lx = 30, cx = 180, w = 280, y = 30, rowH = 48;

            void Row(string label, Control ctrl)
            {
                var l = new Label { Text = label, Location = new Point(lx, y + 5), Size = new Size(145, 25), Font = new Font("Segoe UI", 9, FontStyle.Bold), ForeColor = Color.FromArgb(60, 70, 90) };
                ctrl.Location = new Point(cx, y); ctrl.Size = new Size(w, 32);
                this.Controls.Add(l); this.Controls.Add(ctrl); y += rowH;
            }

            txtCode = new TextBox(); Row("Member Code:", txtCode);
            txtName = new TextBox(); Row("Full Name *:", txtName);
            txtEmail = new TextBox(); Row("Email:", txtEmail);
            txtPhone = new TextBox(); Row("Phone:", txtPhone);

            txtAddress = new TextBox { Multiline = true };
            var lbA = new Label { Text = "Address:", Location = new Point(lx, y + 5), Size = new Size(145, 25), Font = new Font("Segoe UI", 9, FontStyle.Bold), ForeColor = Color.FromArgb(60, 70, 90) };
            txtAddress.Location = new Point(cx, y); txtAddress.Size = new Size(w, 58);
            this.Controls.Add(lbA); this.Controls.Add(txtAddress); y += 70;

            dtpMembership = new DateTimePicker { Value = DateTime.Today, Format = DateTimePickerFormat.Short };
            Row("Membership Date:", dtpMembership);

            dtpExpiry = new DateTimePicker { Value = DateTime.Today.AddYears(1), Format = DateTimePickerFormat.Short };
            Row("Expiry Date:", dtpExpiry);

            cmbStatus = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            cmbStatus.Items.AddRange(new object[] { "Active", "Inactive" });
            cmbStatus.SelectedIndex = 0;
            Row("Status:", cmbStatus);

            btnSave = new Button { Text = "💾  Save", Location = new Point(180, y + 8), Size = new Size(130, 38), BackColor = Color.FromArgb(0, 168, 120), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand };
            btnSave.FlatAppearance.BorderSize = 0; btnSave.Click += btnSave_Click;

            btnCancel = new Button { Text = "Cancel", Location = new Point(318, y + 8), Size = new Size(100, 38), BackColor = Color.FromArgb(220, 225, 235), FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10), Cursor = Cursors.Hand };
            btnCancel.FlatAppearance.BorderSize = 0; btnCancel.Click += btnCancel_Click;

            this.Controls.AddRange(new Control[] { btnSave, btnCancel });
            this.ClientSize = new Size(490, y + 65);
        }
    }
}