using System;
using System.Windows.Forms;
using MaritimeShippingApp.Forms;

namespace MaritimeShippingApp
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnVessels_Click(object sender, EventArgs e)
        {
            VesselForm vesselForm = new VesselForm();
            vesselForm.Show();
        }

        private void btnPorts_Click(object sender, EventArgs e)
        {
            PortForm portForm = new PortForm();
            portForm.Show();
        }

        private void btnClients_Click(object sender, EventArgs e)
        {
            ClientForm clientForm = new ClientForm();
            clientForm.Show();
        }

        private void btnCrew_Click(object sender, EventArgs e)
        {
            CrewForm crewForm = new CrewForm();
            crewForm.Show();
        }

        private void btnContainers_Click(object sender, EventArgs e)
        {
            ContainerForm containerForm = new ContainerForm();
            containerForm.Show();
        }

        private void btnVoyages_Click(object sender, EventArgs e)
        {
            VoyageForm voyageForm = new VoyageForm();
            voyageForm.Show();
        }

        private void btnInquiries_Click(object sender, EventArgs e)
        {
            InquiriesForm inquiriesForm = new InquiriesForm();
            inquiriesForm.Show();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }
    }
}
