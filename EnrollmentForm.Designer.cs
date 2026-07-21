namespace CollegeApp
{
    partial class EnrollmentForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            cmbStudent = new ComboBox();
            cmbCourse = new ComboBox();
            dtpEnrollmentDate = new DateTimePicker();
            txtSemester = new TextBox();
            cmbStatus = new ComboBox();
            dgvEnrollment = new DataGridView();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            txtSearch = new TextBox();
            labelSearch = new Label();
            btnClear = new Button();
            btnBack = new Button();
            btnPrint = new Button();
            btnExport = new Button();
            lblTotal = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvEnrollment).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(500, 54);
            label1.TabIndex = 0;
            label1.Text = "🎓 Enrollment Management";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 80);
            label2.Name = "label2";
            label2.Size = new Size(60, 20);
            label2.TabIndex = 1;
            label2.Text = "Student";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 117);
            label3.Name = "label3";
            label3.Size = new Size(54, 20);
            label3.TabIndex = 2;
            label3.Text = "Course";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 154);
            label4.Name = "label4";
            label4.Size = new Size(115, 20);
            label4.TabIndex = 3;
            label4.Text = "Enrollment Date";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 191);
            label5.Name = "label5";
            label5.Size = new Size(68, 20);
            label5.TabIndex = 4;
            label5.Text = "Semester";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(12, 228);
            label6.Name = "label6";
            label6.Size = new Size(49, 20);
            label6.TabIndex = 5;
            label6.Text = "Status";
            // 
            // cmbStudent
            // 
            cmbStudent.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStudent.FormattingEnabled = true;
            cmbStudent.Location = new Point(133, 77);
            cmbStudent.Name = "cmbStudent";
            cmbStudent.Size = new Size(262, 28);
            cmbStudent.TabIndex = 6;
            // 
            // cmbCourse
            // 
            cmbCourse.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCourse.FormattingEnabled = true;
            cmbCourse.Location = new Point(133, 114);
            cmbCourse.Name = "cmbCourse";
            cmbCourse.Size = new Size(262, 28);
            cmbCourse.TabIndex = 7;
            // 
            // dtpEnrollmentDate
            // 
            dtpEnrollmentDate.Format = DateTimePickerFormat.Short;
            dtpEnrollmentDate.Location = new Point(133, 151);
            dtpEnrollmentDate.Name = "dtpEnrollmentDate";
            dtpEnrollmentDate.Size = new Size(262, 27);
            dtpEnrollmentDate.TabIndex = 8;
            // 
            // txtSemester
            // 
            txtSemester.Location = new Point(133, 188);
            txtSemester.Name = "txtSemester";
            txtSemester.Size = new Size(262, 27);
            txtSemester.TabIndex = 9;
            // 
            // cmbStatus
            // 
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Location = new Point(133, 225);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(262, 28);
            cmbStatus.TabIndex = 10;
            // 
            // dgvEnrollment
            // 
            dgvEnrollment.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEnrollment.Location = new Point(415, 77);
            dgvEnrollment.Name = "dgvEnrollment";
            dgvEnrollment.RowHeadersWidth = 51;
            dgvEnrollment.Size = new Size(570, 200);
            dgvEnrollment.TabIndex = 11;
            dgvEnrollment.CellClick += dgvEnrollment_CellClick;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(12, 280);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 29);
            btnAdd.TabIndex = 12;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(112, 280);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(94, 29);
            btnUpdate.TabIndex = 13;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(212, 280);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 29);
            btnDelete.TabIndex = 14;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(694, 44);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search...";
            txtSearch.Size = new Size(191, 27);
            txtSearch.TabIndex = 15;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // labelSearch
            // 
            labelSearch.AutoSize = true;
            labelSearch.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelSearch.Location = new Point(891, 46);
            labelSearch.Name = "labelSearch";
            labelSearch.Size = new Size(87, 23);
            labelSearch.TabIndex = 16;
            labelSearch.Text = "🔍Search";
            // 
            // btnClear
            // 
            btnClear.Location = new Point(312, 280);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(94, 29);
            btnClear.TabIndex = 17;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(841, 300);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(144, 33);
            btnBack.TabIndex = 18;
            btnBack.Text = "← Dashboard";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // btnPrint
            // 
            btnPrint.Location = new Point(415, 300);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(94, 29);
            btnPrint.TabIndex = 19;
            btnPrint.Text = "🖨 Print";
            btnPrint.UseVisualStyleBackColor = true;
            btnPrint.Click += btnPrint_Click;
            // 
            // btnExport
            // 
            btnExport.Location = new Point(515, 300);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(94, 29);
            btnExport.TabIndex = 20;
            btnExport.Text = "📤 Export";
            btnExport.UseVisualStyleBackColor = true;
            btnExport.Click += btnExport_Click;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.Location = new Point(620, 304);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(64, 25);
            lblTotal.TabIndex = 21;
            lblTotal.Text = "Total: ";
            // 
            // EnrollmentForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 350);
            Controls.Add(lblTotal);
            Controls.Add(btnExport);
            Controls.Add(btnPrint);
            Controls.Add(btnBack);
            Controls.Add(btnClear);
            Controls.Add(labelSearch);
            Controls.Add(txtSearch);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(dgvEnrollment);
            Controls.Add(cmbStatus);
            Controls.Add(txtSemester);
            Controls.Add(dtpEnrollmentDate);
            Controls.Add(cmbCourse);
            Controls.Add(cmbStudent);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "EnrollmentForm";
            Text = "Enrollment Management";
            Load += EnrollmentForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvEnrollment).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private ComboBox cmbStudent;
        private ComboBox cmbCourse;
        private DateTimePicker dtpEnrollmentDate;
        private TextBox txtSemester;
        private ComboBox cmbStatus;
        private DataGridView dgvEnrollment;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private TextBox txtSearch;
        private Label labelSearch;
        private Button btnClear;
        private Button btnBack;
        private Button btnPrint;
        private Button btnExport;
        private Label lblTotal;
    }
}
