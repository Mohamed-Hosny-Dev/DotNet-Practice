using System;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;

namespace MaritimeShippingApp.Forms
{
    public partial class VoyageForm : Form
    {
        private string connectionString = "Data Source=localhost;Initial Catalog=MaritimeShipping;Integrated Security=True";
        public VoyageForm()
        {
            InitializeComponent();
        }

        private void VoyageForm_Load(object sender, EventArgs e)
        {
            LoadVoyages();
            dataGridViewVoyages.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewVoyages.ScrollBars = ScrollBars.Both;
        }

        private void LoadVoyages()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT *FROM Voyage";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridViewVoyages.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading voyages: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddVoyage_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtVoyageID.Text) || 
                    string.IsNullOrWhiteSpace(txtVesselID.Text) ||
                    string.IsNullOrWhiteSpace(txtOriginPortID.Text) ||
                    string.IsNullOrWhiteSpace(txtDestinationPortID.Text) ||
                    string.IsNullOrWhiteSpace(txtDepartureDate.Text) ||
                    string.IsNullOrWhiteSpace(txtArrivalDate.Text))
                {
                    MessageBox.Show("Please fill all fields", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    
                    string query = "INSERT INTO Voyage (voyage_id, vessel_id, port_id, Por_port_id, departure_date, arrival_date) VALUES (@voyage_id, @vessel_id, @port_id, @por_port_id, @departure_date, @arrival_date)";
                    
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@voyage_id", int.Parse(txtVoyageID.Text));
                        command.Parameters.AddWithValue("@vessel_id", int.Parse(txtVesselID.Text));
                        command.Parameters.AddWithValue("@port_id", int.Parse(txtOriginPortID.Text));
                        command.Parameters.AddWithValue("@por_port_id", int.Parse(txtDestinationPortID.Text));
                        command.Parameters.AddWithValue("@departure_date", DateTime.Parse(txtDepartureDate.Text));
                        command.Parameters.AddWithValue("@arrival_date", DateTime.Parse(txtArrivalDate.Text));
                        
                        command.ExecuteNonQuery();
                        MessageBox.Show("Voyage added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearFields();
                        LoadVoyages();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding voyage: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdateVoyage_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtVoyageID.Text))
                {
                    MessageBox.Show("Please select a voyage to update", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    
                    string query = "UPDATE Voyage SET vessel_id=@vessel_id, port_id=@port_id, Por_port_id=@por_port_id, departure_date=@departure_date, arrival_date=@arrival_date WHERE voyage_id=@voyage_id";
                    
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@voyage_id", int.Parse(txtVoyageID.Text));
                        command.Parameters.AddWithValue("@vessel_id", int.Parse(txtVesselID.Text));
                        command.Parameters.AddWithValue("@port_id", int.Parse(txtOriginPortID.Text));
                        command.Parameters.AddWithValue("@por_port_id", int.Parse(txtDestinationPortID.Text));
                        command.Parameters.AddWithValue("@departure_date", DateTime.Parse(txtDepartureDate.Text));
                        command.Parameters.AddWithValue("@arrival_date", DateTime.Parse(txtArrivalDate.Text));
                        
                        int rowsAffected = command.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Voyage updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearFields();
                            LoadVoyages();
                        }
                        else
                        {
                            MessageBox.Show("Voyage not found", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating voyage: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteVoyage_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtVoyageID.Text))
                {
                    MessageBox.Show("Please select a voyage to delete", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult result = MessageBox.Show("Are you sure you want to delete this voyage?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result != DialogResult.Yes)
                    return;

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    
                    string query = "DELETE FROM Voyage WHERE voyage_id=@voyage_id";
                    
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@voyage_id", int.Parse(txtVoyageID.Text));
                        
                        int rowsAffected = command.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Voyage deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearFields();
                            LoadVoyages();
                        }
                        else
                        {
                            MessageBox.Show("Voyage not found", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting voyage: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridViewVoyages_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridViewVoyages.Rows[e.RowIndex];
                txtVoyageID.Text = row.Cells["voyage_id"].Value.ToString();
                txtVesselID.Text = row.Cells["vessel_id"].Value.ToString();
                txtOriginPortID.Text = row.Cells["port_id"].Value.ToString();
                txtDestinationPortID.Text = row.Cells["Por_port_id"].Value.ToString();
                txtDepartureDate.Text = row.Cells["departure_date"].Value.ToString();
                txtArrivalDate.Text = row.Cells["arrival_date"].Value.ToString();
            }
        }

        private void ClearFields()
        {
            txtVoyageID.Clear();
            txtVesselID.Clear();
            txtOriginPortID.Clear();
            txtDestinationPortID.Clear();
            txtDepartureDate.Clear();
            txtArrivalDate.Clear();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
    }
}
