// FILE: StatCard.cs
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    public class StatCard : Panel
    {
        private Label lblTitle, lblValue, lblIcon;

        public StatCard(string title, string value, Color accent, string icon)
        {
            this.Size = new Size(195, 130);
            this.BackColor = Color.White;
            this.Padding = new Padding(15);

            // Left accent bar
            var accent_bar = new Panel();
            accent_bar.Size = new Size(5, 130);
            accent_bar.Location = new Point(0, 0);
            accent_bar.BackColor = accent;
            this.Controls.Add(accent_bar);

            lblIcon = new Label();
            lblIcon.Text = icon;
            lblIcon.Font = new Font("Segoe UI Emoji", 22);
            lblIcon.Location = new Point(130, 20);
            lblIcon.Size = new Size(50, 45);

            lblValue = new Label();
            lblValue.Text = value;
            lblValue.Font = new Font("Segoe UI", 26, FontStyle.Bold);
            lblValue.ForeColor = Color.FromArgb(15, 32, 65);
            lblValue.Location = new Point(15, 25);
            lblValue.Size = new Size(120, 50);

            lblTitle = new Label();
            lblTitle.Text = title;
            lblTitle.Font = new Font("Segoe UI", 9);
            lblTitle.ForeColor = Color.Gray;
            lblTitle.Location = new Point(15, 85);
            lblTitle.Size = new Size(170, 25);

            this.Controls.AddRange(new Control[] { lblIcon, lblValue, lblTitle });
        }

        public void SetValue(int val) => lblValue.Text = val.ToString();
    }
}