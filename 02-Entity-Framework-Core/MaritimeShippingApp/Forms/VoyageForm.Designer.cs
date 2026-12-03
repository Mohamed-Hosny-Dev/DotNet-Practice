namespace MaritimeShippingApp.Forms
{
    partial class VoyageForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new System.Windows.Forms.Label();
            lblVoyageID = new System.Windows.Forms.Label();
            txtVoyageID = new System.Windows.Forms.TextBox();
            lblVesselID = new System.Windows.Forms.Label();
            txtVesselID = new System.Windows.Forms.TextBox();
            lblOriginPortID = new System.Windows.Forms.Label();
            txtOriginPortID = new System.Windows.Forms.TextBox();
            lblDestinationPortID = new System.Windows.Forms.Label();
            txtDestinationPortID = new System.Windows.Forms.TextBox();
            lblDepartureDate = new System.Windows.Forms.Label();
            txtDepartureDate = new System.Windows.Forms.TextBox();
            lblArrivalDate = new System.Windows.Forms.Label();
            txtArrivalDate = new System.Windows.Forms.TextBox();
            btnAddVoyage = new System.Windows.Forms.Button();
            btnUpdateVoyage = new System.Windows.Forms.Button();
            btnDeleteVoyage = new System.Windows.Forms.Button();
            btnClear = new System.Windows.Forms.Button();
            dataGridViewVoyages = new System.Windows.Forms.DataGridView();
            lblDataDisplay = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)dataGridViewVoyages).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Arial", 16F, System.Drawing.FontStyle.Bold);
            lblTitle.Location = new System.Drawing.Point(40, 35);
            lblTitle.Margin = new System.Windows.Forms.Padding(10, 0, 10, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(558, 63);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Voyage Management";
            // 
            // lblVoyageID
            // 
            lblVoyageID.AutoSize = true;
            lblVoyageID.Location = new System.Drawing.Point(40, 192);
            lblVoyageID.Margin = new System.Windows.Forms.Padding(10, 0, 10, 0);
            lblVoyageID.Name = "lblVoyageID";
            lblVoyageID.Size = new System.Drawing.Size(197, 50);
            lblVoyageID.TabIndex = 1;
            lblVoyageID.Text = "Voyage ID:";
            // 
            // txtVoyageID
            // 
            txtVoyageID.Location = new System.Drawing.Point(400, 181);
            txtVoyageID.Margin = new System.Windows.Forms.Padding(10, 12, 10, 12);
            txtVoyageID.Name = "txtVoyageID";
            txtVoyageID.Size = new System.Drawing.Size(657, 57);
            txtVoyageID.TabIndex = 2;
            // 
            // lblVesselID
            // 
            lblVesselID.AutoSize = true;
            lblVesselID.Location = new System.Drawing.Point(40, 308);
            lblVesselID.Margin = new System.Windows.Forms.Padding(10, 0, 10, 0);
            lblVesselID.Name = "lblVesselID";
            lblVesselID.Size = new System.Drawing.Size(176, 50);
            lblVesselID.TabIndex = 3;
            lblVesselID.Text = "Vessel ID:";
            // 
            // txtVesselID
            // 
            txtVesselID.Location = new System.Drawing.Point(400, 296);
            txtVesselID.Margin = new System.Windows.Forms.Padding(10, 12, 10, 12);
            txtVesselID.Name = "txtVesselID";
            txtVesselID.Size = new System.Drawing.Size(657, 57);
            txtVesselID.TabIndex = 4;
            // 
            // lblOriginPortID
            // 
            lblOriginPortID.AutoSize = true;
            lblOriginPortID.Location = new System.Drawing.Point(40, 423);
            lblOriginPortID.Margin = new System.Windows.Forms.Padding(10, 0, 10, 0);
            lblOriginPortID.Name = "lblOriginPortID";
            lblOriginPortID.Size = new System.Drawing.Size(256, 50);
            lblOriginPortID.TabIndex = 5;
            lblOriginPortID.Text = "Origin Port ID:";
            // 
            // txtOriginPortID
            // 
            txtOriginPortID.Location = new System.Drawing.Point(400, 412);
            txtOriginPortID.Margin = new System.Windows.Forms.Padding(10, 12, 10, 12);
            txtOriginPortID.Name = "txtOriginPortID";
            txtOriginPortID.Size = new System.Drawing.Size(657, 57);
            txtOriginPortID.TabIndex = 6;
            // 
            // lblDestinationPortID
            // 
            lblDestinationPortID.AutoSize = true;
            lblDestinationPortID.Location = new System.Drawing.Point(40, 538);
            lblDestinationPortID.Margin = new System.Windows.Forms.Padding(10, 0, 10, 0);
            lblDestinationPortID.Name = "lblDestinationPortID";
            lblDestinationPortID.Size = new System.Drawing.Size(342, 50);
            lblDestinationPortID.TabIndex = 7;
            lblDestinationPortID.Text = "Destination Port ID:";
            // 
            // txtDestinationPortID
            // 
            txtDestinationPortID.Location = new System.Drawing.Point(400, 527);
            txtDestinationPortID.Margin = new System.Windows.Forms.Padding(10, 12, 10, 12);
            txtDestinationPortID.Name = "txtDestinationPortID";
            txtDestinationPortID.Size = new System.Drawing.Size(657, 57);
            txtDestinationPortID.TabIndex = 8;
            // 
            // lblDepartureDate
            // 
            lblDepartureDate.AutoSize = true;
            lblDepartureDate.Location = new System.Drawing.Point(40, 654);
            lblDepartureDate.Margin = new System.Windows.Forms.Padding(10, 0, 10, 0);
            lblDepartureDate.Name = "lblDepartureDate";
            lblDepartureDate.Size = new System.Drawing.Size(282, 50);
            lblDepartureDate.TabIndex = 9;
            lblDepartureDate.Text = "Departure Date:";
            // 
            // txtDepartureDate
            // 
            txtDepartureDate.Location = new System.Drawing.Point(400, 642);
            txtDepartureDate.Margin = new System.Windows.Forms.Padding(10, 12, 10, 12);
            txtDepartureDate.Name = "txtDepartureDate";
            txtDepartureDate.Size = new System.Drawing.Size(657, 57);
            txtDepartureDate.TabIndex = 10;
            // 
            // lblArrivalDate
            // 
            lblArrivalDate.AutoSize = true;
            lblArrivalDate.Location = new System.Drawing.Point(40, 769);
            lblArrivalDate.Margin = new System.Windows.Forms.Padding(10, 0, 10, 0);
            lblArrivalDate.Name = "lblArrivalDate";
            lblArrivalDate.Size = new System.Drawing.Size(222, 50);
            lblArrivalDate.TabIndex = 11;
            lblArrivalDate.Text = "Arrival Date:";
            // 
            // txtArrivalDate
            // 
            txtArrivalDate.Location = new System.Drawing.Point(400, 758);
            txtArrivalDate.Margin = new System.Windows.Forms.Padding(10, 12, 10, 12);
            txtArrivalDate.Name = "txtArrivalDate";
            txtArrivalDate.Size = new System.Drawing.Size(657, 57);
            txtArrivalDate.TabIndex = 12;
            // 
            // btnAddVoyage
            // 
            btnAddVoyage.BackColor = System.Drawing.Color.Green;
            btnAddVoyage.ForeColor = System.Drawing.Color.White;
            btnAddVoyage.Location = new System.Drawing.Point(40, 885);
            btnAddVoyage.Margin = new System.Windows.Forms.Padding(10, 12, 10, 12);
            btnAddVoyage.Name = "btnAddVoyage";
            btnAddVoyage.Size = new System.Drawing.Size(333, 115);
            btnAddVoyage.TabIndex = 13;
            btnAddVoyage.Text = "Add";
            btnAddVoyage.UseVisualStyleBackColor = false;
            btnAddVoyage.Click += btnAddVoyage_Click;
            // 
            // btnUpdateVoyage
            // 
            btnUpdateVoyage.BackColor = System.Drawing.Color.Blue;
            btnUpdateVoyage.ForeColor = System.Drawing.Color.White;
            btnUpdateVoyage.Location = new System.Drawing.Point(400, 885);
            btnUpdateVoyage.Margin = new System.Windows.Forms.Padding(10, 12, 10, 12);
            btnUpdateVoyage.Name = "btnUpdateVoyage";
            btnUpdateVoyage.Size = new System.Drawing.Size(333, 115);
            btnUpdateVoyage.TabIndex = 14;
            btnUpdateVoyage.Text = "Update";
            btnUpdateVoyage.UseVisualStyleBackColor = false;
            btnUpdateVoyage.Click += btnUpdateVoyage_Click;
            // 
            // btnDeleteVoyage
            // 
            btnDeleteVoyage.BackColor = System.Drawing.Color.Red;
            btnDeleteVoyage.ForeColor = System.Drawing.Color.White;
            btnDeleteVoyage.Location = new System.Drawing.Point(760, 885);
            btnDeleteVoyage.Margin = new System.Windows.Forms.Padding(10, 12, 10, 12);
            btnDeleteVoyage.Name = "btnDeleteVoyage";
            btnDeleteVoyage.Size = new System.Drawing.Size(333, 115);
            btnDeleteVoyage.TabIndex = 15;
            btnDeleteVoyage.Text = "Delete";
            btnDeleteVoyage.UseVisualStyleBackColor = false;
            btnDeleteVoyage.Click += btnDeleteVoyage_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = System.Drawing.Color.Gray;
            btnClear.ForeColor = System.Drawing.Color.White;
            btnClear.Location = new System.Drawing.Point(1120, 885);
            btnClear.Margin = new System.Windows.Forms.Padding(10, 12, 10, 12);
            btnClear.Name = "btnClear";
            btnClear.Size = new System.Drawing.Size(333, 115);
            btnClear.TabIndex = 16;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // dataGridViewVoyages
            // 
            dataGridViewVoyages.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewVoyages.Location = new System.Drawing.Point(40, 1135);
            dataGridViewVoyages.Margin = new System.Windows.Forms.Padding(10, 12, 10, 12);
            dataGridViewVoyages.Name = "dataGridViewVoyages";
            dataGridViewVoyages.RowHeadersWidth = 102;
            dataGridViewVoyages.Size = new System.Drawing.Size(2533, 1154);
            dataGridViewVoyages.TabIndex = 18;
            dataGridViewVoyages.CellClick += dataGridViewVoyages_CellClick;
            // 
            // lblDataDisplay
            // 
            lblDataDisplay.AutoSize = true;
            lblDataDisplay.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            lblDataDisplay.Location = new System.Drawing.Point(40, 1038);
            lblDataDisplay.Margin = new System.Windows.Forms.Padding(10, 0, 10, 0);
            lblDataDisplay.Name = "lblDataDisplay";
            lblDataDisplay.Size = new System.Drawing.Size(275, 46);
            lblDataDisplay.TabIndex = 17;
            lblDataDisplay.Text = "Voyages List:";
            // 
            // VoyageForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(20F, 50F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(2613, 2108);
            Controls.Add(dataGridViewVoyages);
            Controls.Add(lblDataDisplay);
            Controls.Add(btnClear);
            Controls.Add(btnDeleteVoyage);
            Controls.Add(btnUpdateVoyage);
            Controls.Add(btnAddVoyage);
            Controls.Add(txtArrivalDate);
            Controls.Add(lblArrivalDate);
            Controls.Add(txtDepartureDate);
            Controls.Add(lblDepartureDate);
            Controls.Add(txtDestinationPortID);
            Controls.Add(lblDestinationPortID);
            Controls.Add(txtOriginPortID);
            Controls.Add(lblOriginPortID);
            Controls.Add(txtVesselID);
            Controls.Add(lblVesselID);
            Controls.Add(txtVoyageID);
            Controls.Add(lblVoyageID);
            Controls.Add(lblTitle);
            Margin = new System.Windows.Forms.Padding(10, 12, 10, 12);
            Name = "VoyageForm";
            Text = "Voyage_Management";
            Load += VoyageForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewVoyages).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblVoyageID;
        private System.Windows.Forms.TextBox txtVoyageID;
        private System.Windows.Forms.Label lblVesselID;
        private System.Windows.Forms.TextBox txtVesselID;
        private System.Windows.Forms.Label lblOriginPortID;
        private System.Windows.Forms.TextBox txtOriginPortID;
        private System.Windows.Forms.Label lblDestinationPortID;
        private System.Windows.Forms.TextBox txtDestinationPortID;
        private System.Windows.Forms.Label lblDepartureDate;
        private System.Windows.Forms.TextBox txtDepartureDate;
        private System.Windows.Forms.Label lblArrivalDate;
        private System.Windows.Forms.TextBox txtArrivalDate;
        private System.Windows.Forms.Button btnAddVoyage;
        private System.Windows.Forms.Button btnUpdateVoyage;
        private System.Windows.Forms.Button btnDeleteVoyage;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.DataGridView dataGridViewVoyages;
        private System.Windows.Forms.Label lblDataDisplay;
    }
}
