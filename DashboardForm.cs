using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace CollegeApp
{
    public partial class DashboardForm : Form
    {
        public DashboardForm()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            SetupDashboard();
            ApplyRoleBasedAccess();
        }

        private void SetupDashboard()
        {
            this.Text = "College Management System - Dashboard";
            this.WindowState = FormWindowState.Maximized;

            // Ensure global styles first
            UIHelper.ApplyModernStyle(this);

            // Header styling
            lblTitle.Text = "🏫 College Management System";
            lblTitle.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold, GraphicsUnit.Point);
            lblTitle.ForeColor = Color.White;

            lblFooter.Text = $"Logged in as: {CurrentUser.FullName ?? "User"} ({CurrentUser.Role ?? "Guest"}) | © 2026 College App";
            lblFooter.ForeColor = Color.FromArgb(100, 100, 100);

            // Wire clicks for existing and new panels
            WirePanelClicks(pnlStudents, pnlStudents_Click);
            WirePanelClicks(pnlCourse, pnlCourse_Click);
            WirePanelClicks(pnlModule, pnlModule_Click);
            WirePanelClicks(pnlLecturer, pnlLecturer_Click);
            WirePanelClicks(pnlDepartment, pnlDepartment_Click);
            WirePanelClicks(pnlEnrollment, pnlEnrollment_Click);
            WirePanelClicks(pnlGrades, pnlGrades_Click);
            WirePanelClicks(pnlAttendance, pnlAttendance_Click);
            WirePanelClicks(pnlTimetable, pnlTimetable_Click);
            WirePanelClicks(pnlFinance, pnlFinance_Click);
            WirePanelClicks(pnlBookLoan, pnlBookLoan_Click);
            WirePanelClicks(pnlRoles, pnlRoles_Click);
            WirePanelClicks(pnlUsers, pnlUsers_Click);

            // Add per-panel accents
            ApplySimpleAccents();
        }

        private void ApplySimpleAccents()
        {
            var accents = new Color[]
            {
                Color.FromArgb(0, 123, 255),   // Students
                Color.FromArgb(23, 162, 184),  // Courses
                Color.FromArgb(255, 159, 67),  // Modules
                Color.FromArgb(102, 16, 242),  // Lecturers
                Color.FromArgb(40, 167, 69),   // Departments
                Color.FromArgb(220, 53, 69),   // Enrollment
                Color.FromArgb(108, 117, 125), // Grades
                Color.FromArgb(253, 126, 20),  // Attendance
                Color.FromArgb(32, 201, 151),  // Timetable
                Color.FromArgb(111, 66, 193),  // Finance
                Color.FromArgb(232, 62, 140),  // Book Loan
                Color.FromArgb(0, 123, 255),   // Roles
                Color.FromArgb(23, 162, 184)   // Users
            };

            Panel?[] panels = new Panel?[] { 
                pnlStudents, pnlCourse, pnlModule, pnlLecturer, pnlDepartment,
                pnlEnrollment, pnlGrades, pnlAttendance, pnlTimetable, pnlFinance,
                pnlBookLoan, pnlRoles, pnlUsers 
            };

            for (int i = 0; i < panels.Length; i++)
            {
                var pnl = panels[i];
                if (pnl == null) continue;

                var existing = pnl.Controls.Cast<Control>().FirstOrDefault(c => c.Name == "accentStrip");
                if (existing != null) pnl.Controls.Remove(existing);

                var strip = new Panel
                {
                    Name = "accentStrip",
                    Width = 8,
                    Dock = DockStyle.Left,
                    BackColor = accents[i]
                };
                pnl.Controls.Add(strip);
                pnl.Controls.SetChildIndex(strip, 0);

                pnl.BackColor = Color.White;
                foreach (Control c in pnl.Controls)
                {
                    if (c is Label lbl && lbl.Name.Contains("Title"))
                    {
                        lbl.ForeColor = accents[i];
                        lbl.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
                        int desiredX = strip.Width + 14;
                        if (lbl.Left < desiredX) lbl.Left = desiredX;
                    }

                    if (c is Label desc && desc.Name.Contains("Desc"))
                    {
                        desc.ForeColor = Color.Gray;
                        int desiredX = strip.Width + 14;
                        if (desc.Left < desiredX) desc.Left = desiredX;
                    }
                }

                // Add card hover effect
                pnl.MouseEnter += (s, e) => { if (pnl.Enabled) pnl.BackColor = Color.FromArgb(250, 250, 250); };
                pnl.MouseLeave += (s, e) => { if (pnl.Enabled) pnl.BackColor = Color.White; };
            }
        }

        private void WirePanelClicks(Panel? pnl, EventHandler handler)
        {
            if (pnl == null) return;
            pnl.Click += handler;
            foreach (Control c in pnl.Controls)
            {
                c.Click += handler;
                c.Cursor = Cursors.Hand;
            }
        }

        private void ApplyRoleBasedAccess()
        {
            string role = CurrentUser.Role ?? "Guest";
            if (role == "Lecturer")
            {
                EnablePanel(pnlCourse, false);
                EnablePanel(pnlDepartment, false);
                EnablePanel(pnlFinance, false);
                EnablePanel(pnlRoles, false);
                EnablePanel(pnlUsers, false);
            }
            else if (role == "Student")
            {
                EnablePanel(pnlLecturer, false);
                EnablePanel(pnlDepartment, false);
                EnablePanel(pnlFinance, false);
                EnablePanel(pnlRoles, false);
                EnablePanel(pnlUsers, false);
            }
        }

        private void EnablePanel(Panel? pnl, bool enabled)
        {
            if (pnl == null) return;
            pnl.Enabled = enabled;
            pnl.BackColor = enabled ? Color.White : Color.FromArgb(233, 236, 239);
            foreach (Control c in pnl.Controls)
            {
                if (c is Label lbl && lbl.Name.Contains("Desc"))
                {
                    lbl.ForeColor = enabled ? Color.Gray : Color.Silver;
                }
            }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            base.OnPaintBackground(e);
            // Draw a professional gradient background
            using (LinearGradientBrush brush = new LinearGradientBrush(this.ClientRectangle, 
                Color.FromArgb(240, 244, 248), Color.FromArgb(210, 225, 240), 45F))
            {
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }
        }

        // ==================== PANEL CLICKS ====================
        private void pnlStudents_Click(object? sender, EventArgs e) { new StudentForm().ShowDialog(); }
        private void pnlCourse_Click(object? sender, EventArgs e) { new CourseForm().ShowDialog(); }
        private void pnlModule_Click(object? sender, EventArgs e) { new ModuleForm().ShowDialog(); }
        private void pnlLecturer_Click(object? sender, EventArgs e) { new LecturerForm().ShowDialog(); }
        private void pnlDepartment_Click(object? sender, EventArgs e) { new DepartmentForm().ShowDialog(); }
        private void pnlEnrollment_Click(object? sender, EventArgs e) { new EnrollmentForm().ShowDialog(); }
        private void pnlGrades_Click(object? sender, EventArgs e) { new GradesForm().ShowDialog(); }
        private void pnlAttendance_Click(object? sender, EventArgs e) { new AttendanceForm().ShowDialog(); }
        private void pnlTimetable_Click(object? sender, EventArgs e) { new TimetableForm().ShowDialog(); }
        private void pnlFinance_Click(object? sender, EventArgs e) { new FinanceForm().ShowDialog(); }
        private void pnlBookLoan_Click(object? sender, EventArgs e) { new BookLoanForm().ShowDialog(); }
        private void pnlRoles_Click(object? sender, EventArgs e) { new RolesForm().ShowDialog(); }
        private void pnlUsers_Click(object? sender, EventArgs e) { new UsersForm().ShowDialog(); }

        private void btnLogout_Click(object? sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to logout?", "Confirm Logout",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                CurrentUser.UserID = 0;
                CurrentUser.Username = "";
                CurrentUser.FullName = "";
                CurrentUser.Role = "";

                this.Hide();
                new LoginForm().Show();
                this.Close();
            }
        }
    }
}
