namespace CollegeApp
{
    partial class FinanceForm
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
            cmbStudent = new ComboBox();
            txtAmount = new TextBox();
            dtpDueDate = new DateTimePicker();
            dtpPaidDate = new DateTimePicker();
            cmbStatus = new ComboBox();
            txtDescription = new TextBox();
            dgvFinance = new DataGridView();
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
            ((System.ComponentModel.ISupportInitialize)dgvFinance).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(452, 54);
            label1.TabIndex = 0;
            label1.Text = "💰 Finance Management";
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
            label3.Size = new Size(62, 20);
            label3.TabIndex = 2;
            label3.Text = "Amount";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 154);
            label4.Name = "label4";
            label4.Size = new Size(74, 20);
            label4.TabIndex = 3;
            label4.Text = "Due Date";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 191);
            label5.Name = "label5";
            label5.Size = new Size(75, 20);
            label5.TabIndex = 4;
            label5.Text = "Paid Date";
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
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(12, 265);
            label7.Name = "label7";
            label7.Size = new Size(85, 20);
            label7.TabIndex = 6;
            label7.Text = "Description";
            // 
            // cmbStudent
            // 
            cmbStudent.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStudent.FormattingEnabled = true;
            cmbStudent.Location = new Point(133, 77);
            cmbStudent.Name = "cmbStudent";
            cmbStudent.Size = new Size(262, 28);
            cmbStudent.TabIndex = 7;
            // 
            // txtAmount
            // 
            txtAmount.Location = new Point(133, 114);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(262, 27);
            txtAmount.TabIndex = 8;
            // 
            // dtpDueDate
            // 
            dtpDueDate.Format = DateTimePickerFormat.Short;
            dtpDueDate.Location = new Point(133, 151);
            dtpDueDate.Name = "dtpDueDate";
            dtpDueDate.Size = new Size(262, 27);
            dtpDueDate.TabIndex = 9;
            // 
            // dtpPaidDate
            // 
            dtpPaidDate.Checked = false;
            dtpPaidDate.Format = DateTimePickerFormat.Short;
            dtpPaidDate.Location = new Point(133, 188);
            dtpPaidDate.Name = "dtpPaidDate";
            dtpPaidDate.ShowCheckBox = true;
            dtpPaidDate.Size = new Size(262, 27);
            dtpPaidDate.TabIndex = 10;
            // 
            // cmbStatus
            // 
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Location = new Point(133, 225);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(262, 28);
            cmbStatus.TabIndex = 11;
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(133, 262);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(262, 60);
            txtDescription.TabIndex = 12;
            // 
            // dgvFinance
            // 
            dgvFinance.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFinance.Location = new Point(415, 77);
            dgvFinance.Name = "dgvFinance";
            dgvFinance.RowHeadersWidth = 51;
            dgvFinance.Size = new Size(570, 250);
            dgvFinance.TabIndex = 13;
            dgvFinance.CellClick += dgvFinance_CellClick;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(12, 330);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 29);
            btnAdd.TabIndex = 14;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(112, 330);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(94, 29);
            btnUpdate.TabIndex = 15;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(212, 330);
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
            btnClear.Location = new Point(312, 330);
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
            // FinanceForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 380);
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
            Controls.Add(dgvFinance);
            Controls.Add(txtDescription);
            Controls.Add(cmbStatus);
            Controls.Add(dtpPaidDate);
            Controls.Add(dtpDueDate);
            Controls.Add(txtAmount);
            Controls.Add(cmbStudent);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FinanceForm";
            Text = "Finance Management";
            Load += FinanceForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvFinance).EndInit();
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
        private ComboBox cmbStudent;
        private TextBox txtAmount;
        private DateTimePicker dtpDueDate;
        private DateTimePicker dtpPaidDate;
        private ComboBox cmbStatus;
        private TextBox txtDescription;
        private DataGridView dgvFinance;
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
