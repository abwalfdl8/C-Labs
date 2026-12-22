using System;
using System.Windows.Forms;

namespace Day11__Win_Form
{
    public partial class AddStudentForm : Form
    {
        private MainForm? _mainForm;

        // The empty constructor is used by the Windows Forms Designer.
        public AddStudentForm()
        {
            InitializeComponent();
        }

        public AddStudentForm(MainForm mainForm) : this()
        {
            _mainForm = mainForm;

            // Show the same Main form when this form is closed.
            FormClosed += (sender, e) => _mainForm?.Show();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBoxId.Text, out int id) || id <= 0)
            {
                MessageBox.Show("Enter a valid positive ID.");
                return;
            }

            if (string.IsNullOrWhiteSpace(textBoxName.Text))
            {
                MessageBox.Show("Enter the student name.");
                return;
            }

            if (comboBoxDepartment.SelectedItem == null)
            {
                MessageBox.Show("Choose a department.");
                return;
            }

            if (!radioButtonMale.Checked && !radioButtonFemale.Checked)
            {
                MessageBox.Show("Choose the student gender.");
                return;
            }

            // Do not add two students with the same ID.
            foreach (Student savedStudent in StudentRepository.Students)
            {
                if (savedStudent.ID == id)
                {
                    MessageBox.Show("This ID is already used.");
                    return;
                }
            }

            enGender gender = radioButtonMale.Checked
                ? enGender.Male
                : enGender.Female;

            Student student = new Student
            {
                ID = id,
                Name = textBoxName.Text.Trim(),
                Department = comboBoxDepartment.SelectedItem.ToString() ?? "",
                Gender = gender
            };

            // Save the student in the shared list.
            StudentRepository.Students.Add(student);

            MessageBox.Show("Student added.");
            Close();
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            // Closing this form shows the same Main form again.
            Close();
        }
    }
}

