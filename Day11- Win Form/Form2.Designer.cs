namespace Day11__Win_Form
{
    partial class StudentListForm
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
            labelSearch = new Label();
            textBoxSearch = new TextBox();
            buttonSearch = new Button();
            buttonShowAll = new Button();
            listBoxStudents = new ListBox();
            buttonDelete = new Button();
            buttonDetails = new Button();
            buttonBack = new Button();
            SuspendLayout();
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Location = new Point(30, 20);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(112, 20);
            labelTitle.Text = "Student List";
            // 
            // labelSearch
            // 
            labelSearch.AutoSize = true;
            labelSearch.Location = new Point(30, 60);
            labelSearch.Name = "labelSearch";
            labelSearch.Size = new Size(104, 20);
            labelSearch.Text = "Search name:";
            // 
            // textBoxSearch
            // 
            textBoxSearch.Location = new Point(140, 57);
            textBoxSearch.Name = "textBoxSearch";
            textBoxSearch.Size = new Size(220, 27);
            // 
            // buttonSearch
            // 
            buttonSearch.Location = new Point(370, 55);
            buttonSearch.Name = "buttonSearch";
            buttonSearch.Size = new Size(90, 30);
            buttonSearch.Text = "Search";
            buttonSearch.UseVisualStyleBackColor = true;
            buttonSearch.Click += buttonSearch_Click;
            // 
            // buttonShowAll
            // 
            buttonShowAll.Location = new Point(470, 55);
            buttonShowAll.Name = "buttonShowAll";
            buttonShowAll.Size = new Size(100, 30);
            buttonShowAll.Text = "Show All";
            buttonShowAll.UseVisualStyleBackColor = true;
            buttonShowAll.Click += buttonShowAll_Click;
            // 
            // listBoxStudents
            // 
            listBoxStudents.FormattingEnabled = true;
            listBoxStudents.ItemHeight = 20;
            listBoxStudents.Location = new Point(30, 100);
            listBoxStudents.Name = "listBoxStudents";
            listBoxStudents.Size = new Size(540, 204);
            listBoxStudents.DoubleClick += listBoxStudents_DoubleClick;
            // 
            // buttonDelete
            // 
            buttonDelete.Location = new Point(30, 325);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(120, 38);
            buttonDelete.Text = "Delete";
            buttonDelete.UseVisualStyleBackColor = true;
            buttonDelete.Click += buttonDelete_Click;
            // 
            // buttonDetails
            // 
            buttonDetails.Location = new Point(190, 325);
            buttonDetails.Name = "buttonDetails";
            buttonDetails.Size = new Size(150, 38);
            buttonDetails.Text = "Show Details";
            buttonDetails.UseVisualStyleBackColor = true;
            buttonDetails.Click += buttonDetails_Click;
            // 
            // buttonBack
            // 
            buttonBack.Location = new Point(420, 325);
            buttonBack.Name = "buttonBack";
            buttonBack.Size = new Size(150, 38);
            buttonBack.Text = "Back to Main";
            buttonBack.UseVisualStyleBackColor = true;
            buttonBack.Click += buttonBack_Click;
            // 
            // StudentListForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(620, 390);
            Controls.Add(labelTitle);
            Controls.Add(labelSearch);
            Controls.Add(textBoxSearch);
            Controls.Add(buttonSearch);
            Controls.Add(buttonShowAll);
            Controls.Add(listBoxStudents);
            Controls.Add(buttonDelete);
            Controls.Add(buttonDetails);
            Controls.Add(buttonBack);
            Name = "StudentListForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Student List";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelTitle;
        private Label labelSearch;
        private TextBox textBoxSearch;
        private Button buttonSearch;
        private Button buttonShowAll;
        private ListBox listBoxStudents;
        private Button buttonDelete;
        private Button buttonDetails;
        private Button buttonBack;
    }
}
