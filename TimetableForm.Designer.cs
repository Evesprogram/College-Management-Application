namespace CollegeApp
{
    partial class TimetableForm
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
            label7 = new Label();
            cmbModule = new ComboBox();
            cmbLecturer = new ComboBox();
            txtRoom = new TextBox();
            cmbDayOfWeek = new ComboBox();
            dtpStartTime = new DateTimePicker();
            dtpEndTime = new DateTimePicker();
            dgvTimetable = new DataGridView();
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
            label8 = new Label();
            cmbCourse = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dgvTimetable).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(474, 54);
            label1.TabIndex = 0;
            label1.Text = "⏰ Timetable Management";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 80);
            label2.Name = "label2";
            label2.Size = new Size(58, 20);
            label2.TabIndex = 1;
            label2.Text = "Module";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 154);
            label3.Name = "label3";
            label3.Size = new Size(65, 20);
            label3.TabIndex = 2;
            label3.Text = "Lecturer";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 191);
            label4.Name = "label4";
            label4.Size = new Size(49, 20);
            label4.TabIndex = 3;
            label4.Text = "Room";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 228);
            label5.Name = "label5";
            label5.Size = new Size(93, 20);
            label5.TabIndex = 4;
            label5.Text = "Day of Week";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(12, 265);
            label6.Name = "label6";
            label6.Size = new Size(78, 20);
            label6.TabIndex = 5;
            label6.Text = "Start Time";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(12, 302);
            label7.Name = "label7";
            label7.Size = new Size(72, 20);
            label7.TabIndex = 6;
            label7.Text = "End Time";
            // 
            // cmbModule
            // 
            cmbModule.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbModule.FormattingEnabled = true;
            cmbModule.Location = new Point(133, 77);
            cmbModule.Name = "cmbModule";
            cmbModule.Size = new Size(262, 28);
            cmbModule.TabIndex = 7;
            // 
            // cmbLecturer
            // 
            cmbLecturer.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLecturer.FormattingEnabled = true;
            cmbLecturer.Location = new Point(133, 151);
            cmbLecturer.Name = "cmbLecturer";
            cmbLecturer.Size = new Size(262, 28);
            cmbLecturer.TabIndex = 8;
            // 
            // txtRoom
            // 
            txtRoom.Location = new Point(133, 188);
            txtRoom.Name = "txtRoom";
            txtRoom.Size = new Size(262, 27);
            txtRoom.TabIndex = 9;
            // 
            // cmbDayOfWeek
            // 
            cmbDayOfWeek.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDayOfWeek.FormattingEnabled = true;
            cmbDayOfWeek.Location = new Point(133, 225);
            cmbDayOfWeek.Name = "cmbDayOfWeek";
            cmbDayOfWeek.Size = new Size(262, 28);
            cmbDayOfWeek.TabIndex = 10;
            // 
            // dtpStartTime
            // 
            dtpStartTime.Format = DateTimePickerFormat.Time;
            dtpStartTime.Location = new Point(133, 262);
            dtpStartTime.Name = "dtpStartTime";
            dtpStartTime.ShowUpDown = true;
            dtpStartTime.Size = new Size(262, 27);
            dtpStartTime.TabIndex = 11;
            // 
            // dtpEndTime
            // 
            dtpEndTime.Format = DateTimePickerFormat.Time;
            dtpEndTime.Location = new Point(133, 299);
            dtpEndTime.Name = "dtpEndTime";
            dtpEndTime.ShowUpDown = true;
            dtpEndTime.Size = new Size(262, 27);
            dtpEndTime.TabIndex = 12;
            // 
            // dgvTimetable
            // 
            dgvTimetable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTimetable.Location = new Point(415, 77);
            dgvTimetable.Name = "dgvTimetable";
            dgvTimetable.RowHeadersWidth = 51;
            dgvTimetable.Size = new Size(570, 250);
            dgvTimetable.TabIndex = 13;
            dgvTimetable.CellClick += dgvTimetable_CellClick;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(12, 340);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 29);
            btnAdd.TabIndex = 14;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(112, 340);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(94, 29);
            btnUpdate.TabIndex = 15;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(212, 340);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 29);
            btnDelete.TabIndex = 16;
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
            txtSearch.TabIndex = 17;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // labelSearch
            // 
            labelSearch.AutoSize = true;
            labelSearch.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelSearch.Location = new Point(891, 46);
            labelSearch.Name = "labelSearch";
            labelSearch.Size = new Size(87, 23);
            labelSearch.TabIndex = 18;
            labelSearch.Text = "🔍Search";
            // 
            // btnClear
            // 
            btnClear.Location = new Point(312, 340);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(94, 29);
            btnClear.TabIndex = 19;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(841, 340);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(144, 33);
            btnBack.TabIndex = 20;
            btnBack.Text = "← Dashboard";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // btnPrint
            // 
            btnPrint.Location = new Point(415, 340);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(94, 29);
            btnPrint.TabIndex = 21;
            btnPrint.Text = "🖨 Print";
            btnPrint.UseVisualStyleBackColor = true;
            btnPrint.Click += btnPrint_Click;
            // 
            // btnExport
            // 
            btnExport.Location = new Point(515, 340);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(94, 29);
            btnExport.TabIndex = 22;
            btnExport.Text = "📤 Export";
            btnExport.UseVisualStyleBackColor = true;
            btnExport.Click += btnExport_Click;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.Location = new Point(620, 344);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(64, 25);
            lblTotal.TabIndex = 23;
            lblTotal.Text = "Total: ";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(12, 117);
            label8.Name = "label8";
            label8.Size = new Size(54, 20);
            label8.TabIndex = 24;
            label8.Text = "Course";
            // 
            // cmbCourse
            // 
            cmbCourse.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCourse.FormattingEnabled = true;
            cmbCourse.Location = new Point(133, 114);
            cmbCourse.Name = "cmbCourse";
            cmbCourse.Size = new Size(262, 28);
            cmbCourse.TabIndex = 25;
            // 
            // TimetableForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 380);
            Controls.Add(cmbCourse);
            Controls.Add(label8);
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
            Controls.Add(dgvTimetable);
            Controls.Add(dtpEndTime);
            Controls.Add(dtpStartTime);
            Controls.Add(cmbDayOfWeek);
            Controls.Add(txtRoom);
            Controls.Add(cmbLecturer);
            Controls.Add(cmbModule);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "TimetableForm";
            Text = "Timetable Management";
            Load += TimetableForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvTimetable).EndInit();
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
        private Label label7;
        private ComboBox cmbModule;
        private ComboBox cmbLecturer;
        private TextBox txtRoom;
        private ComboBox cmbDayOfWeek;
        private DateTimePicker dtpStartTime;
        private DateTimePicker dtpEndTime;
        private DataGridView dgvTimetable;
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
        private Label label8;
        private ComboBox cmbCourse;
    }
}
