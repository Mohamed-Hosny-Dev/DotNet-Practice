using System;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;

namespace MaritimeShippingApp.Forms
{
    public partial class VesselForm : Form
    {
        private string connectionString = "Data Source=localhost;Initial Catalog=MaritimeShipping;Integrated Security=True";
        public VesselForm()
        {
            InitializeComponent();
        }

        private void VesselForm_Load(object sender, EventArgs e)
        {
            LoadVessels();
            dataGridViewVessels.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewVessels.ScrollBars = ScrollBars.Both;
        }

        private void LoadVessels()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT *FROM Vessel";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridViewVessels.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading vessels: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddVessel_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtVesselID.Text) || 
                    string.IsNullOrWhiteSpace(txtRegistration.Text) ||
                    string.IsNullOrWhiteSpace(txtWeightCapacity.Text) ||
                    string.IsNullOrWhiteSpace(txtFuelEfficiency.Text))
                {
                    MessageBox.Show("Please fill all fields", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    
                    string query = "INSERT INTO Vessel (vessel_id, registration, weight_capacity, fuel_efficiency) VALUES (@vessel_id, @registration, @weight_capacity, @fuel_efficiency)";
                    
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@vessel_id", int.Parse(txtVesselID.Text));
                        command.Parameters.AddWithValue("@registration", txtRegistration.Text);
                        command.Parameters.AddWithValue("@weight_capacity", decimal.Parse(txtWeightCapacity.Text));
                        command.Parameters.AddWithValue("@fuel_efficiency", decimal.Parse(txtFuelEfficiency.Text));
                        
                        command.ExecuteNonQuery();
                        MessageBox.Show("Vessel added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearFields();
                        LoadVessels();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding vessel: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdateVessel_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtVesselID.Text))
                {
                    MessageBox.Show("Please select a vessel to update", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    
                    string query = "UPDATE Vessel SET registration=@registration, weight_capacity=@weight_capacity, fuel_efficiency=@fuel_efficiency WHERE vessel_id=@vessel_id";
                    
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@vessel_id", int.Parse(txtVesselID.Text));
                        command.Parameters.AddWithValue("@registration", txtRegistration.Text);
                        command.Parameters.AddWithValue("@weight_capacity", decimal.Parse(txtWeightCapacity.Text));
                        command.Parameters.AddWithValue("@fuel_efficiency", decimal.Parse(txtFuelEfficiency.Text));
                        
                        int rowsAffected = command.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Vessel updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearFields();
                            LoadVessels();
                        }
                        else
                        {
                            MessageBox.Show("Vessel not found", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating vessel: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteVessel_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtVesselID.Text))
                {
                    MessageBox.Show("Please select a vessel to delete", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult result = MessageBox.Show("Are you sure you want to delete this vessel?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result != DialogResult.Yes)
                    return;

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    
                    string query = "DELETE FROM Vessel WHERE vessel_id=@vessel_id";
                    
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@vessel_id", int.Parse(txtVesselID.Text));
                        
                        int rowsAffected = command.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Vessel deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearFields();
                            LoadVessels();
                        }
                        else
                        {
                            MessageBox.Show("Vessel not found", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting vessel: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridViewVessels_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridViewVessels.Rows[e.RowIndex];
                txtVesselID.Text = row.Cells["vessel_id"].Value.ToString();
                txtRegistration.Text = row.Cells["registration"].Value.ToString();
                txtWeightCapacity.Text = row.Cells["weight_capacity"].Value.ToString();
                txtFuelEfficiency.Text = row.Cells["fuel_efficiency"].Value.ToString();
            }
        }

        private void ClearFields()
        {
            txtVesselID.Clear();
            txtRegistration.Clear();
            txtWeightCapacity.Clear();
            txtFuelEfficiency.Clear();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
    }
}
