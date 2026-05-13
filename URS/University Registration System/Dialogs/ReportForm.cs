using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using University_Registration_System.Repository;

namespace University_Registration_System.Dialogs
{
    public partial class ReportForm : Form
    {
        private readonly InMemoryRepository _repo;
        // Fields used for printing
        private System.Collections.Generic.List<Models.Student> _printStudents;
        private int _currentPrintStudentIndex = 0;

        public ReportForm(InMemoryRepository repo)
        {
            InitializeComponent();
            _repo = repo;

            // --- PART OF NO. 2 ---
            // We call this so the ComboBox has items the moment the window opens
            InitializeFilters();

            // Wire events for filtering and printing
            cboFilterCourse.SelectedIndexChanged += cmbProgramFilter_SelectedIndexChanged;
            button1.Click += button1_Click;
            printDocument1.PrintPage += printDocument1_PrintPage;
            printPreviewDialog1.Document = printDocument1;

            // Populate initial grid
            cmbProgramFilter_SelectedIndexChanged(this, EventArgs.Empty);
        }

        // ==========================================
        // CODE FOR NO. 2: INITIALIZING THE DROPDOWN
        // ==========================================
        private void InitializeFilters()
        {
            cboFilterCourse.Items.Clear();
            cboFilterCourse.Items.Add("All Programs");
            cboFilterCourse.Items.Add("BSIT");
            cboFilterCourse.Items.Add("BSCS");
            cboFilterCourse.SelectedIndex = 0; // Starts at 'All Programs'
        }

        // ==========================================
        // CODE FOR NO. 3: THE FILTERING LOGIC
        // ==========================================
        private void cmbProgramFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedProgram = cboFilterCourse.SelectedItem.ToString();

            ConfigureReportGrid();

            var filteredList = _repo.Students.AsEnumerable();

            if (selectedProgram != "All Programs")
            {
                // This checks the 'Course' property of your Student objects
                filteredList = filteredList.Where(s => s.Course?.Equals(selectedProgram, StringComparison.OrdinalIgnoreCase) == true);
            }

            dgvReport.DataSource = filteredList.OrderBy(s => s.StudentId).ToList();
            ApplyReportStyle();
        }

        // Button click to show print preview
        private void button1_Click(object sender, EventArgs e)
        {
            // Prepare list according to selected filter
            string selectedProgram = cboFilterCourse.SelectedItem?.ToString() ?? "All Programs";
            var filtered = _repo.Students.AsEnumerable();
            if (selectedProgram != "All Programs")
            {
                // Null-safe comparison so we don't call Equals on a null Course
                filtered = filtered.Where(s => s.Course?.Equals(selectedProgram, StringComparison.OrdinalIgnoreCase) == true);
            }

            _printStudents = filtered.OrderBy(s => s.StudentId).ToList();
            _currentPrintStudentIndex = 0;

            // Show preview
            try
            {
                printPreviewDialog1.Width = 900;
                printPreviewDialog1.Height = 700;
                printPreviewDialog1.ShowDialog(this);
            }
            catch
            {
                // ignore preview errors for now
            }
        }

        // PrintPage handler draws the enrollment report
        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            var g = e.Graphics;
            var left = e.MarginBounds.Left;
            var top = e.MarginBounds.Top;
            int x = left;
            int y = top;

