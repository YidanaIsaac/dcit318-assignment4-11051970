namespace MedicalAppointmentSystem
{
    partial class DoctorListForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dataGridViewDoctors;
        private System.Windows.Forms.Button btnLoadDoctors;

        private void InitializeComponent()
        {
            this.dataGridViewDoctors = new System.Windows.Forms.DataGridView();
            this.btnLoadDoctors = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewDoctors)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridViewDoctors
            // 
            this.dataGridViewDoctors.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewDoctors.Location = new System.Drawing.Point(22, 65);
            this.dataGridViewDoctors.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dataGridViewDoctors.Name = "dataGridViewDoctors";
            this.dataGridViewDoctors.RowHeadersWidth = 51;
            this.dataGridViewDoctors.RowTemplate.Height = 24;
            this.dataGridViewDoctors.Size = new System.Drawing.Size(375, 203);
            this.dataGridViewDoctors.TabIndex = 0;
            // 
            // btnLoadDoctors
            // 
            this.btnLoadDoctors.Location = new System.Drawing.Point(22, 16);
            this.btnLoadDoctors.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnLoadDoctors.Name = "btnLoadDoctors";
            this.btnLoadDoctors.Size = new System.Drawing.Size(112, 32);
            this.btnLoadDoctors.TabIndex = 1;
            this.btnLoadDoctors.Text = "Load Doctors";
            this.btnLoadDoctors.UseVisualStyleBackColor = true;
            this.btnLoadDoctors.Click += new System.EventHandler(this.btnLoadDoctors_Click);
            // 
            // DoctorListForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(443, 344);
            this.Controls.Add(this.btnLoadDoctors);
            this.Controls.Add(this.dataGridViewDoctors);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "DoctorListForm";
            this.Text = "Doctors";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewDoctors)).EndInit();
            this.ResumeLayout(false);

        }
    }
}
