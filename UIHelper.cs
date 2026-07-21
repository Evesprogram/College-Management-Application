using System;
using System.Drawing;
using System.Windows.Forms;

namespace CollegeApp
{
    public static class UIHelper
    {
        // Modern Color Palette - High Contrast
        public static Color PrimaryColor = Color.FromArgb(28, 78, 128);    // Rich Navy
        public static Color SecondaryColor = Color.FromArgb(33, 37, 41);  // Dark Charcoal
        public static Color AccentColor = Color.FromArgb(13, 202, 240);    // Cyan
        public static Color DangerColor = Color.FromArgb(220, 53, 69);     // Crimson
        public static Color SuccessColor = Color.FromArgb(25, 135, 84);    // Forest Green
        public static Color BackgroundColor = Color.FromArgb(248, 249, 250); // Off-White
        public static Color CardColor = Color.White;

        public static void ApplyModernStyle(Form form)
        {
            form.BackColor = BackgroundColor;
            form.Font = new Font("Segoe UI", 10);
            form.ForeColor = Color.FromArgb(33, 37, 41);

            foreach (Control ctrl in form.Controls)
            {
                StyleControl(ctrl);
            }
        }

        private static void StyleControl(Control ctrl)
        {
            if (ctrl is Panel pnl)
            {
                if (pnl.Name.Contains("Header"))
                {
                    pnl.BackColor = PrimaryColor;
                    foreach (Control headerCtrl in pnl.Controls)
                    {
                        if (headerCtrl is Label lbl) lbl.ForeColor = Color.White;
                    }
                }
                else if (pnl.Name.Contains("Footer"))
                {
                    pnl.BackColor = SecondaryColor;
                }
                else
                {
                    // Regular panels as cards
                    // pnl.BackColor = CardColor; // Optional
                }

                foreach (Control child in pnl.Controls) StyleControl(child);
            }
            else if (ctrl is Button btn)
            {
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 1;
                btn.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 200);
                btn.Cursor = Cursors.Hand;
                btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                btn.Visible = true; // Force visibility
                
                if (btn.Name.Contains("Add") || btn.Name.Contains("Save"))
                {
                    btn.BackColor = SuccessColor;
                    btn.ForeColor = Color.White;
                    btn.FlatAppearance.BorderSize = 0;
                }
                else if (btn.Name.Contains("Delete"))
                {
                    btn.BackColor = DangerColor;
                    btn.ForeColor = Color.White;
                    btn.FlatAppearance.BorderSize = 0;
                }
                else if (btn.Name.Contains("Update") || btn.Name.Contains("Edit"))
                {
                    btn.BackColor = PrimaryColor;
                    btn.ForeColor = Color.White;
                    btn.FlatAppearance.BorderSize = 0;
                }
                else if (btn.Name.Contains("Print"))
                {
                    btn.BackColor = Color.FromArgb(0, 123, 255); // Bright Blue
                    btn.ForeColor = Color.White;
                    btn.FlatAppearance.BorderSize = 0;
                }
                else if (btn.Name.Contains("Export"))
                {
                    btn.BackColor = Color.FromArgb(102, 51, 153); // Rebecca Purple
                    btn.ForeColor = Color.White;
                    btn.FlatAppearance.BorderSize = 0;
                }
                else if (btn.Name.Contains("Back") || btn.Name.Contains("Clear"))
                {
                    btn.BackColor = Color.FromArgb(108, 117, 125); // Gray
                    btn.ForeColor = Color.White;
                    btn.FlatAppearance.BorderSize = 0;
                }
            }
            else if (ctrl is ComboBox cmb)
            {
                cmb.FlatStyle = FlatStyle.Flat;
                cmb.BackColor = Color.White;
                cmb.DropDownStyle = ComboBoxStyle.DropDownList;
            }
            else if (ctrl is DataGridView dgv)
            {
                ApplyGridStyle(dgv);
            }
            else if (ctrl is TextBox txt)
            {
                txt.BorderStyle = BorderStyle.FixedSingle;
            }
        }

        public static void ApplyGridStyle(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.RowHeadersVisible = false;
            dgv.AllowUserToAddRows = false;
            dgv.EnableHeadersVisualStyles = false;
            dgv.AllowUserToResizeRows = false;

            dgv.ColumnHeadersDefaultCellStyle.BackColor = PrimaryColor;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 40;

            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(230, 242, 255);
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);
            
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = Color.FromArgb(224, 224, 224);
        }
    }
}
