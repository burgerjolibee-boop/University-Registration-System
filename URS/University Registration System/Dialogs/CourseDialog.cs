using System;
using System.Windows.Forms;
using University_Registration_System.Models;
using static System.Runtime.CompilerServices.RuntimeHelpers;

namespace University_Registration_System.Dialogs
{
    public partial class CourseDialog : Form
    {
        public Course Result { get; private set; }

        public CourseDialog()
        {
            InitializeComponent();
        }

        public CourseDialog(Course c, System.Collections.Generic.List<Course> courses) : this()
        {
            // populate prereq list first
            cboPrereq.DataSource = null;
            var list = new System.Collections.Generic.List<object>();
            list.Add(new { Id = (int?)null, Display = "(none)" });
            foreach (var x in courses)
            {
                list.Add(new { Id = (int?)x.CourseId, Display = x.CourseCode + " - " + x.CourseTitle });
            }
            cboPrereq.DisplayMember = "Display";
            cboPrereq.ValueMember = "Id";
            cboPrereq.DataSource = list;

            txtCode.Text = c.CourseCode;
            txtTitle.Text = c.CourseTitle;
            numUnits.Value = c.Units;
            txtDept.Text = c.Department;
            if (c.PrerequisiteId.HasValue)
                cboPrereq.SelectedValue = c.PrerequisiteId.Value;
            Result = c;
        }
        private void BtnOk_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCode.Text)) { MessageBox.Show("Course code required"); return; }
            if (string.IsNullOrWhiteSpace(txtTitle.Text)) { MessageBox.Show("Course title required"); return; }

            if (Result == null) Result = new Course();
            Result.CourseCode = txtCode.Text.Trim();
            Result.CourseTitle = txtTitle.Text.Trim();
            Result.Units = (int)numUnits.Value;
            Result.Department = txtDept.Text.Trim();
            if (cboPrereq.SelectedItem != null)
            {
                var val = cboPrereq.SelectedValue as int?;
                Result.PrerequisiteId = val;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}