namespace Assignment3._3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void lblGPA_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboMonth.DataSource = Enum.GetValues(typeof(Monthofadmission));
        }



        private void textGPA_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (txtGPA.TextLength != 0) //data is entered
            {
                double val;
                if (!double.TryParse(txtGPA.Text, out val))
                {
                    MessageBox.Show("Please enter numbers only.");
                    e.Cancel = true; //keeps focus on same text box
                    txtGPA.Clear();
                }
                else if (int.Parse(txtGPA.Text) <= 0)
                {
                    MessageBox.Show("Enter non negative number:");
                    e.Cancel = true;
                    txtGPA.Clear();
                }
            }



        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (txtStuID.Text != string.Empty && txtFirstName.Text != string.Empty && txtLastName.Text != string.Empty)
            {
                var newStudent = new Student();
                newStudent.StudentID = int.Parse(txtStuID.Text);
                newStudent.FirstName = txtFirstName.Text;
                newStudent.LastName = txtLastName.Text;
                newStudent.Address = txtAddress.Text;
                newStudent.GPA = double.Parse(txtGPA.Text);
                newStudent.Monthofadmission = (Monthofadmission)(comboMonth.SelectedIndex + 1);
                StuData.Students.Add(newStudent);
                MessageBox.Show("New student added to records!");
            }
        }

        private void txtStuID_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (txtStuID.TextLength != 0) //data is entered
            {
                int val;
                if (!int.TryParse(txtStuID.Text, out val))
                {
                    MessageBox.Show("Please enter numbers only.");
                    e.Cancel = true; //keeps focus on same text box
                    txtStuID.Clear();
                }
                else if (int.Parse(txtStuID.Text) <= 0)
                {
                    MessageBox.Show("Enter non negative number:");
                    e.Cancel = true;
                    txtStuID.Clear();
                }

            }
        }

       

        private void txtGPA_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (txtGPA.TextLength != 0) //data is entered
            {
                double val;
                if (!double.TryParse(txtGPA.Text, out val))
                {
                    MessageBox.Show("Please enter numbers only.");
                    e.Cancel = true; //keeps focus on same text box
                    txtGPA.Clear();
                }
                else if(double.Parse(txtGPA.Text) <= 0)
                {
                    MessageBox.Show("Enter non negative number:");
                    e.Cancel = true;
                    txtGPA.Clear();
                }

            }
        }
    }
}