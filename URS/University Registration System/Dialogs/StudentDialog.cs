    using System;
    using System.Windows.Forms;
    using University_Registration_System.Models;

    namespace University_Registration_System.Dialogs
    {
        public partial class StudentDialog : Form
        {
            // This is the object that will be passed back to the main form
            public Student Result { get; private set; }

            public StudentDialog()
            {
                InitializeComponent();
            }

            // Constructor for editing an existing student
            public StudentDialog(Student s) : this()
            {
                txtStudentNo.Text = s.StudentNo;
                txtFullName.Text = s.FullName;
                txtCourse.Text = s.Course;
                // Ensure the value is within the Min/Max range of your control
                numYearLevel.Value = s.YearLevel >= 1 ? s.YearLevel : 1;
                numGPA.Value = (decimal)s.GPA;
                Result = s;
            }

            private void BtnOk_Click(object sender, EventArgs e)
            {
                // 1. Validation
                if (string.IsNullOrWhiteSpace(txtStudentNo.Text)) { MessageBox.Show("Student No is required"); return; }
                if (string.IsNullOrWhiteSpace(txtFullName.Text)) { MessageBox.Show("Full Name is required"); return; }

                // 2. Initialize Result if this is a NEW student
                if (Result == null) Result = new Student();

                // 3. Map UI values to the Result object
                Result.StudentNo = txtStudentNo.Text.Trim();
                Result.FullName = txtFullName.Text.Trim();
                Result.Course = txtCourse.Text.Trim();
                Result.YearLevel = (int)numYearLevel.Value;

                // FIX: Changed _student to Result and kept the (double) cast
                Result.GPA = (double)numGPA.Value;

                // 4. Close and return
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }