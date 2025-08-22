namespace MedicalAppointmentSystem
{
    partial class AppointmentForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.ComboBox comboBoxDoctors;
        private System.Windows.Forms.ComboBox comboBoxPatients;
        private System.Windows.Forms.DateTimePicker dateTimePickerAppointment;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Label lblDoctor;
        private System.Windows.Forms.Label lblPatient;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Label lblNotes;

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
            this.comboBoxDoctors = new System.Windows.Forms.ComboBox();
            this.comboBoxPatients = new System.Windows.Forms.ComboBox();
            this.dateTimePickerAppointment = new System.Windows.Forms.DateTimePicker();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.lblDoctor = new System.Windows.Forms.Label();
            this.lblPatient = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.lblNotes = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // comboBoxDoctors
            // 
            this.comboBoxDoctors.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxDoctors.Location = new System.Drawing.Point(150, 30);
            this.comboBoxDoctors.Name = "comboBoxDoctors";
            this.comboBoxDoctors.Size = new System.Drawing.Size(200, 24);
            // 
            // comboBoxPatients
            // 
            this.comboBoxPatients.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxPatients.Location = new System.Drawing.Point(150, 70);
            this.comboBoxPatients.Name = "comboBoxPatients";
            this.comboBoxPatients.Size = new System.Drawing.Size(200, 24);
            // 
            // dateTimePickerAppointment
            // 
            this.dateTimePickerAppointment.Location = new System.Drawing.Point(150, 110);
            this.dateTimePickerAppointment.Name = "dateTimePickerAppointment";
            this.dateTimePickerAppointment.Size = new System.Drawing.Size(200, 22);
            // 
            // txtNotes
            // 
            this.txtNotes.Location = new System.Drawing.Point(150, 150);
            this.txtNotes.Multiline = true;
            this.txtNotes.Size = new System.Drawing.Size(200, 80);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(150, 250);
            this.btnSave.Size = new System.Drawing.Size(100, 30);
            this.btnSave.Text = "Book";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // Labels
            // 
            this.lblDoctor.Text = "Doctor:";
            this.lblDoctor.Location = new System.Drawing.Point(30, 30);
            this.lblPatient.Text = "Patient:";
            this.lblPatient.Location = new System.Drawing.Point(30, 70);
            this.lblDate.Text = "Date:";
            this.lblDate.Location = new System.Drawing.Point(30, 110);
            this.lblNotes.Text = "Notes:";
            this.lblNotes.Location = new System.Drawing.Point(30, 150);
            // 
            // AppointmentForm
            // 
            this.ClientSize = new System.Drawing.Size(400, 320);
            this.Controls.Add(this.lblDoctor);
            this.Controls.Add(this.comboBoxDoctors);
            this.Controls.Add(this.lblPatient);
            this.Controls.Add(this.comboBoxPatients);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.dateTimePickerAppointment);
            this.Controls.Add(this.lblNotes);
            this.Controls.Add(this.txtNotes);
            this.Controls.Add(this.btnSave);
            this.Text = "Book Appointment";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
