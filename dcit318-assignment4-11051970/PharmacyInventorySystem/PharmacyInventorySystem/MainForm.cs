using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace PharmacyInventorySystem
{
    public partial class MainForm : Form
    {
        private string connectionString;

        public MainForm()
        {
            InitializeComponent();
            connectionString = ConfigurationManager.ConnectionStrings["PharmacyDB"].ConnectionString;
        }

        // Add Medicine button
        private void btnAddMedicine_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtName.Text.Trim();
                string category = txtCategory.Text.Trim();
                decimal price;
                int quantity;

                if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(category) ||
                    !decimal.TryParse(txtPrice.Text, out price) ||
                    !int.TryParse(txtQuantity.Text, out quantity))
                {
                    MessageBox.Show("Please enter valid medicine details.");
                    return;
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("AddMedicine", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@Category", category);
                    cmd.Parameters.AddWithValue("@Price", price);
                    cmd.Parameters.AddWithValue("@Quantity", quantity);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }

                MessageBox.Show("Medicine added successfully!");
                LoadMedicines(); // Refresh DataGridView
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding medicine: " + ex.Message);
            }
        }

        // Load all medicines into DataGridView
        private void LoadMedicines()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Medicines", conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvMedicines.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading medicines: " + ex.Message);
            }
        }

        // Search button
        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                string searchTerm = txtSearch.Text.Trim();
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("SearchMedicine", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@SearchTerm", searchTerm);

                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvMedicines.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching medicines: " + ex.Message);
            }
        }

        // Update Stock button
        private void btnUpdateStock_Click(object sender, EventArgs e)
        {
            try
            {
                int medicineId, quantity;
                if (!int.TryParse(txtQuantity.Text, out quantity) || dgvMedicines.CurrentRow == null)
                {
                    MessageBox.Show("Select a medicine and enter a valid quantity.");
                    return;
                }

                medicineId = Convert.ToInt32(dgvMedicines.CurrentRow.Cells["MedicineID"].Value);

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("UpdateStock", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MedicineID", medicineId);
                    cmd.Parameters.AddWithValue("@Quantity", quantity);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Stock updated successfully!");
                LoadMedicines();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating stock: " + ex.Message);
            }
        }

        // Record Sale button
        private void btnRecordSale_Click(object sender, EventArgs e)
        {
            try
            {
                int medicineId, quantitySold;
                if (!int.TryParse(txtQuantity.Text, out quantitySold) || dgvMedicines.CurrentRow == null)
                {
                    MessageBox.Show("Select a medicine and enter a valid quantity.");
                    return;
                }

                medicineId = Convert.ToInt32(dgvMedicines.CurrentRow.Cells["MedicineID"].Value);

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("RecordSale", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MedicineID", medicineId);
                    cmd.Parameters.AddWithValue("@QuantitySold", quantitySold);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Sale recorded successfully!");
                LoadMedicines();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error recording sale: " + ex.Message);
            }
        }

        // View All button
        private void btnViewAll_Click(object sender, EventArgs e)
        {
            LoadMedicines();
        }
    }
}
