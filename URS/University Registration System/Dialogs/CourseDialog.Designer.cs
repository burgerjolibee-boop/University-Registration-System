namespace University_Registration_System.Dialogs
{
    partial class CourseDialog
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.NumericUpDown numUnits;
        private System.Windows.Forms.TextBox txtDept;
        private System.Windows.Forms.ComboBox cboPrereq;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblCode;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblUnits;
        private System.Windows.Forms.Label lblDept;
        private System.Windows.Forms.Label lblPrereq;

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
            this.components = new System.ComponentModel.Container();
            this.lblCode = new System.Windows.Forms.Label();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.lblTitle = new System.Windows.Forms.Label();
            this.txtTitle = new System.Windows.Forms.TextBox();
            this.lblUnits = new System.Windows.Forms.Label();
            this.numUnits = new System.Windows.Forms.NumericUpDown();
            this.lblDept = new System.Windows.Forms.Label();
            this.txtDept = new System.Windows.Forms.TextBox();
            this.lblPrereq = new System.Windows.Forms.Label();
            this.cboPrereq = new System.Windows.Forms.ComboBox();
            this.btnOk = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.numUnits)).BeginInit();

            this.Text = "Course";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.ClientSize = new System.Drawing.Size(420, 260);

            // load background if exists
            try
            {
                var imgPath = System.IO.Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "Resources", "bg.png");
                if (System.IO.File.Exists(imgPath))
                {
                    this.BackgroundImage = System.Drawing.Image.FromFile(imgPath);
                    this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
                }
            }
            catch { }

            this.lblCode.Text = "Code:";
            this.lblCode.Location = new System.Drawing.Point(12, 12);
            this.lblCode.AutoSize = true;
            this.txtCode.Location = new System.Drawing.Point(120, 8);
            this.txtCode.Width = 260;

            this.lblTitle.Text = "Title:";
            this.lblTitle.Location = new System.Drawing.Point(12, 44);
            this.lblTitle.AutoSize = true;
            this.txtTitle.Location = new System.Drawing.Point(120, 40);
            this.txtTitle.Width = 260;

            this.lblUnits.Text = "Units:";
            this.lblUnits.Location = new System.Drawing.Point(12, 76);
            this.lblUnits.AutoSize = true;
            this.numUnits.Location = new System.Drawing.Point(120, 72);
            this.numUnits.Minimum = 0;
            this.numUnits.Maximum = 10;
            this.numUnits.Value = 3;

            this.lblDept.Text = "Department:";
            this.lblDept.Location = new System.Drawing.Point(12, 108);
            this.lblDept.AutoSize = true;
            this.txtDept.Location = new System.Drawing.Point(120, 104);
            this.txtDept.Width = 260;

            this.lblPrereq.Text = "Prerequisite:";
            this.lblPrereq.Location = new System.Drawing.Point(12, 140);
            this.lblPrereq.AutoSize = true;
            this.cboPrereq.Location = new System.Drawing.Point(120, 136);
            this.cboPrereq.Width = 260;
            this.cboPrereq.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.btnOk.Text = "OK";
            this.btnOk.Location = new System.Drawing.Point(220, 200);
            this.btnOk.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnOk.Click += new System.EventHandler(this.BtnOk_Click);

            this.btnCancel.Text = "Cancel";
            this.btnCancel.Location = new System.Drawing.Point(308, 200);
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;

            this.Controls.Add(this.lblCode);
            this.Controls.Add(this.txtCode);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.txtTitle);
            this.Controls.Add(this.lblUnits);
            this.Controls.Add(this.numUnits);
            this.Controls.Add(this.lblDept);
            this.Controls.Add(this.txtDept);
            this.Controls.Add(this.lblPrereq);
            this.Controls.Add(this.cboPrereq);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.btnCancel);

            ((System.ComponentModel.ISupportInitialize)(this.numUnits)).EndInit();
        }
    }
}
