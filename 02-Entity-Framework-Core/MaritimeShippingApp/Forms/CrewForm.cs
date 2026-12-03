using System;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;

namespace MaritimeShippingApp.Forms
{
    public partial class CrewForm : Form
    {
        private string connectionString = "Data Source=DESKTOP-2EVM1S2\\SQLEXPRESS;Initial Catalog=MaritimeShipping;Integrated Security=True";

        public CrewForm()
        {
            InitializeComponent();
        }

        private void CrewForm_Load(object sender, EventArgs e)
        {
            LoadCrew();
            dataGridViewCrew.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCrew.ScrollBars = ScrollBars.Both;
        }

        private void LoadCrew()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT *FROM Crew";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridViewCrew.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading crew: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddCrew_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtCrewID.Text) || 
                    string.IsNullOrWhiteSpace(txtCrewName.Text) ||
                    string.IsNullOrWhiteSpace(txtRole.Text))
                {
                    MessageBox.Show("Please fill all fields", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    
                    string query = "INSERT INTO Crew (crew_id, crew_name, role) VALUES (@crew_id, @crew_name, @role)";
                    
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@crew_id", int.Parse(txtCrewID.Text));
                        command.Parameters.AddWithValue("@crew_name", txtCrewName.Text);
                        command.Parameters.AddWithValue("@role", txtRole.Text);
                        
                        command.ExecuteNonQuery();
                        MessageBox.Show("Crew member added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearFields();
                        LoadCrew();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding crew member: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdateCrew_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtCrewID.Text))
                {
                    MessageBox.Show("Please select a crew member to update", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "UPDATE Crew SET crew_name=@crew_name, role=@role WHERE crew_id=@crew_id";
                    
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@crew_id", int.Parse(txtCrewID.Text));
                        command.Parameters.AddWithValue("@crew_name", txtCrewName.Text);
                        command.Parameters.AddWithValue("@role", txtRole.Text);
                        
                        int rowsAffected = command.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Crew member updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearFields();
                            LoadCrew();
                        }
                        else
                        {
                            MessageBox.Show("Crew member not found", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating crew member: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteCrew_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtCrewID.Text))
                {
                    MessageBox.Show("Please select a crew member to delete", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult result = MessageBox.Show("Are you sure you want to delete this crew member?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result != DialogResult.Yes)
                    return;

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "DELETE FROM Crew WHERE crew_id=@crew_id";
                    
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@crew_id", int.Parse(txtCrewID.Text));
                        
                        int rowsAffected = command.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Crew member deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearFields();
                            LoadCrew();
                        }
                        else
                        {
                            MessageBox.Show("Crew member not found", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting crew member: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridViewCrew_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridViewCrew.Rows[e.RowIndex];
                txtCrewID.Text = row.Cells["crew_id"].Value.ToString();
                txtCrewName.Text = row.Cells["crew_name"].Value.ToString();
                txtRole.Text = row.Cells["role"].Value.ToString();
            }
        }

        private void ClearFields()
        {
            txtCrewID.Clear();
            txtCrewName.Clear();
            txtRole.Clear();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
    }
}
