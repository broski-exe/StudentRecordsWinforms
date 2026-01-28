using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Assignment3._3
{
    public partial class Records : Form
    {
        public Records()
        {
            InitializeComponent();
        }

        private void Records_Load(object sender, EventArgs e)
        {
            stuGrid.DataSource = StuData.Students;
        }

        private void btnAddStudent_Click(object sender, EventArgs e)
        {
            Form1 AddStudent = new Form1();
            AddStudent.ShowDialog();
        }

        private void btnDeleteStudent_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to delete??", "Warning", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                StuData.Students.RemoveAt(stuGrid.CurrentRow.Index);
                stuGrid.DataSource = null;
                stuGrid.DataSource = StuData.Students;

            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            stuGrid.DataSource = null;
            stuGrid.DataSource = StuData.Students;
        }
    }
}
