namespace Day11__Win_Form
{
    partial class AddStudentForm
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
            labelId = new Label();
            labelName = new Label();
            labelDepartment = new Label();
            labelGender = new Label();
            textBoxId = new TextBox();
            textBoxName = new TextBox();
            comboBoxDepartment = new ComboBox();
            radioButtonMale = new RadioButton();
            radioButtonFemale = new RadioButton();
            buttonAdd = new Button();
            buttonBack = new Button();
            SuspendLayout();
            // 
            // labelId
            // 
            labelId.AutoSize = true;
            labelId.Location = new Point(40, 35);
            labelId.Name = "labelId";
            labelId.Size = new Size(27, 20);
            labelId.TabIndex = 10;
            labelId.Text = "ID:";
            // 
            // labelName
            // 
            labelName.AutoSize = true;
            labelName.Location = new Point(40, 85);
            labelName.Name = "labelName";
            labelName.Size = new Size(52, 20);
            labelName.TabIndex = 8;
            labelName.Text = "Name:";
            // 
            // labelDepartment
            // 
            labelDepartment.AutoSize = true;
            labelDepartment.Location = new Point(40, 135);
            labelDepartment.Name = "labelDepartment";
            labelDepartment.Size = new Size(92, 20);
            labelDepartment.TabIndex = 6;
            labelDepartment.Text = "Department:";
            // 
            // labelGender
            // 
            labelGender.AutoSize = true;
            labelGender.Location = new Point(40, 190);
            labelGender.Name = "labelGender";
            labelGender.Size = new Size(60, 20);
            labelGender.TabIndex = 4;
            labelGender.Text = "Gender:";
            // 
            // textBoxId
            // 
            textBoxId.Location = new Point(150, 32);
            textBoxId.Name = "textBoxId";
            textBoxId.Size = new Size(250, 27);
            textBoxId.TabIndex = 9;
            // 
            // textBoxName
            // 
            textBoxName.Location = new Point(150, 82);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(250, 27);
            textBoxName.TabIndex = 7;
            // 
            // comboBoxDepartment
            // 
            comboBoxDepartment.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxDepartment.FormattingEnabled = true;
            comboBoxDepartment.Items.AddRange(new object[] { "Computer Science", "Information Technology", "Information Systems" });
            comboBoxDepartment.Location = new Point(150, 132);
            comboBoxDepartment.Name = "comboBoxDepartment";
            comboBoxDepartment.Size = new Size(250, 28);
            comboBoxDepartment.TabIndex = 5;
            // 
            // radioButtonMale
            // 
            radioButtonMale.AutoSize = true;
            radioButtonMale.Location = new Point(150, 188);
            radioButtonMale.Name = "radioButtonMale";
            radioButtonMale.Size = new Size(63, 24);
            radioButtonMale.TabIndex = 3;
            radioButtonMale.Text = "Male";
            // 
            // radioButtonFemale
            // 
            radioButtonFemale.AutoSize = true;
            radioButtonFemale.Location = new Point(240, 188);
            radioButtonFemale.Name = "radioButtonFemale";
            radioButtonFemale.Size = new Size(78, 24);
            radioButtonFemale.TabIndex = 2;
            radioButtonFemale.Text = "Female";
            // 
            // buttonAdd
            // 
            buttonAdd.Location = new Point(150, 245);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(110, 38);
            buttonAdd.TabIndex = 1;
            buttonAdd.Text = "Add";
            buttonAdd.UseVisualStyleBackColor = true;
            buttonAdd.Click += buttonAdd_Click;
            // 
            // buttonBack
            // 
            buttonBack.Location = new Point(290, 245);
            buttonBack.Name = "buttonBack";
            buttonBack.Size = new Size(110, 38);
            buttonBack.TabIndex = 0;
            buttonBack.Text = "Back";
            buttonBack.UseVisualStyleBackColor = true;
            buttonBack.Click += buttonBack_Click;
            // 
            // AddStudentForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(651, 374);
            Controls.Add(buttonBack);
            Controls.Add(buttonAdd);
            Controls.Add(radioButtonFemale);
            Controls.Add(radioButtonMale);
            Controls.Add(labelGender);
            Controls.Add(comboBoxDepartment);
            Controls.Add(labelDepartment);
            Controls.Add(textBoxName);
            Controls.Add(labelName);
            Controls.Add(textBoxId);
            Controls.Add(labelId);
            Name = "AddStudentForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Add Student";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelId;
        private Label labelName;
        private Label labelDepartment;
        private Label labelGender;
        private TextBox textBoxId;
        private TextBox textBoxName;
        private ComboBox comboBoxDepartment;
        private RadioButton radioButtonMale;
        private RadioButton radioButtonFemale;
        private Button buttonAdd;
        private Button buttonBack;
    }
}

