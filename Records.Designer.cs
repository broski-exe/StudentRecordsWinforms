namespace Assignment3._3
{
    partial class Records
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
            btnAddStudent = new Button();
            btnDeleteStudent = new Button();
            stuGrid = new DataGridView();
            lblRecords = new Label();
            btnRefresh = new Button();
            ((System.ComponentModel.ISupportInitialize)stuGrid).BeginInit();
            SuspendLayout();
            // 
            // btnAddStudent
            // 
            btnAddStudent.Location = new Point(229, 328);
            btnAddStudent.Name = "btnAddStudent";
            btnAddStudent.Size = new Size(87, 55);
            btnAddStudent.TabIndex = 0;
            btnAddStudent.Text = "Add New\r\n Student";
            btnAddStudent.UseVisualStyleBackColor = true;
            btnAddStudent.Click += btnAddStudent_Click;
            // 
            // btnDeleteStudent
            // 
            btnDeleteStudent.Location = new Point(455, 328);
            btnDeleteStudent.Name = "btnDeleteStudent";
            btnDeleteStudent.Size = new Size(91, 55);
            btnDeleteStudent.TabIndex = 1;
            btnDeleteStudent.Text = "Delete Student";
            btnDeleteStudent.UseVisualStyleBackColor = true;
            btnDeleteStudent.Click += btnDeleteStudent_Click;
            // 
            // stuGrid
            // 
            stuGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            stuGrid.Location = new Point(57, 104);
            stuGrid.Name = "stuGrid";
            stuGrid.RowHeadersWidth = 51;
            stuGrid.Size = new Size(637, 218);
            stuGrid.TabIndex = 2;
            // 
            // lblRecords
            // 
            lblRecords.AutoSize = true;
            lblRecords.Font = new Font("Segoe UI Variable Display", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRecords.Location = new Point(274, 9);
            lblRecords.Name = "lblRecords";
            lblRecords.Size = new Size(239, 40);
            lblRecords.TabIndex = 3;
            lblRecords.Text = "Student Records";
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(341, 409);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(128, 29);
            btnRefresh.TabIndex = 4;
            btnRefresh.Text = "Refresh Data";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // Records
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnRefresh);
            Controls.Add(lblRecords);
            Controls.Add(stuGrid);
            Controls.Add(btnDeleteStudent);
            Controls.Add(btnAddStudent);
            Name = "Records";
            Text = "Records";
            Load += Records_Load;
            ((System.ComponentModel.ISupportInitialize)stuGrid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnAddStudent;
        private Button btnDeleteStudent;
        private DataGridView stuGrid;
        private Label lblRecords;
        private Button btnRefresh;
    }
}