using System;
using System.Windows.Forms;

namespace Day11__Win_Form
{
    public partial class StudentListForm : Form
    {
        private MainForm? _mainForm;

        // The empty constructor is used by the Windows Forms Designer.
        public StudentListForm()
        {
            InitializeComponent();
        }

        public StudentListForm(MainForm mainForm) : this()
        {
            _mainForm = mainForm;
            FormClosed += (sender, e) => _mainForm?.Show();

            RefreshStudentList();
        }

        private void RefreshStudentList()
        {
            string searchText = textBoxSearch.Text.Trim();

            listBoxStudents.Items.Clear();

            foreach (Student student in StudentRepository.Students)
            {
                // Show every student, or only names that match the search.
                if (searchText == "" ||
                    student.Name.Contains(searchText, StringComparison.OrdinalIgnoreCase))
                {
                    listBoxStudents.Items.Add(student);
                }
            }
        }

        private void buttonSearch_Click(object sender, EventArgs e)
        {
            RefreshStudentList();

            if (listBoxStudents.Items.Count == 0)
                MessageBox.Show("No students found.");
        }

        private void buttonShowAll_Click(object sender, EventArgs e)
        {
            textBoxSearch.Clear();
            RefreshStudentList();
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (listBoxStudents.SelectedItem is not Student selectedStudent)
            {
                MessageBox.Show("Select a student to delete.");
                return;
            }

            DialogResult answer = MessageBox.Show(
                $"Delete {selectedStudent.Name}?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer == DialogResult.Yes)
            {
                // Remove the student from the shared list.
                StudentRepository.Students.Remove(selectedStudent);
                RefreshStudentList();
            }
        }

        private void buttonDetails_Click(object sender, EventArgs e)
        {
            ShowSelectedStudentDetails();
        }

        private void listBoxStudents_DoubleClick(object sender, EventArgs e)
        {
            ShowSelectedStudentDetails();
        }

        private void ShowSelectedStudentDetails()
        {
            if (listBoxStudents.SelectedItem is not Student selectedStudent)
            {
                MessageBox.Show("Select a student first.");
                return;
            }

            // Pass the selected student to the details form.
            StudentDetailsForm detailsForm = new StudentDetailsForm(selectedStudent, this);
            detailsForm.Show();
            Hide();
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
