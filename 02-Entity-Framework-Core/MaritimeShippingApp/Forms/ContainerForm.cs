using System;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;

namespace MaritimeShippingApp.Forms
{
    public partial class ContainerForm : Form
    {
        private string connectionString = "Data Source=DESKTOP-2EVM1S2\\SQLEXPRESS;Initial Catalog=MaritimeShipping;Integrated Security=True";

        public ContainerForm()
        {
            InitializeComponent();
        }

        private void ContainerForm_Load(object sender, EventArgs e)
        {
            LoadContainers();
            dataGridViewContainers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewContainers.ScrollBars = ScrollBars.Both;
        }

        private void LoadContainers()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT container_id, client_id, serial_number, dimensions, cargo_type FROM Container";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridViewContainers.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading containers: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddContainer_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtContainerID.Text) || 
                    string.IsNullOrWhiteSpace(txtClientID.Text) ||
                    string.IsNullOrWhiteSpace(txtSerialNumber.Text) ||
                    string.IsNullOrWhiteSpace(txtDimensions.Text) ||
                    string.IsNullOrWhiteSpace(txtCargoType.Text))
                {
                    MessageBox.Show("Please fill all fields", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    
                    string query = "INSERT INTO Container (container_id, client_id, serial_number, dimensions, cargo_type) VALUES (@container_id, @client_id, @serial_number, @dimensions, @cargo_type)";
                    
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@container_id", int.Parse(txtContainerID.Text));
                        command.Parameters.AddWithValue("@client_id", int.Parse(txtClientID.Text));
                        command.Parameters.AddWithValue("@serial_number", txtSerialNumber.Text);
                        command.Parameters.AddWithValue("@dimensions", txtDimensions.Text);
                        command.Parameters.AddWithValue("@cargo_type", txtCargoType.Text);
                        
                        command.ExecuteNonQuery();
                        MessageBox.Show("Container added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearFields();
                        LoadContainers();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding container: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdateContainer_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtContainerID.Text))
                {
                    MessageBox.Show("Please select a container to update", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    
                    string query = "UPDATE Container SET client_id=@client_id, serial_number=@serial_number, dimensions=@dimensions, cargo_type=@cargo_type WHERE container_id=@container_id";
                    
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@container_id", int.Parse(txtContainerID.Text));
                        command.Parameters.AddWithValue("@client_id", int.Parse(txtClientID.Text));
                        command.Parameters.AddWithValue("@serial_number", txtSerialNumber.Text);
                        command.Parameters.AddWithValue("@dimensions", txtDimensions.Text);
                        command.Parameters.AddWithValue("@cargo_type", txtCargoType.Text);
                        
                        int rowsAffected = command.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Container updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearFields();
                            LoadContainers();
                        }
                        else
                        {
                            MessageBox.Show("Container not found", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating container: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteContainer_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtContainerID.Text))
                {
                    MessageBox.Show("Please select a container to delete", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult result = MessageBox.Show("Are you sure you want to delete this container?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result != DialogResult.Yes)
                    return;

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    
                    string query = "DELETE FROM Container WHERE container_id=@container_id";
                    
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@container_id", int.Parse(txtContainerID.Text));
                        
                        int rowsAffected = command.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Container deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearFields();
                            LoadContainers();
                        }
                        else
                        {
                            MessageBox.Show("Container not found", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting container: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridViewContainers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridViewContainers.Rows[e.RowIndex];
                txtContainerID.Text = row.Cells["container_id"].Value.ToString();
                txtClientID.Text = row.Cells["client_id"].Value.ToString();
                txtSerialNumber.Text = row.Cells["serial_number"].Value.ToString();
                txtDimensions.Text = row.Cells["dimensions"].Value.ToString();
                txtCargoType.Text = row.Cells["cargo_type"].Value.ToString();
            }
        }

        private void ClearFields()
        {
            txtContainerID.Clear();
            txtClientID.Clear();
            txtSerialNumber.Clear();
            txtDimensions.Clear();
            txtCargoType.Clear();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
    }
}
