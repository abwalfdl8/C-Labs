using System;
using System.Windows.Forms;

namespace Day11__Win_Form
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Open the Add form and pass this Main form to it.
            AddStudentForm addForm = new AddStudentForm(this);
            addForm.Show();
            Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Open the list form and pass this Main form to it.
            StudentListForm listForm = new StudentListForm(this);
            listForm.Show();
            Hide();
        }
    }
}


