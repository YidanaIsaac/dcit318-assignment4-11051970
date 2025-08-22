using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace MedicalAppointmentSystem
{
    public partial class ManageAppointmentsForm : Form
    {
        private string connectionString = "Data Source=.;Initial Catalog=MedicalDB;Integrated Security=True";

        public ManageAppointmentsForm()
        {
            InitializeComponent();
            LoadDoctors();
            LoadPatients();
        }

        private void LoadDoctors()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT DoctorID, FullName FROM Doctors WHERE Availability = 1";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbDoctors.DataSource = dt;
                cmbDoctors.DisplayMember = "FullName";
                cmbDoctors.ValueMember = "DoctorID";
            }
        }

        private void LoadPatients()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT PatientID, FullName FROM Patients";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbPatients.DataSource = dt;
                cmbPatients.DisplayMember = "FullName";
                cmbPatients.ValueMember = "PatientID";
            }
        }

        private void btnSaveAppointment_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "INSERT INTO Appointments (DoctorID, PatientID, AppointmentDate, Notes) VALUES (@DoctorID, @PatientID, @Date, @Notes)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@DoctorID", cmbDoctors.SelectedValue);
                    cmd.Parameters.AddWithValue("@PatientID", cmbPatients.SelectedValue);
                    cmd.Parameters.AddWithValue("@Date", dateTimePickerAppointment.Value);
                    cmd.Parameters.AddWithValue("@Notes", txtNotes.Text);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Appointment booked successfully!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error booking appointment: " + ex.Message);
            }
        }
    }
}
