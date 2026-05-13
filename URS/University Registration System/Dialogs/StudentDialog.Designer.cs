namespace University_Registration_System.Dialogs
{
    partial class StudentDialog
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblNo;
        private System.Windows.Forms.TextBox txtStudentNo; // Renamed to match model
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtFullName;  // Renamed to match model
        private System.Windows.Forms.Label lblCourse;
        private System.Windows.Forms.TextBox txtCourse;    // Renamed to match model
        private System.Windows.Forms.Label lblYear;
        private System.Windows.Forms.NumericUpDown numYearLevel; // Renamed to match model
        private System.Windows.Forms.Label lblGPA;
        private System.Windows.Forms.NumericUpDown numGPA; // Renamed to match model
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblNo = new System.Windows.Forms.Label();
            this.txtStudentNo = new System.Windows.Forms.TextBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.lblCourse = new System.Windows.Forms.Label();
            this.txtCourse = new System.Windows.Forms.TextBox();
            this.lblYear = new System.Windows.Forms.Label();
            this.numYearLevel = new System.Windows.Forms.NumericUpDown();
            this.lblGPA = new System.Windows.Forms.Label();
            this.numGPA = new System.Windows.Forms.NumericUpDown();
            this.btnOk = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.numYearLevel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGPA)).BeginInit();
            this.SuspendLayout();

            // Form Settings
            this.Text = "Student Information";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.ClientSize = new System.Drawing.Size(420, 240);

            // Student Number
            this.lblNo.Text = "Student No:";
            this.lblNo.Location = new System.Drawing.Point(12, 12);
            this.lblNo.AutoSize = true;
            this.txtStudentNo.Location = new System.Drawing.Point(120, 8);
            this.txtStudentNo.Width = 260;

            // Full Name
            this.lblName.Text = "Full Name:";
            this.lblName.Location = new System.Drawing.Point(12, 44);
            this.lblName.AutoSize = true;
            this.txtFullName.Location = new System.Drawing.Point(120, 40);
            this.txtFullName.Width = 260;

            // Course / Program
            this.lblCourse.Text = "Course:";
            this.lblCourse.Location = new System.Drawing.Point(12, 76);
            this.lblCourse.AutoSize = true;
            this.txtCourse.Location = new System.Drawing.Point(120, 72);
            this.txtCourse.Width = 260;

            // Year Level
            this.lblYear.Text = "Year Level:";
            this.lblYear.Location = new System.Drawing.Point(12, 108);
            this.lblYear.AutoSize = true;
            this.numYearLevel.Location = new System.Drawing.Point(120, 104);
            this.numYearLevel.Minimum = 1;
            this.numYearLevel.Maximum = 8;

            // GPA
            this.lblGPA.Text = "GPA:";
            this.lblGPA.Location = new System.Drawing.Point(12, 140);
            this.lblGPA.AutoSize = true;
            this.numGPA.Location = new System.Drawing.Point(120, 136);
            this.numGPA.Minimum = 0;
            this.numGPA.Maximum = 5;
            this.numGPA.DecimalPlaces = 2;
            this.numGPA.Increment = 0.01M;

            // Buttons
            this.btnOk.Text = "OK";
            this.btnOk.Location = new System.Drawing.Point(220, 180);
            this.btnOk.DialogResult = System.Windows.Forms.DialogResult.OK;

            this.btnCancel.Text = "Cancel";
            this.btnCancel.Location = new System.Drawing.Point(308, 180);
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;

            // Add Controls
            this.Controls.Add(this.lblNo);
            this.Controls.Add(this.txtStudentNo);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtFullName);
            this.Controls.Add(this.lblCourse);
            this.Controls.Add(this.txtCourse);
            this.Controls.Add(this.lblYear);
            this.Controls.Add(this.numYearLevel);
            this.Controls.Add(this.lblGPA);
            this.Controls.Add(this.numGPA);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.btnCancel);

            ((System.ComponentModel.ISupportInitialize)(this.numYearLevel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGPA)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}