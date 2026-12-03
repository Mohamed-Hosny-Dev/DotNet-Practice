using System;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;

namespace MaritimeShippingApp.Forms
{
    public partial class InquiriesForm : Form
    {
        private string connectionString = "Data Source=localhost;Initial Catalog=MaritimeShipping;Integrated Security=True";
        public InquiriesForm()
        {
            InitializeComponent();
            dataGridViewResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewResults.ScrollBars = ScrollBars.Both;
        }

        private void InquiriesForm_Load(object sender, EventArgs e)
        {
            cmbInquiries.Items.Clear();
            cmbInquiries.Items.Add("1. Most Transported Cargo Type");       
            cmbInquiries.Items.Add("2. Vessels with No Voyages");            
            cmbInquiries.Items.Add("3. Captain with Most Voyages");          
            cmbInquiries.Items.Add("4. Clients with No Shipments");          
            cmbInquiries.Items.Add("5. Containers at Each Port");            
            cmbInquiries.Items.Add("6. Containers per Vessel");              
            cmbInquiries.SelectedIndex = 0;
        }

        private void btnExecuteInquiry_Click(object sender, EventArgs e)
        {
            if (cmbInquiries.SelectedIndex < 0)
            {
                MessageBox.Show("Please select an inquiry", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = GetInquiryQuery(cmbInquiries.SelectedIndex);

                    if (string.IsNullOrEmpty(query))
                    {
                        MessageBox.Show("No query found for the selected inquiry.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridViewResults.DataSource = dt;

                    if (dt.Rows.Count == 0)
                        MessageBox.Show("Query returned no results for last month.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error executing inquiry: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GetInquiryQuery(int inquiryIndex)
        {
            switch (inquiryIndex)
            {
                // --------------------------------------------------------------
                // 1. Most Transported Cargo Type Last Month
                //    Joins Container ? Voyage_Container ? Voyage to count only
                //    containers that were on voyages departing last month, then
                //    returns the single cargo type with the highest count.
                // --------------------------------------------------------------
                case 0:
                    return @"
                        SELECT TOP 1
                            c.cargo_type,
                            COUNT(*) AS container_count
                        FROM Container c
                        JOIN Voyage_Container vc ON c.container_id = vc.container_id
                        JOIN Voyage v            ON vc.voyage_id   = v.voyage_id
                        WHERE MONTH(v.departure_date) = MONTH(DATEADD(MONTH, -1 , GETDATE()))
                          AND YEAR(v.departure_date)  = YEAR(DATEADD(MONTH, -1, GETDATE()))
                        GROUP BY c.cargo_type
                        ORDER BY container_count DESC;";

                // --------------------------------------------------------------
                // 2. Vessels with No Voyages Last Month
                //    Returns every vessel whose vessel_id does NOT appear in the
                //    set of voyages that departed last month.
                // --------------------------------------------------------------
                case 1:
                    return @"
                        SELECT
                            v.vessel_id,
                            v.registration
                        FROM Vessel v
                        WHERE v.vessel_id NOT IN (
                            SELECT DISTINCT vessel_id
                            FROM Voyage
                            WHERE MONTH(departure_date) = MONTH(DATEADD(MONTH, -1, GETDATE()))
                              AND YEAR(departure_date)  = YEAR(DATEADD(MONTH, -1, GETDATE()))
                        )
                        ORDER BY v.vessel_id;";

                // --------------------------------------------------------------
                // 3. Captain with Most Voyages Last Month
                //    Filters crew by role = 'Captain', counts how many voyages
                //    each captain was assigned to last month via Voyage_Crew,
                //    and returns the top one.
                // --------------------------------------------------------------
                case 2:
                    return @"
                        SELECT TOP 1
                            c.crew_id,
                            c.crew_name,
                            COUNT(vc.voyage_id) AS voyage_count
                        FROM Crew c
                        JOIN Voyage_Crew vc ON c.crew_id    = vc.crew_id
                        JOIN Voyage v       ON vc.voyage_id = v.voyage_id
                        WHERE c.role = 'Captain'
                          AND MONTH(v.departure_date) = MONTH(DATEADD(MONTH, -1, GETDATE()))
                          AND YEAR(v.departure_date)  = YEAR(DATEADD(MONTH, -1, GETDATE()))
                        GROUP BY c.crew_id, c.crew_name
                        ORDER BY voyage_count DESC;";

                // --------------------------------------------------------------
                // 4. Clients with No Shipments Last Month
                //    Returns clients whose client_id does not appear in the set
                //    of containers that were carried on voyages last month.
                // --------------------------------------------------------------
                case 3:
                    return @"
                        SELECT
                            cl.client_id,
                            cl.client_name
                        FROM Client cl
                        WHERE cl.client_id NOT IN (
                            SELECT DISTINCT c.client_id
                            FROM Container c
                            JOIN Voyage_Container vc ON c.container_id = vc.container_id
                            JOIN Voyage v            ON vc.voyage_id   = v.voyage_id
                            WHERE MONTH(v.departure_date) = MONTH(DATEADD(MONTH, -1, GETDATE()))
                              AND YEAR(v.departure_date)  = YEAR(DATEADD(MONTH, -1, GETDATE()))
                        )
                        ORDER BY cl.client_id;";

                // --------------------------------------------------------------
                // 5. Different Containers Docked at Each Port Last Month
                //    A port appears in a voyage as either origin (port_id) or
                //    destination (Por_port_id).  Using UNION ALL in a subquery
                //    avoids the double-counting bug that an OR join causes, then
                //    COUNT(DISTINCT) ensures each container is counted once per
                //    port even if it passed through on multiple voyages.
                // --------------------------------------------------------------
                case 4:
                    return @"
                        SELECT
                            p.port_id,
                            p.name_port,
                            COUNT(DISTINCT vc.container_id) AS container_count
                        FROM Port p
                        JOIN (
                            SELECT voyage_id, port_id     AS port_ref
                            FROM Voyage
                            WHERE MONTH(departure_date) = MONTH(DATEADD(MONTH, -1, GETDATE()))
                              AND YEAR(departure_date)  = YEAR(DATEADD(MONTH, -1, GETDATE()))
                            UNION ALL
                            SELECT voyage_id, Por_port_id AS port_ref
                            FROM Voyage
                            WHERE MONTH(departure_date) = MONTH(DATEADD(MONTH, -1, GETDATE()))
                              AND YEAR(departure_date)  = YEAR(DATEADD(MONTH, -1, GETDATE()))
                        ) voyage_ports ON p.port_id = voyage_ports.port_ref
                        JOIN Voyage_Container vc ON voyage_ports.voyage_id = vc.voyage_id
                        GROUP BY p.port_id, p.name_port
                        ORDER BY container_count DESC;";

                // --------------------------------------------------------------
                // 6. Containers per Vessel Last Month
                //    LEFT JOIN keeps every vessel in the result even if it had
                //    no voyages last month.  The date filter lives inside the
                //    subquery so it does not silently turn the LEFT JOIN into an
                //    INNER JOIN.  COALESCE gives vessels with no voyages a 0.
                // --------------------------------------------------------------
                case 5:
                    return @"
                        SELECT
                            v.vessel_id,
                            v.registration,
                            COALESCE(voyage_totals.total_containers, 0) AS total_containers
                        FROM Vessel v
                        LEFT JOIN (
                            SELECT
                                voy.vessel_id,
                                COUNT(vc.container_id) AS total_containers
                            FROM Voyage voy
                            JOIN Voyage_Container vc ON voy.voyage_id = vc.voyage_id
                            WHERE MONTH(voy.departure_date) = MONTH(DATEADD(MONTH, -1, GETDATE()))
                              AND YEAR(voy.departure_date)  = YEAR(DATEADD(MONTH, -1, GETDATE()))
                            GROUP BY voy.vessel_id
                        ) voyage_totals ON v.vessel_id = voyage_totals.vessel_id
                        ORDER BY total_containers DESC;";

                default:
                    return "";
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            dataGridViewResults.DataSource = null;
            cmbInquiries.SelectedIndex = 0;
        }

        private void btnExportResults_Click(object sender, EventArgs e)
        {
            if (dataGridViewResults.DataSource == null)
            {
                MessageBox.Show("No results to export", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "CSV files (*.csv)|*.csv";
            saveFileDialog.DefaultExt = "csv";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (System.IO.StreamWriter writer = new System.IO.StreamWriter(saveFileDialog.FileName))
                    {
                        for (int i = 0; i < dataGridViewResults.Columns.Count; i++)
                        {
                            writer.Write(dataGridViewResults.Columns[i].HeaderText);
                            if (i < dataGridViewResults.Columns.Count - 1)
                                writer.Write(",");
                        }
                        writer.WriteLine();

                        foreach (DataGridViewRow row in dataGridViewResults.Rows)
                        {
                            if (row.IsNewRow) continue;

                            for (int i = 0; i < dataGridViewResults.Columns.Count; i++)
                            {
                                string cellValue = row.Cells[i].Value?.ToString() ?? "";
                                if (cellValue.Contains(","))
                                    cellValue = "\"" + cellValue + "\"";
                                writer.Write(cellValue);
                                if (i < dataGridViewResults.Columns.Count - 1)
                                    writer.Write(",");
                            }
                            writer.WriteLine();
                        }
                    }
                    MessageBox.Show("Results exported successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error exporting results: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}