            using (var headerFont = new Font("Arial", 14, FontStyle.Bold))
            using (var subFont = new Font("Arial", 10, FontStyle.Regular))
            using (var boldFont = new Font("Arial", 10, FontStyle.Bold))
            {
                // Title
                g.DrawString("Asdana Polytechnic University", headerFont, Brushes.Black, x, y);
                y += (int)headerFont.GetHeight(g) + 6;
                g.DrawString("Enrollment Report", boldFont, Brushes.Black, x, y);
                y += (int)boldFont.GetHeight(g) + 8;

                // Print filter info and date
                string filter = cboFilterCourse.SelectedItem?.ToString() ?? "All Programs";
                g.DrawString($"Program: {filter}", subFont, Brushes.Black, x, y);
                y += (int)subFont.GetHeight(g) + 4;
                g.DrawString($"Generated: {System.DateTime.Now}", subFont, Brushes.Black, x, y);
                y += (int)subFont.GetHeight(g) + 12;

                // If no data
                if (_printStudents == null || !_printStudents.Any())
                {
                    g.DrawString("No students found.", subFont, Brushes.Black, x, y);
                    e.HasMorePages = false;
                    return;
                }

                // Line height estimation
                int lineHeight = (int)subFont.GetHeight(g) + 4;

                // Iterate students starting from the last printed index
                while (_currentPrintStudentIndex < _printStudents.Count)
                {
                    var s = _printStudents[_currentPrintStudentIndex];

                    // If not enough space for at least one student line, break to next page
                    if (y + lineHeight * 2 > e.MarginBounds.Bottom)
                    {
                        break;
                    }

                    // Print student header
                    g.DrawString($"{s.StudentId} - {s.FullName} ({s.Course})", boldFont, Brushes.Black, x, y);
                    y += lineHeight;

                    // Get enrolled registrations for this student
                    var regs = _repo.Registrations.Where(r => r.StudentId == s.StudentId && string.Equals(r.Status, "Enrolled", System.StringComparison.OrdinalIgnoreCase)).ToList();
                    if (!regs.Any())
                    {
                        g.DrawString("   (No enrolled subjects)", subFont, Brushes.Black, x + 12, y);
                        y += lineHeight;
                    }
                    else
                    {
                        foreach (var r in regs)
                        {
                            var offering = _repo.Offerings.FirstOrDefault(o => o.OfferingId == r.OfferingId);
                            string courseText = "(course info)";
                            if (offering != null)
                            {
                                var course = _repo.Courses.FirstOrDefault(c => c.CourseId == offering.CourseId);
                                if (course != null) courseText = $"{course.CourseCode} - {course.CourseTitle} ({offering.Schedule})";
                                else courseText = $"CourseId {offering.CourseId} ({offering.Schedule})";
                            }
                            g.DrawString($"   - {courseText}", subFont, Brushes.Black, x + 12, y);
                            y += lineHeight;

                            if (y + lineHeight > e.MarginBounds.Bottom) break; // page full
                        }
                    }

                    // Spacer
                    y += 4;
                    _currentPrintStudentIndex++;
                }

                // More pages?
                e.HasMorePages = _currentPrintStudentIndex < _printStudents.Count;
                if (!e.HasMorePages)
                {
                    // reset index so subsequent previews start from beginning
                    _currentPrintStudentIndex = 0;
                }
            }
        }

        // ==========================================
        // HELPER METHODS (To keep it clean)
        // ==========================================
        private void ConfigureReportGrid()
        {
            dgvReport.AutoGenerateColumns = false;
            dgvReport.Columns.Clear();
            dgvReport.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "StudentId", HeaderText = "ID", Width = 50 });
            dgvReport.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "FullName", HeaderText = "Name", Width = 200 });
            dgvReport.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Course", HeaderText = "Program", Width = 100 });
        }

        private void ApplyReportStyle()
        {
            dgvReport.ColumnHeadersDefaultCellStyle.BackColor = Color.SkyBlue;
            dgvReport.EnableHeadersVisualStyles = false;
            dgvReport.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
        }

        // diagnostic - run once to inspect the ComboBox content at runtime
        private void ReportForm_Load(object sender, EventArgs e)
        {
            if (cboFilterCourse == null)
            {
                MessageBox.Show("cboFilterCourse is null — check designer Name property.");
            }
            else
            {
                var items = string.Join(", ", cboFilterCourse.Items.Cast<object>().Select(i => i?.ToString() ?? "<null>"));
                MessageBox.Show($"Items count: {cboFilterCourse.Items.Count}\nSelectedIndex: {cboFilterCourse.SelectedIndex}\nItems: {items}");
            }
        }
    }
}