// FILE: AddEditBookForm.Designer.cs
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    partial class AddEditBookForm
    {
        private System.ComponentModel.IContainer components = null;
        internal TextBox txtISBN, txtTitle, txtAuthor, txtPublisher, txtShelf;
        internal ComboBox cmbCategory;
        internal NumericUpDown numTotal, numAvailable;
        private Button btnSave, btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.Size = new Size(520, 520);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 10f);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            int lx = 30, tx = 180, w = 290, rowH = 45;
            int y = 30;

            void AddRow(string label, Control ctrl)
            {
                var lbl = new Label { Text = label, Location = new Point(lx, y + 5), Size = new Size(140, 25), Font = new Font("Segoe UI", 9, FontStyle.Bold), ForeColor = Color.FromArgb(60, 70, 90) };
                ctrl.Location = new Point(tx, y);
                ctrl.Size = new Size(w, 32);
                this.Controls.Add(lbl);
                this.Controls.Add(ctrl);
                y += rowH;
            }

            txtISBN = new TextBox(); AddRow("ISBN:", txtISBN);
            txtTitle = new TextBox(); AddRow("Title *:", txtTitle);
            txtAuthor = new TextBox(); AddRow("Author:", txtAuthor);
            txtPublisher = new TextBox(); AddRow("Publisher:", txtPublisher);

            cmbCategory = new ComboBox();
            cmbCategory.Items.AddRange(new object[] { "Technology", "Fiction", "Science", "History", "Mathematics", "Arts", "Other" });
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            AddRow("Category:", cmbCategory);

            numTotal = new NumericUpDown { Minimum = 0, Maximum = 9999, Value = 1 };
            AddRow("Total Copies:", numTotal);

            numAvailable = new NumericUpDown { Minimum = 0, Maximum = 9999, Value = 1 };
            AddRow("Available:", numAvailable);

            txtShelf = new TextBox(); AddRow("Shelf Location:", txtShelf);

            btnSave = new Button { Text = "💾  Save", Location = new Point(180, y + 10), Size = new Size(130, 38) };
            btnSave.BackColor = Color.FromArgb(41, 98, 255);
            btnSave.ForeColor = Color.White;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnSave.Cursor = Cursors.Hand;
            btnSave.Click += btnSave_Click;

            btnCancel = new Button { Text = "Cancel", Location = new Point(320, y + 10), Size = new Size(100, 38) };
            btnCancel.BackColor = Color.FromArgb(220, 225, 235);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Font = new Font("Segoe UI", 10);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Click += btnCancel_Click;

            this.Controls.AddRange(new Control[] { btnSave, btnCancel });
            this.ClientSize = new Size(490, y + 70);
        }
    }
}