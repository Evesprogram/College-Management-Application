namespace CollegeApp
{
    partial class CourseForm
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
            txtCourseID = new TextBox();
            txtCourseName = new TextBox();
            cmbDepartment = new ComboBox();
            dgvCourse = new DataGridView();
            btnView = new Button();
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
            ((System.ComponentModel.ISupportInitialize)dgvCourse).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(2, 3);
            label1.Name = "label1";
            label1.Size = new Size(709, 54);
            label1.TabIndex = 0;
            label1.Text = "📚 Course Management Application";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(2, 112);
            label2.Name = "label2";
            label2.Size = new Size(73, 20);
            label2.TabIndex = 1;
            label2.Text = "Course ID";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(1, 150);
            label3.Name = "label3";
            label3.Size = new Size(98, 20);
            label3.TabIndex = 2;
            label3.Text = "Course Name";
            // 
            // txtCourseID
            // 
            txtCourseID.BackColor = SystemColors.ControlLight;
            txtCourseID.ForeColor = SystemColors.ActiveCaptionText;
            txtCourseID.Location = new Point(125, 112);
            txtCourseID.Name = "txtCourseID";
            txtCourseID.Size = new Size(262, 27);
            txtCourseID.TabIndex = 6;
            // 
            // txtCourseName
            // 
            txtCourseName.BackColor = SystemColors.ControlLight;
            txtCourseName.Location = new Point(125, 150);
            txtCourseName.Name = "txtCourseName";
            txtCourseName.Size = new Size(262, 27);
            txtCourseName.TabIndex = 7;
            // 
            // cmbDepartment
            // 
            cmbDepartment.BackColor = SystemColors.Control;
            cmbDepartment.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDepartment.FormattingEnabled = true;
            cmbDepartment.Location = new Point(125, 187);
            cmbDepartment.Name = "cmbDepartment";
            cmbDepartment.Size = new Size(262, 28);
            cmbDepartment.TabIndex = 8;
            // 
            // dgvCourse
            // 
            dgvCourse.BackgroundColor = SystemColors.GradientInactiveCaption;
            dgvCourse.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCourse.GridColor = SystemColors.InactiveCaption;
            dgvCourse.Location = new Point(444, 107);
            dgvCourse.Name = "dgvCourse";
            dgvCourse.RowHeadersWidth = 51;
            dgvCourse.Size = new Size(533, 185);
            dgvCourse.TabIndex = 11;
            dgvCourse.CellClick += dgvCourse_CellClick;
            // 
            // btnView
            // 
            btnView.BackColor = Color.SlateGray;
            btnView.FlatStyle = FlatStyle.Flat;
            btnView.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnView.ForeColor = Color.White;
            btnView.Location = new Point(37, 357);
            btnView.Name = "btnView";
            btnView.Size = new Size(94, 29);
            btnView.TabIndex = 12;
            btnView.Text = "View";
            btnView.UseVisualStyleBackColor = false;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.MediumSeaGreen;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnAdd.ForeColor = SystemColors.Window;
            btnAdd.Location = new Point(147, 355);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 29);
            btnAdd.TabIndex = 13;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.DodgerBlue;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(509, 357);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(94, 29);
            btnUpdate.TabIndex = 14;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.IndianRed;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(609, 356);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 29);
            btnDelete.TabIndex = 15;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // txtSearch
            // 
            txtSearch.BackColor = SystemColors.InactiveCaption;
            txtSearch.Location = new Point(660, 51);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search by Course Name";
            txtSearch.Size = new Size(191, 27);
            txtSearch.TabIndex = 17;
            // 
            // labelSearch
            // 
            labelSearch.AutoSize = true;
            labelSearch.BackColor = Color.White;
            labelSearch.FlatStyle = FlatStyle.Flat;
            labelSearch.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelSearch.ForeColor = SystemColors.ControlText;
            labelSearch.Location = new Point(869, 51);
            labelSearch.Name = "labelSearch";
            labelSearch.Size = new Size(87, 23);
            labelSearch.TabIndex = 18;
            labelSearch.Text = "🔍Search";
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.RosyBrown;
            btnClear.Cursor = Cursors.Hand;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnClear.ForeColor = SystemColors.Window;
            btnClear.Location = new Point(260, 355);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(94, 29);
            btnClear.TabIndex = 20;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.SeaGreen;
            btnBack.Cursor = Cursors.Hand;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnBack.ForeColor = SystemColors.Window;
            btnBack.Location = new Point(833, 355);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(144, 33);
            btnBack.TabIndex = 21;
            btnBack.Text = "← Dashboard";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // btnPrint
            // 
            btnPrint.Location = new Point(444, 300);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(94, 29);
            btnPrint.TabIndex = 23;
            btnPrint.Text = "🖨 Print";
            btnPrint.Click += btnPrint_Click;
            // 
            // btnExport
            // 
            btnExport.Location = new Point(544, 300);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(94, 29);
            btnExport.TabIndex = 24;
            btnExport.Text = "📤 Export";
            btnExport.Click += btnExport_Click;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.Location = new Point(650, 304);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(64, 25);
            lblTotal.TabIndex = 22;
            lblTotal.Text = "Total: ";
            // 
            // CourseForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            ClientSize = new Size(1008, 496);
            Controls.Add(lblTotal);
            Controls.Add(btnBack);
            Controls.Add(btnPrint);
            Controls.Add(btnExport);
            Controls.Add(btnClear);
            Controls.Add(labelSearch);
            Controls.Add(txtSearch);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(btnView);
            Controls.Add(dgvCourse);
            Controls.Add(cmbDepartment);
            Controls.Add(txtCourseName);
            Controls.Add(txtCourseID);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            MinimumSize = new Size(800, 500);
            Name = "CourseForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Course Management Application";
            Load += CourseForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCourse).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtCourseID;
        private System.Windows.Forms.TextBox txtCourseName;
        private System.Windows.Forms.ComboBox cmbDepartment;
        private System.Windows.Forms.DataGridView dgvCourse;
        private System.Windows.Forms.Button btnView;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label labelSearch;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Label lblTotal;
    }
}
