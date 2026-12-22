namespace Day11__Win_Form
{
    partial class StudentDetailsForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Windows Forms Designer code

        private void InitializeComponent()
        {
            labelTitle = new Label();
            labelId = new Label();
            labelName = new Label();
            labelDepartment = new Label();
            labelGender = new Label();
            labelIdValue = new Label();
            labelNameValue = new Label();
            labelDepartmentValue = new Label();
            labelGenderValue = new Label();
            SuspendLayout();
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Location = new Point(30, 25);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(127, 20);
            labelTitle.Text = "Student Details";
            // 
            // labelId
            // 
            labelId.AutoSize = true;
            labelId.Location = new Point(40, 80);
            labelId.Name = "labelId";
            labelId.Size = new Size(27, 20);
            labelId.Text = "ID:";
            // 
            // labelIdValue
            // 
            labelIdValue.AutoSize = true;
            labelIdValue.Location = new Point(170, 80);
            labelIdValue.Name = "labelIdValue";
            labelIdValue.Size = new Size(0, 20);
            // 
            // labelName
            // 
            labelName.AutoSize = true;
            labelName.Location = new Point(40, 125);
            labelName.Name = "labelName";
            labelName.Size = new Size(52, 20);
            labelName.Text = "Name:";
            // 
            // labelNameValue
            // 
            labelNameValue.AutoSize = true;
            labelNameValue.Location = new Point(170, 125);
            labelNameValue.Name = "labelNameValue";
            labelNameValue.Size = new Size(0, 20);
            // 
            // labelDepartment
            // 
            labelDepartment.AutoSize = true;
            labelDepartment.Location = new Point(40, 170);
            labelDepartment.Name = "labelDepartment";
            labelDepartment.Size = new Size(91, 20);
            labelDepartment.Text = "Department:";
            // 
            // labelDepartmentValue
            // 
            labelDepartmentValue.AutoSize = true;
            labelDepartmentValue.Location = new Point(170, 170);
            labelDepartmentValue.Name = "labelDepartmentValue";
            labelDepartmentValue.Size = new Size(0, 20);
            // 
            // labelGender
            // 
            labelGender.AutoSize = true;
            labelGender.Location = new Point(40, 215);
            labelGender.Name = "labelGender";
            labelGender.Size = new Size(60, 20);
            labelGender.Text = "Gender:";
            // 
            // labelGenderValue
            // 
            labelGenderValue.AutoSize = true;
            labelGenderValue.Location = new Point(170, 215);
            labelGenderValue.Name = "labelGenderValue";
            labelGenderValue.Size = new Size(0, 20);
            // 
            // StudentDetailsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(450, 280);
            Controls.Add(labelTitle);
            Controls.Add(labelId);
            Controls.Add(labelIdValue);
            Controls.Add(labelName);
            Controls.Add(labelNameValue);
            Controls.Add(labelDepartment);
            Controls.Add(labelDepartmentValue);
            Controls.Add(labelGender);
            Controls.Add(labelGenderValue);
            Name = "StudentDetailsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Student Details";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelTitle;
        private Label labelId;
        private Label labelName;
        private Label labelDepartment;
        private Label labelGender;
        private Label labelIdValue;
        private Label labelNameValue;
        private Label labelDepartmentValue;
        private Label labelGenderValue;
    }
}

