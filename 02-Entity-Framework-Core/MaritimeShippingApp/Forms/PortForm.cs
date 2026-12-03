using System;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;

namespace MaritimeShippingApp.Forms
{
    public partial class PortForm : Form
    {
        private string connectionString = "Data Source=DESKTOP-2EVM1S2\\SQLEXPRESS;Initial Catalog=MaritimeShipping;Integrated Security=True";

        public PortForm()
        {
            InitializeComponent();
        }

        private void PortForm_Load(object sender, EventArgs e)
        {
            LoadPorts();
            dataGridViewPorts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewPorts.ScrollBars = ScrollBars.Both;
        }

        private void LoadPorts()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT *FROM Port";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridViewPorts.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading ports: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddPort_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtPortID.Text) || 
                    string.IsNullOrWhiteSpace(txtPortName.Text) ||
                    string.IsNullOrWhiteSpace(txtDockingFee.Text) ||
                    string.IsNullOrWhiteSpace(txtLatitude.Text) ||
                    string.IsNullOrWhiteSpace(txtLongitude.Text))
                {
                    MessageBox.Show("Please fill all fields", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    
                    string query = "INSERT INTO Port (port_id, name_port, docking_fee, latitude, longitude) VALUES (@port_id, @name_port, @docking_fee, @latitude, @longitude)";
                    
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@port_id", int.Parse(txtPortID.Text));
                        command.Parameters.AddWithValue("@name_port", txtPortName.Text);
                        command.Parameters.AddWithValue("@docking_fee", decimal.Parse(txtDockingFee.Text));
                        command.Parameters.AddWithValue("@latitude", decimal.Parse(txtLatitude.Text));
                        command.Parameters.AddWithValue("@longitude", decimal.Parse(txtLongitude.Text));
                        
                        command.ExecuteNonQuery();
                        MessageBox.Show("Port added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearFields();
                        LoadPorts();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding port: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdatePort_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtPortID.Text))
                {
                    MessageBox.Show("Please select a port to update", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "UPDATE Port SET name_port=@name_port, docking_fee=@docking_fee, latitude=@latitude, longitude=@longitude WHERE port_id=@port_id";
                    
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@port_id", int.Parse(txtPortID.Text));
                        command.Parameters.AddWithValue("@name_port", txtPortName.Text);
                        command.Parameters.AddWithValue("@docking_fee", decimal.Parse(txtDockingFee.Text));
                        command.Parameters.AddWithValue("@latitude", decimal.Parse(txtLatitude.Text));
                        command.Parameters.AddWithValue("@longitude", decimal.Parse(txtLongitude.Text));
                        
                        int rowsAffected = command.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Port updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearFields();
                            LoadPorts();
                        }
                        else
                        {
                            MessageBox.Show("Port not found", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating port: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeletePort_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtPortID.Text))
                {
                    MessageBox.Show("Please select a port to delete", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult result = MessageBox.Show("Are you sure you want to delete this port?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result != DialogResult.Yes)
                    return;

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "DELETE FROM Port WHERE port_id=@port_id";
                    
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@port_id", int.Parse(txtPortID.Text));
                        
                        int rowsAffected = command.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Port deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearFields();
                            LoadPorts();
                        }
                        else
                        {
                            MessageBox.Show("Port not found", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting port: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridViewPorts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridViewPorts.Rows[e.RowIndex];
                txtPortID.Text = row.Cells["port_id"].Value.ToString();
                txtPortName.Text = row.Cells["name_port"].Value.ToString();
                txtDockingFee.Text = row.Cells["docking_fee"].Value.ToString();
                txtLatitude.Text = row.Cells["latitude"].Value.ToString();
                txtLongitude.Text = row.Cells["longitude"].Value.ToString();
            }
        }

        private void ClearFields()
        {
            txtPortID.Clear();
            txtPortName.Clear();
            txtDockingFee.Clear();
            txtLatitude.Clear();
            txtLongitude.Clear();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
    }
}
