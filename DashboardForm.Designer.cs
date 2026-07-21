namespace CollegeApp
{
    partial class DashboardForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            lblTitle = new Label();
            btnLogout = new Button();
            pnlStudents = new Panel();
            lblStudentsIcon = new Label();
            lblStudentsTitle = new Label();
            lblStudentsDesc = new Label();
            pnlCourse = new Panel();
            lblCourseIcon = new Label();
            lblCourseTitle = new Label();
            lblCourseDesc = new Label();
            pnlModule = new Panel();
            lblModuleIcon = new Label();
            lblModuleTitle = new Label();
            lblModuleDesc = new Label();
            pnlLecturer = new Panel();
            lblLecturerIcon = new Label();
            lblLecturerTitle = new Label();
            lblLecturerDesc = new Label();
            pnlDepartment = new Panel();
            lblDepartmentIcon = new Label();
            lblDepartmentTitle = new Label();
            lblDepartmentDesc = new Label();
            pnlEnrollment = new Panel();
            lblEnrollmentIcon = new Label();
            lblEnrollmentTitle = new Label();
            lblEnrollmentDesc = new Label();
            pnlGrades = new Panel();
            lblGradesIcon = new Label();
            lblGradesTitle = new Label();
            lblGradesDesc = new Label();
            pnlAttendance = new Panel();
            lblAttendanceIcon = new Label();
            lblAttendanceTitle = new Label();
            lblAttendanceDesc = new Label();
            pnlTimetable = new Panel();
            lblTimetableIcon = new Label();
            lblTimetableTitle = new Label();
            lblTimetableDesc = new Label();
            pnlFinance = new Panel();
            lblFinanceIcon = new Label();
            lblFinanceTitle = new Label();
            lblFinanceDesc = new Label();
            pnlBookLoan = new Panel();
            lblBookLoanIcon = new Label();
            lblBookLoanTitle = new Label();
            lblBookLoanDesc = new Label();
            pnlRoles = new Panel();
            lblRolesIcon = new Label();
            lblRolesTitle = new Label();
            lblRolesDesc = new Label();
            pnlUsers = new Panel();
            lblUsersIcon = new Label();
            lblUsersTitle = new Label();
            lblUsersDesc = new Label();
            pnlFooter = new Panel();
            lblFooter = new Label();
            pnlHeader.SuspendLayout();
            pnlStudents.SuspendLayout();
            pnlCourse.SuspendLayout();
            pnlModule.SuspendLayout();
            pnlLecturer.SuspendLayout();
            pnlDepartment.SuspendLayout();
            pnlEnrollment.SuspendLayout();
            pnlGrades.SuspendLayout();
            pnlAttendance.SuspendLayout();
            pnlTimetable.SuspendLayout();
            pnlFinance.SuspendLayout();
            pnlBookLoan.SuspendLayout();
            pnlRoles.SuspendLayout();
            pnlUsers.SuspendLayout();
            pnlFooter.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(0, 122, 204);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(btnLogout);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1400, 85);
            pnlHeader.TabIndex = 6;
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(30, 25);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(596, 50);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "🏫 College Management System";
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(220, 53, 69);
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(1250, 25);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(130, 40);
            btnLogout.TabIndex = 1;
            btnLogout.Text = "🚪 Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // pnlStudents
            // 
            pnlStudents.BackColor = Color.White;
            pnlStudents.BorderStyle = BorderStyle.FixedSingle;
            pnlStudents.Controls.Add(lblStudentsIcon);
            pnlStudents.Controls.Add(lblStudentsTitle);
            pnlStudents.Controls.Add(lblStudentsDesc);
            pnlStudents.Cursor = Cursors.Hand;
            pnlStudents.Location = new Point(60, 110);
            pnlStudents.Name = "pnlStudents";
            pnlStudents.Size = new Size(300, 160);
            pnlStudents.TabIndex = 1;
            pnlStudents.Click += pnlStudents_Click;
            // 
            // lblStudentsIcon
            // 
            lblStudentsIcon.Font = new Font("Segoe UI", 32F);
            lblStudentsIcon.Location = new Point(3, 35);
            lblStudentsIcon.Name = "lblStudentsIcon";
            lblStudentsIcon.Size = new Size(100, 73);
            lblStudentsIcon.TabIndex = 0;
            lblStudentsIcon.Text = "🎓";
            // 
            // lblStudentsTitle
            // 
            lblStudentsTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblStudentsTitle.Location = new Point(110, 40);
            lblStudentsTitle.Name = "lblStudentsTitle";
            lblStudentsTitle.Size = new Size(132, 37);
            lblStudentsTitle.TabIndex = 1;
            lblStudentsTitle.Text = "Students";
            // 
            // lblStudentsDesc
            // 
            lblStudentsDesc.Font = new Font("Segoe UI", 10.5F);
            lblStudentsDesc.ForeColor = Color.Gray;
            lblStudentsDesc.Location = new Point(110, 80);
            lblStudentsDesc.Name = "lblStudentsDesc";
            lblStudentsDesc.Size = new Size(158, 36);
            lblStudentsDesc.TabIndex = 2;
            lblStudentsDesc.Text = "Manage Students";
            // 
            // pnlCourse
            // 
            pnlCourse.BackColor = Color.White;
            pnlCourse.BorderStyle = BorderStyle.FixedSingle;
            pnlCourse.Controls.Add(lblCourseIcon);
            pnlCourse.Controls.Add(lblCourseTitle);
            pnlCourse.Controls.Add(lblCourseDesc);
            pnlCourse.Cursor = Cursors.Hand;
            pnlCourse.Location = new Point(380, 110);
            pnlCourse.Name = "pnlCourse";
            pnlCourse.Size = new Size(300, 160);
            pnlCourse.TabIndex = 2;
            pnlCourse.Click += pnlCourse_Click;
            // 
            // lblCourseIcon
            // 
            lblCourseIcon.Font = new Font("Segoe UI", 32F);
            lblCourseIcon.Location = new Point(3, 35);
            lblCourseIcon.Name = "lblCourseIcon";
            lblCourseIcon.Size = new Size(100, 73);
            lblCourseIcon.TabIndex = 0;
            lblCourseIcon.Text = "📚";
            // 
            // lblCourseTitle
            // 
            lblCourseTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblCourseTitle.Location = new Point(110, 40);
            lblCourseTitle.Name = "lblCourseTitle";
            lblCourseTitle.Size = new Size(117, 37);
            lblCourseTitle.TabIndex = 1;
            lblCourseTitle.Text = "Courses";
            // 
            // lblCourseDesc
            // 
            lblCourseDesc.Font = new Font("Segoe UI", 10.5F);
            lblCourseDesc.ForeColor = Color.Gray;
            lblCourseDesc.Location = new Point(110, 80);
            lblCourseDesc.Name = "lblCourseDesc";
            lblCourseDesc.Size = new Size(151, 36);
            lblCourseDesc.TabIndex = 2;
            lblCourseDesc.Text = "Manage Courses";
            // 
            // pnlModule
            // 
            pnlModule.BackColor = Color.White;
            pnlModule.BorderStyle = BorderStyle.FixedSingle;
            pnlModule.Controls.Add(lblModuleIcon);
            pnlModule.Controls.Add(lblModuleTitle);
            pnlModule.Controls.Add(lblModuleDesc);
            pnlModule.Cursor = Cursors.Hand;
            pnlModule.Location = new Point(700, 110);
            pnlModule.Name = "pnlModule";
            pnlModule.Size = new Size(300, 160);
            pnlModule.TabIndex = 3;
            pnlModule.Click += pnlModule_Click;
            // 
            // lblModuleIcon
            // 
            lblModuleIcon.Font = new Font("Segoe UI", 32F);
            lblModuleIcon.Location = new Point(3, 35);
            lblModuleIcon.Name = "lblModuleIcon";
            lblModuleIcon.Size = new Size(100, 73);
            lblModuleIcon.TabIndex = 0;
            lblModuleIcon.Text = "📖";
            // 
            // lblModuleTitle
            // 
            lblModuleTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblModuleTitle.Location = new Point(110, 40);
            lblModuleTitle.Name = "lblModuleTitle";
            lblModuleTitle.Size = new Size(140, 37);
            lblModuleTitle.TabIndex = 1;
            lblModuleTitle.Text = "Modules";
            // 
            // lblModuleDesc
            // 
            lblModuleDesc.Font = new Font("Segoe UI", 10.5F);
            lblModuleDesc.ForeColor = Color.Gray;
            lblModuleDesc.Location = new Point(110, 80);
            lblModuleDesc.Name = "lblModuleDesc";
            lblModuleDesc.Size = new Size(162, 36);
            lblModuleDesc.TabIndex = 2;
            lblModuleDesc.Text = "Manage Modules";
            // 
            // pnlLecturer
            // 
            pnlLecturer.BackColor = Color.White;
            pnlLecturer.BorderStyle = BorderStyle.FixedSingle;
            pnlLecturer.Controls.Add(lblLecturerIcon);
            pnlLecturer.Controls.Add(lblLecturerTitle);
            pnlLecturer.Controls.Add(lblLecturerDesc);
            pnlLecturer.Cursor = Cursors.Hand;
            pnlLecturer.Location = new Point(1020, 110);
            pnlLecturer.Name = "pnlLecturer";
            pnlLecturer.Size = new Size(300, 160);
            pnlLecturer.TabIndex = 4;
            pnlLecturer.Click += pnlLecturer_Click;
            // 
            // lblLecturerIcon
            // 
            lblLecturerIcon.Font = new Font("Segoe UI", 32F);
            lblLecturerIcon.Location = new Point(3, 35);
            lblLecturerIcon.Name = "lblLecturerIcon";
            lblLecturerIcon.Size = new Size(100, 73);
            lblLecturerIcon.TabIndex = 0;
            lblLecturerIcon.Text = "👨‍🏫";
            // 
            // lblLecturerTitle
            // 
            lblLecturerTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblLecturerTitle.Location = new Point(110, 40);
            lblLecturerTitle.Name = "lblLecturerTitle";
            lblLecturerTitle.Size = new Size(135, 37);
            lblLecturerTitle.TabIndex = 1;
            lblLecturerTitle.Text = "Lecturers";
            // 
            // lblLecturerDesc
            // 
            lblLecturerDesc.Font = new Font("Segoe UI", 10.5F);
            lblLecturerDesc.ForeColor = Color.Gray;
            lblLecturerDesc.Location = new Point(110, 80);
            lblLecturerDesc.Name = "lblLecturerDesc";
            lblLecturerDesc.Size = new Size(174, 23);
            lblLecturerDesc.TabIndex = 2;
            lblLecturerDesc.Text = "Manage Lecturers";
            // 
            // pnlDepartment
            // 
            pnlDepartment.BackColor = Color.White;
            pnlDepartment.BorderStyle = BorderStyle.FixedSingle;
            pnlDepartment.Controls.Add(lblDepartmentIcon);
            pnlDepartment.Controls.Add(lblDepartmentTitle);
            pnlDepartment.Controls.Add(lblDepartmentDesc);
            pnlDepartment.Cursor = Cursors.Hand;
            pnlDepartment.Location = new Point(60, 280);
            pnlDepartment.Name = "pnlDepartment";
            pnlDepartment.Size = new Size(300, 160);
            pnlDepartment.TabIndex = 5;
            pnlDepartment.Click += pnlDepartment_Click;
            // 
            // lblDepartmentIcon
            // 
            lblDepartmentIcon.Font = new Font("Segoe UI", 32F);
            lblDepartmentIcon.Location = new Point(3, 35);
            lblDepartmentIcon.Name = "lblDepartmentIcon";
            lblDepartmentIcon.Size = new Size(100, 73);
            lblDepartmentIcon.TabIndex = 0;
            lblDepartmentIcon.Text = "🏢";
            // 
            // lblDepartmentTitle
            // 
            lblDepartmentTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblDepartmentTitle.Location = new Point(110, 40);
            lblDepartmentTitle.Name = "lblDepartmentTitle";
            lblDepartmentTitle.Size = new Size(172, 37);
            lblDepartmentTitle.TabIndex = 1;
            lblDepartmentTitle.Text = "Departments";
            // 
            // lblDepartmentDesc
            // 
            lblDepartmentDesc.Font = new Font("Segoe UI", 10.5F);
            lblDepartmentDesc.ForeColor = Color.Gray;
            lblDepartmentDesc.Location = new Point(110, 80);
            lblDepartmentDesc.Name = "lblDepartmentDesc";
            lblDepartmentDesc.Size = new Size(180, 33);
            lblDepartmentDesc.TabIndex = 2;
            lblDepartmentDesc.Text = "Manage Depts";
            // 
            // pnlEnrollment
            // 
            pnlEnrollment.BackColor = Color.White;
            pnlEnrollment.BorderStyle = BorderStyle.FixedSingle;
            pnlEnrollment.Controls.Add(lblEnrollmentIcon);
            pnlEnrollment.Controls.Add(lblEnrollmentTitle);
            pnlEnrollment.Controls.Add(lblEnrollmentDesc);
            pnlEnrollment.Cursor = Cursors.Hand;
            pnlEnrollment.Location = new Point(380, 280);
            pnlEnrollment.Name = "pnlEnrollment";
            pnlEnrollment.Size = new Size(300, 160);
            pnlEnrollment.TabIndex = 7;
            pnlEnrollment.Click += pnlEnrollment_Click;
            // 
            // lblEnrollmentIcon
            // 
            lblEnrollmentIcon.Font = new Font("Segoe UI", 32F);
            lblEnrollmentIcon.Location = new Point(3, 35);
            lblEnrollmentIcon.Name = "lblEnrollmentIcon";
            lblEnrollmentIcon.Size = new Size(100, 73);
            lblEnrollmentIcon.TabIndex = 0;
            lblEnrollmentIcon.Text = "📝";
            // 
            // lblEnrollmentTitle
            // 
            lblEnrollmentTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblEnrollmentTitle.Location = new Point(110, 40);
            lblEnrollmentTitle.Name = "lblEnrollmentTitle";
            lblEnrollmentTitle.Size = new Size(172, 37);
            lblEnrollmentTitle.TabIndex = 1;
            lblEnrollmentTitle.Text = "Enrollment";
            // 
            // lblEnrollmentDesc
            // 
            lblEnrollmentDesc.Font = new Font("Segoe UI", 10.5F);
            lblEnrollmentDesc.ForeColor = Color.Gray;
            lblEnrollmentDesc.Location = new Point(110, 80);
            lblEnrollmentDesc.Name = "lblEnrollmentDesc";
            lblEnrollmentDesc.Size = new Size(180, 33);
            lblEnrollmentDesc.TabIndex = 2;
            lblEnrollmentDesc.Text = "Manage Enrollment";
            // 
            // pnlGrades
            // 
            pnlGrades.BackColor = Color.White;
            pnlGrades.BorderStyle = BorderStyle.FixedSingle;
            pnlGrades.Controls.Add(lblGradesIcon);
            pnlGrades.Controls.Add(lblGradesTitle);
            pnlGrades.Controls.Add(lblGradesDesc);
            pnlGrades.Cursor = Cursors.Hand;
            pnlGrades.Location = new Point(700, 280);
            pnlGrades.Name = "pnlGrades";
            pnlGrades.Size = new Size(300, 160);
            pnlGrades.TabIndex = 8;
            pnlGrades.Click += pnlGrades_Click;
            // 
            // lblGradesIcon
            // 
            lblGradesIcon.Font = new Font("Segoe UI", 32F);
            lblGradesIcon.Location = new Point(3, 35);
            lblGradesIcon.Name = "lblGradesIcon";
            lblGradesIcon.Size = new Size(100, 73);
            lblGradesIcon.TabIndex = 0;
            lblGradesIcon.Text = "📊";
            // 
            // lblGradesTitle
            // 
            lblGradesTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblGradesTitle.Location = new Point(110, 40);
            lblGradesTitle.Name = "lblGradesTitle";
            lblGradesTitle.Size = new Size(172, 37);
            lblGradesTitle.TabIndex = 1;
            lblGradesTitle.Text = "Grades";
            // 
            // lblGradesDesc
            // 
            lblGradesDesc.Font = new Font("Segoe UI", 10.5F);
            lblGradesDesc.ForeColor = Color.Gray;
            lblGradesDesc.Location = new Point(110, 80);
            lblGradesDesc.Name = "lblGradesDesc";
            lblGradesDesc.Size = new Size(180, 33);
            lblGradesDesc.TabIndex = 2;
            lblGradesDesc.Text = "Manage Grades";
            // 
            // pnlAttendance
            // 
            pnlAttendance.BackColor = Color.White;
            pnlAttendance.BorderStyle = BorderStyle.FixedSingle;
            pnlAttendance.Controls.Add(lblAttendanceIcon);
            pnlAttendance.Controls.Add(lblAttendanceTitle);
            pnlAttendance.Controls.Add(lblAttendanceDesc);
            pnlAttendance.Cursor = Cursors.Hand;
            pnlAttendance.Location = new Point(1020, 280);
            pnlAttendance.Name = "pnlAttendance";
            pnlAttendance.Size = new Size(300, 160);
            pnlAttendance.TabIndex = 9;
            pnlAttendance.Click += pnlAttendance_Click;
            // 
            // lblAttendanceIcon
            // 
            lblAttendanceIcon.Font = new Font("Segoe UI", 32F);
            lblAttendanceIcon.Location = new Point(3, 35);
            lblAttendanceIcon.Name = "lblAttendanceIcon";
            lblAttendanceIcon.Size = new Size(100, 73);
            lblAttendanceIcon.TabIndex = 0;
            lblAttendanceIcon.Text = "🗓️";
            // 
            // lblAttendanceTitle
            // 
            lblAttendanceTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblAttendanceTitle.Location = new Point(110, 40);
            lblAttendanceTitle.Name = "lblAttendanceTitle";
            lblAttendanceTitle.Size = new Size(172, 37);
            lblAttendanceTitle.TabIndex = 1;
            lblAttendanceTitle.Text = "Attendance";
            // 
            // lblAttendanceDesc
            // 
            lblAttendanceDesc.Font = new Font("Segoe UI", 10.5F);
            lblAttendanceDesc.ForeColor = Color.Gray;
            lblAttendanceDesc.Location = new Point(110, 80);
            lblAttendanceDesc.Name = "lblAttendanceDesc";
            lblAttendanceDesc.Size = new Size(180, 33);
            lblAttendanceDesc.TabIndex = 2;
            lblAttendanceDesc.Text = "Manage Attendance";
            // 
            // pnlTimetable
            // 
            pnlTimetable.BackColor = Color.White;
            pnlTimetable.BorderStyle = BorderStyle.FixedSingle;
            pnlTimetable.Controls.Add(lblTimetableIcon);
            pnlTimetable.Controls.Add(lblTimetableTitle);
            pnlTimetable.Controls.Add(lblTimetableDesc);
            pnlTimetable.Cursor = Cursors.Hand;
            pnlTimetable.Location = new Point(60, 450);
            pnlTimetable.Name = "pnlTimetable";
            pnlTimetable.Size = new Size(300, 160);
            pnlTimetable.TabIndex = 10;
            pnlTimetable.Click += pnlTimetable_Click;
            // 
            // lblTimetableIcon
            // 
            lblTimetableIcon.Font = new Font("Segoe UI", 32F);
            lblTimetableIcon.Location = new Point(3, 35);
            lblTimetableIcon.Name = "lblTimetableIcon";
            lblTimetableIcon.Size = new Size(100, 73);
            lblTimetableIcon.TabIndex = 0;
            lblTimetableIcon.Text = "⏰";
            // 
            // lblTimetableTitle
            // 
            lblTimetableTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTimetableTitle.Location = new Point(110, 40);
            lblTimetableTitle.Name = "lblTimetableTitle";
            lblTimetableTitle.Size = new Size(172, 37);
            lblTimetableTitle.TabIndex = 1;
            lblTimetableTitle.Text = "Timetable";
            // 
            // lblTimetableDesc
            // 
            lblTimetableDesc.Font = new Font("Segoe UI", 10.5F);
            lblTimetableDesc.ForeColor = Color.Gray;
            lblTimetableDesc.Location = new Point(110, 80);
            lblTimetableDesc.Name = "lblTimetableDesc";
            lblTimetableDesc.Size = new Size(180, 33);
            lblTimetableDesc.TabIndex = 2;
            lblTimetableDesc.Text = "Manage Timetable";
            // 
            // pnlFinance
            // 
            pnlFinance.BackColor = Color.White;
            pnlFinance.BorderStyle = BorderStyle.FixedSingle;
            pnlFinance.Controls.Add(lblFinanceIcon);
            pnlFinance.Controls.Add(lblFinanceTitle);
            pnlFinance.Controls.Add(lblFinanceDesc);
            pnlFinance.Cursor = Cursors.Hand;
            pnlFinance.Location = new Point(380, 450);
            pnlFinance.Name = "pnlFinance";
            pnlFinance.Size = new Size(300, 160);
            pnlFinance.TabIndex = 11;
            pnlFinance.Click += pnlFinance_Click;
            // 
            // lblFinanceIcon
            // 
            lblFinanceIcon.Font = new Font("Segoe UI", 32F);
            lblFinanceIcon.Location = new Point(3, 35);
            lblFinanceIcon.Name = "lblFinanceIcon";
            lblFinanceIcon.Size = new Size(100, 73);
            lblFinanceIcon.TabIndex = 0;
            lblFinanceIcon.Text = "💰";
            // 
            // lblFinanceTitle
            // 
            lblFinanceTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblFinanceTitle.Location = new Point(110, 40);
            lblFinanceTitle.Name = "lblFinanceTitle";
            lblFinanceTitle.Size = new Size(172, 37);
            lblFinanceTitle.TabIndex = 1;
            lblFinanceTitle.Text = "Finance";
            // 
            // lblFinanceDesc
            // 
            lblFinanceDesc.Font = new Font("Segoe UI", 10.5F);
            lblFinanceDesc.ForeColor = Color.Gray;
            lblFinanceDesc.Location = new Point(110, 80);
            lblFinanceDesc.Name = "lblFinanceDesc";
            lblFinanceDesc.Size = new Size(180, 33);
            lblFinanceDesc.TabIndex = 2;
            lblFinanceDesc.Text = "Manage Finance";
            // 
            // pnlBookLoan
            // 
            pnlBookLoan.BackColor = Color.White;
            pnlBookLoan.BorderStyle = BorderStyle.FixedSingle;
            pnlBookLoan.Controls.Add(lblBookLoanIcon);
            pnlBookLoan.Controls.Add(lblBookLoanTitle);
            pnlBookLoan.Controls.Add(lblBookLoanDesc);
            pnlBookLoan.Cursor = Cursors.Hand;
            pnlBookLoan.Location = new Point(700, 450);
            pnlBookLoan.Name = "pnlBookLoan";
            pnlBookLoan.Size = new Size(300, 160);
            pnlBookLoan.TabIndex = 12;
            pnlBookLoan.Click += pnlBookLoan_Click;
            // 
            // lblBookLoanIcon
            // 
            lblBookLoanIcon.Font = new Font("Segoe UI", 32F);
            lblBookLoanIcon.Location = new Point(3, 35);
            lblBookLoanIcon.Name = "lblBookLoanIcon";
            lblBookLoanIcon.Size = new Size(100, 73);
            lblBookLoanIcon.TabIndex = 0;
            lblBookLoanIcon.Text = "📚";
            // 
            // lblBookLoanTitle
            // 
            lblBookLoanTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblBookLoanTitle.Location = new Point(110, 40);
            lblBookLoanTitle.Name = "lblBookLoanTitle";
            lblBookLoanTitle.Size = new Size(172, 37);
            lblBookLoanTitle.TabIndex = 1;
            lblBookLoanTitle.Text = "Book Loan";
            // 
            // lblBookLoanDesc
            // 
            lblBookLoanDesc.Font = new Font("Segoe UI", 10.5F);
            lblBookLoanDesc.ForeColor = Color.Gray;
            lblBookLoanDesc.Location = new Point(110, 80);
            lblBookLoanDesc.Name = "lblBookLoanDesc";
            lblBookLoanDesc.Size = new Size(180, 33);
            lblBookLoanDesc.TabIndex = 2;
            lblBookLoanDesc.Text = "Manage Book Loan";
            // 
            // pnlRoles
            // 
            pnlRoles.BackColor = Color.White;
            pnlRoles.BorderStyle = BorderStyle.FixedSingle;
            pnlRoles.Controls.Add(lblRolesIcon);
            pnlRoles.Controls.Add(lblRolesTitle);
            pnlRoles.Controls.Add(lblRolesDesc);
            pnlRoles.Cursor = Cursors.Hand;
            pnlRoles.Location = new Point(1020, 450);
            pnlRoles.Name = "pnlRoles";
            pnlRoles.Size = new Size(300, 160);
            pnlRoles.TabIndex = 13;
            pnlRoles.Click += pnlRoles_Click;
            // 
            // lblRolesIcon
            // 
            lblRolesIcon.Font = new Font("Segoe UI", 32F);
            lblRolesIcon.Location = new Point(3, 35);
            lblRolesIcon.Name = "lblRolesIcon";
            lblRolesIcon.Size = new Size(100, 73);
            lblRolesIcon.TabIndex = 0;
            lblRolesIcon.Text = "👥";
            // 
            // lblRolesTitle
            // 
            lblRolesTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblRolesTitle.Location = new Point(110, 40);
            lblRolesTitle.Name = "lblRolesTitle";
            lblRolesTitle.Size = new Size(172, 37);
            lblRolesTitle.TabIndex = 1;
            lblRolesTitle.Text = "Roles";
            // 
            // lblRolesDesc
            // 
            lblRolesDesc.Font = new Font("Segoe UI", 10.5F);
            lblRolesDesc.ForeColor = Color.Gray;
            lblRolesDesc.Location = new Point(110, 80);
            lblRolesDesc.Name = "lblRolesDesc";
            lblRolesDesc.Size = new Size(180, 33);
            lblRolesDesc.TabIndex = 2;
            lblRolesDesc.Text = "Manage Roles";
            // 
            // pnlUsers
            // 
            pnlUsers.BackColor = Color.White;
            pnlUsers.BorderStyle = BorderStyle.FixedSingle;
            pnlUsers.Controls.Add(lblUsersIcon);
            pnlUsers.Controls.Add(lblUsersTitle);
            pnlUsers.Controls.Add(lblUsersDesc);
            pnlUsers.Cursor = Cursors.Hand;
            pnlUsers.Location = new Point(60, 620);
            pnlUsers.Name = "pnlUsers";
            pnlUsers.Size = new Size(300, 160);
            pnlUsers.TabIndex = 14;
            pnlUsers.Click += pnlUsers_Click;
            // 
            // lblUsersIcon
            // 
            lblUsersIcon.Font = new Font("Segoe UI", 32F);
            lblUsersIcon.Location = new Point(3, 35);
            lblUsersIcon.Name = "lblUsersIcon";
            lblUsersIcon.Size = new Size(100, 73);
            lblUsersIcon.TabIndex = 0;
            lblUsersIcon.Text = "🧑‍💻";
            // 
            // lblUsersTitle
            // 
            lblUsersTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblUsersTitle.Location = new Point(110, 40);
            lblUsersTitle.Name = "lblUsersTitle";
            lblUsersTitle.Size = new Size(172, 37);
            lblUsersTitle.TabIndex = 1;
            lblUsersTitle.Text = "Users";
            // 
            // lblUsersDesc
            // 
            lblUsersDesc.Font = new Font("Segoe UI", 10.5F);
            lblUsersDesc.ForeColor = Color.Gray;
            lblUsersDesc.Location = new Point(110, 80);
            lblUsersDesc.Name = "lblUsersDesc";
            lblUsersDesc.Size = new Size(180, 33);
            lblUsersDesc.TabIndex = 2;
            lblUsersDesc.Text = "Manage Users";
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.FromArgb(45, 45, 48);
            pnlFooter.Controls.Add(lblFooter);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(0, 800);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(1400, 55);
            pnlFooter.TabIndex = 0;
            // 
            // lblFooter
            // 
            lblFooter.Dock = DockStyle.Fill;
            lblFooter.Font = new Font("Segoe UI", 10F);
            lblFooter.ForeColor = Color.White;
            lblFooter.Location = new Point(0, 0);
            lblFooter.Name = "lblFooter";
            lblFooter.Size = new Size(1400, 55);
            lblFooter.TabIndex = 0;
            lblFooter.Text = "© 2026 Eva Tsatsi - College Management System";
            lblFooter.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // DashboardForm
            // 
            ClientSize = new Size(1400, 855);
            Controls.Add(pnlFooter);
            Controls.Add(pnlStudents);
            Controls.Add(pnlCourse);
            Controls.Add(pnlModule);
            Controls.Add(pnlLecturer);
            Controls.Add(pnlDepartment);
            Controls.Add(pnlEnrollment);
            Controls.Add(pnlGrades);
            Controls.Add(pnlAttendance);
            Controls.Add(pnlTimetable);
            Controls.Add(pnlFinance);
            Controls.Add(pnlBookLoan);
            Controls.Add(pnlRoles);
            Controls.Add(pnlUsers);
            Controls.Add(pnlHeader);
            Name = "DashboardForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Dashboard";
            pnlHeader.ResumeLayout(false);
            pnlStudents.ResumeLayout(false);
            pnlCourse.ResumeLayout(false);
            pnlModule.ResumeLayout(false);
            pnlLecturer.ResumeLayout(false);
            pnlDepartment.ResumeLayout(false);
            pnlEnrollment.ResumeLayout(false);
            pnlGrades.ResumeLayout(false);
            pnlAttendance.ResumeLayout(false);
            pnlTimetable.ResumeLayout(false);
            pnlFinance.ResumeLayout(false);
            pnlBookLoan.ResumeLayout(false);
            pnlRoles.ResumeLayout(false);
            pnlUsers.ResumeLayout(false);
            pnlFooter.ResumeLayout(false);
            ResumeLayout(false);
        }

        private Panel pnlHeader;
        private Label lblTitle;
        private Button btnLogout;

        private Panel pnlStudents, pnlCourse, pnlModule, pnlLecturer, pnlDepartment;
        private Label lblStudentsIcon, lblStudentsTitle, lblStudentsDesc;
        private Label lblCourseIcon, lblCourseTitle, lblCourseDesc;
        private Label lblModuleIcon, lblModuleTitle, lblModuleDesc;
        private Label lblLecturerIcon, lblLecturerTitle, lblLecturerDesc;
        private Label lblDepartmentIcon, lblDepartmentTitle, lblDepartmentDesc;

        private Panel pnlEnrollment, pnlGrades, pnlAttendance, pnlTimetable, pnlFinance, pnlBookLoan, pnlRoles, pnlUsers;
        private Label lblEnrollmentIcon, lblEnrollmentTitle, lblEnrollmentDesc;
        private Label lblGradesIcon, lblGradesTitle, lblGradesDesc;
        private Label lblAttendanceIcon, lblAttendanceTitle, lblAttendanceDesc;
        private Label lblTimetableIcon, lblTimetableTitle, lblTimetableDesc;
        private Label lblFinanceIcon, lblFinanceTitle, lblFinanceDesc;
        private Label lblBookLoanIcon, lblBookLoanTitle, lblBookLoanDesc;
        private Label lblRolesIcon, lblRolesTitle, lblRolesDesc;
        private Label lblUsersIcon, lblUsersTitle, lblUsersDesc;

        private Panel pnlFooter;
        private Label lblFooter;
    }
}
