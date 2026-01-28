namespace Assignment3._3
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            grpStudentField = new GroupBox();
            btnSubmit = new Button();
            comboMonth = new ComboBox();
            txtGPA = new TextBox();
            txtAddress = new TextBox();
            txtLastName = new TextBox();
            txtFirstName = new TextBox();
            lblMonthofADmin = new Label();
            lblGPA = new Label();
            lbladdress = new Label();
            lblLastName = new Label();
            lblStuFirstName = new Label();
            lblStuId = new Label();
            txtStuID = new TextBox();
            grpStudentField.SuspendLayout();
            SuspendLayout();
            // 
            // grpStudentField
            // 
            grpStudentField.Controls.Add(btnSubmit);
            grpStudentField.Controls.Add(comboMonth);
            grpStudentField.Controls.Add(txtGPA);
            grpStudentField.Controls.Add(txtAddress);
            grpStudentField.Controls.Add(txtLastName);
            grpStudentField.Controls.Add(txtFirstName);
            grpStudentField.Controls.Add(lblMonthofADmin);
            grpStudentField.Controls.Add(lblGPA);
            grpStudentField.Controls.Add(lbladdress);
            grpStudentField.Controls.Add(lblLastName);
            grpStudentField.Controls.Add(lblStuFirstName);
            grpStudentField.Controls.Add(lblStuId);
            grpStudentField.Controls.Add(txtStuID);
            grpStudentField.Font = new Font("Sitka Heading", 18F, FontStyle.Italic, GraphicsUnit.Point, 0);
            grpStudentField.Location = new Point(199, 12);
            grpStudentField.Name = "grpStudentField";
            grpStudentField.Size = new Size(450, 416);
            grpStudentField.TabIndex = 0;
            grpStudentField.TabStop = false;
            grpStudentField.Text = "Student Record";
            // 
            // btnSubmit
            // 
            btnSubmit.Font = new Font("Sitka Text", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            btnSubmit.Location = new Point(153, 361);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(133, 49);
            btnSubmit.TabIndex = 17;
            btnSubmit.Text = "Submit Info";
            btnSubmit.UseVisualStyleBackColor = true;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // comboMonth
            // 
            comboMonth.Font = new Font("Sitka Heading", 13.7999992F, FontStyle.Italic, GraphicsUnit.Point, 0);
            comboMonth.FormattingEnabled = true;
            comboMonth.Location = new Point(262, 287);
            comboMonth.Name = "comboMonth";
            comboMonth.Size = new Size(153, 41);
            comboMonth.TabIndex = 16;
            // 
            // txtGPA
            // 
            txtGPA.BackColor = SystemColors.Window;
            txtGPA.Font = new Font("Sitka Heading", 13.7999992F, FontStyle.Italic, GraphicsUnit.Point, 0);
            txtGPA.Location = new Point(262, 232);
            txtGPA.Name = "txtGPA";
            txtGPA.Size = new Size(153, 36);
            txtGPA.TabIndex = 15;
            txtGPA.Validating += txtGPA_Validating;
            // 
            // txtAddress
            // 
            txtAddress.BackColor = SystemColors.Window;
            txtAddress.Font = new Font("Sitka Heading", 13.7999992F, FontStyle.Italic, GraphicsUnit.Point, 0);
            txtAddress.Location = new Point(262, 190);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(153, 36);
            txtAddress.TabIndex = 14;
            // 
            // txtLastName
            // 
            txtLastName.BackColor = SystemColors.Window;
            txtLastName.Font = new Font("Sitka Heading", 13.7999992F, FontStyle.Italic, GraphicsUnit.Point, 0);
            txtLastName.Location = new Point(262, 146);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(153, 36);
            txtLastName.TabIndex = 13;
            // 
            // txtFirstName
            // 
            txtFirstName.BackColor = SystemColors.Window;
            txtFirstName.Font = new Font("Sitka Heading", 13.7999992F, FontStyle.Italic, GraphicsUnit.Point, 0);
            txtFirstName.Location = new Point(262, 96);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(153, 36);
            txtFirstName.TabIndex = 12;
            txtFirstName.TextChanged += textBox2_TextChanged_1;
           // txtFirstName.Validating += txtFirstName_Validating;
            // 
            // lblMonthofADmin
            // 
            lblMonthofADmin.AutoSize = true;
            lblMonthofADmin.Font = new Font("Sitka Heading", 13.7999992F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblMonthofADmin.Location = new Point(6, 287);
            lblMonthofADmin.Name = "lblMonthofADmin";
            lblMonthofADmin.Size = new Size(205, 33);
            lblMonthofADmin.TabIndex = 11;
            lblMonthofADmin.Text = "Month of Admission";
            // 
            // lblGPA
            // 
            lblGPA.AutoSize = true;
            lblGPA.Font = new Font("Sitka Heading", 13.7999992F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblGPA.Location = new Point(54, 232);
            lblGPA.Name = "lblGPA";
            lblGPA.Size = new Size(54, 33);
            lblGPA.TabIndex = 10;
            lblGPA.Text = "GPA";
            lblGPA.Click += lblGPA_Click;
            // 
            // lbladdress
            // 
            lbladdress.AutoSize = true;
            lbladdress.Font = new Font("Sitka Heading", 13.7999992F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lbladdress.Location = new Point(54, 190);
            lbladdress.Name = "lbladdress";
            lbladdress.Size = new Size(91, 33);
            lbladdress.TabIndex = 9;
            lbladdress.Text = "Address";
            // 
            // lblLastName
            // 
            lblLastName.AutoSize = true;
            lblLastName.Font = new Font("Sitka Heading", 13.7999992F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblLastName.Location = new Point(54, 146);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(116, 33);
            lblLastName.TabIndex = 8;
            lblLastName.Text = "Last Name";
            // 
            // lblStuFirstName
            // 
            lblStuFirstName.AutoSize = true;
            lblStuFirstName.Font = new Font("Sitka Heading", 13.7999992F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblStuFirstName.Location = new Point(54, 96);
            lblStuFirstName.Name = "lblStuFirstName";
            lblStuFirstName.Size = new Size(120, 33);
            lblStuFirstName.TabIndex = 7;
            lblStuFirstName.Text = "First Name";
            // 
            // lblStuId
            // 
            lblStuId.AutoSize = true;
            lblStuId.Font = new Font("Sitka Heading", 13.7999992F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblStuId.Location = new Point(54, 54);
            lblStuId.Name = "lblStuId";
            lblStuId.Size = new Size(117, 33);
            lblStuId.TabIndex = 6;
            lblStuId.Text = "Student ID";
            // 
            // txtStuID
            // 
            txtStuID.BackColor = SystemColors.Window;
            txtStuID.Font = new Font("Sitka Heading", 13.7999992F, FontStyle.Italic, GraphicsUnit.Point, 0);
            txtStuID.Location = new Point(262, 54);
            txtStuID.Name = "txtStuID";
            txtStuID.Size = new Size(153, 36);
            txtStuID.TabIndex = 0;
            txtStuID.Validating += txtStuID_Validating;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(grpStudentField);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            grpStudentField.ResumeLayout(false);
            grpStudentField.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpStudentField;
        private TextBox txtStuID;
        private Label label2;
        private Label lblStuId;
        private TextBox txtGPA;
        private TextBox txtAddress;
        private TextBox txtLastName;
        private TextBox txtFirstName;
        private Label lblMonthofADmin;
        private Label lblGPA;
        private Label lbladdress;
        private Label lblLastName;
        private Label lblStuFirstName;
        private ComboBox comboMonth;
        private Button btnSubmit;
    }
}
