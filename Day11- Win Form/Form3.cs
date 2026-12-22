using System;
using System.Windows.Forms;

namespace Day11__Win_Form
{
    public partial class StudentDetailsForm : Form
    {
        // The empty constructor is used by the Windows Forms Designer.
        public StudentDetailsForm()
        {
            InitializeComponent();
        }

        public StudentDetailsForm(Student student, StudentListForm listForm) : this()
        {
            labelIdValue.Text = student.ID.ToString();
            labelNameValue.Text = student.Name;
            labelDepartmentValue.Text = student.Department;
            labelGenderValue.Text = student.Gender.ToString();

            // Return to the same list form when details are closed.
            FormClosed += (sender, e) => listForm.Show();
        }
    }
}


