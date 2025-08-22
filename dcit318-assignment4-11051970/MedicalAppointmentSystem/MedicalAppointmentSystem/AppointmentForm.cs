using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace MedicalAppointmentSystem
{
    public partial class AppointmentForm : Form
    {
        private string connectionString = "Data Source=.;Initial Catalog=MedicalDB;Integrated Security=True";

        public AppointmentForm()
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
                SqlDataAdapter da = new SqlDataAdapter("SELECT DoctorID, FullName FROM Doctors WHERE Availability = 1", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                comboBoxDoctors.DataSource = dt;
                comboBoxDoctors.DisplayMember = "FullName";
                comboBoxDoctors.ValueMember = "DoctorID";
            }
        }

        private void LoadPatients()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT PatientID, FullName FROM Patients", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                comboBoxPatients.DataSource = dt;
                comboBoxPatients.DisplayMember = "FullName";
                comboBoxPatients.ValueMember = "PatientID";
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = "INSERT INTO Appointments (DoctorID, PatientID, AppointmentDate, Notes) " +
                                   "VALUES (@DoctorID, @PatientID, @AppointmentDate, @Notes)";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@DoctorID", (int)comboBoxDoctors.SelectedValue);
                    cmd.Parameters.AddWithValue("@PatientID", (int)comboBoxPatients.SelectedValue);
                    cmd.Parameters.AddWithValue("@AppointmentDate", dateTimePickerAppointment.Value);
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
