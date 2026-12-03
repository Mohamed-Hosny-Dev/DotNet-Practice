namespace MaritimeShippingApp.Forms
{
    partial class VesselForm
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblVesselID = new System.Windows.Forms.Label();
            this.txtVesselID = new System.Windows.Forms.TextBox();
            this.lblRegistration = new System.Windows.Forms.Label();
            this.txtRegistration = new System.Windows.Forms.TextBox();
            this.lblWeightCapacity = new System.Windows.Forms.Label();
            this.txtWeightCapacity = new System.Windows.Forms.TextBox();
            this.lblFuelEfficiency = new System.Windows.Forms.Label();
            this.txtFuelEfficiency = new System.Windows.Forms.TextBox();
            this.btnAddVessel = new System.Windows.Forms.Button();
            this.btnUpdateVessel = new System.Windows.Forms.Button();
            this.btnDeleteVessel = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.dataGridViewVessels = new System.Windows.Forms.DataGridView();
            this.lblDataDisplay = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewVessels)).BeginInit();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Arial", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(12, 9);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(200, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Vessel Management";

            // lblVesselID
            this.lblVesselID.AutoSize = true;
            this.lblVesselID.Location = new System.Drawing.Point(12, 50);
            this.lblVesselID.Name = "lblVesselID";
            this.lblVesselID.Size = new System.Drawing.Size(60, 13);
            this.lblVesselID.TabIndex = 1;
            this.lblVesselID.Text = "Vessel ID:";

            // txtVesselID
            this.txtVesselID.Location = new System.Drawing.Point(120, 47);
            this.txtVesselID.Name = "txtVesselID";
            this.txtVesselID.Size = new System.Drawing.Size(200, 20);
            this.txtVesselID.TabIndex = 2;

            // lblRegistration
            this.lblRegistration.AutoSize = true;
            this.lblRegistration.Location = new System.Drawing.Point(12, 80);
            this.lblRegistration.Name = "lblRegistration";
            this.lblRegistration.Size = new System.Drawing.Size(70, 13);
            this.lblRegistration.TabIndex = 3;
            this.lblRegistration.Text = "Registration:";

            // txtRegistration
            this.txtRegistration.Location = new System.Drawing.Point(120, 77);
            this.txtRegistration.Name = "txtRegistration";
            this.txtRegistration.Size = new System.Drawing.Size(200, 20);
            this.txtRegistration.TabIndex = 4;

            // lblWeightCapacity
            this.lblWeightCapacity.AutoSize = true;
            this.lblWeightCapacity.Location = new System.Drawing.Point(12, 110);
            this.lblWeightCapacity.Name = "lblWeightCapacity";
            this.lblWeightCapacity.Size = new System.Drawing.Size(95, 13);
            this.lblWeightCapacity.TabIndex = 5;
            this.lblWeightCapacity.Text = "Weight Capacity:";

            // txtWeightCapacity
            this.txtWeightCapacity.Location = new System.Drawing.Point(120, 107);
            this.txtWeightCapacity.Name = "txtWeightCapacity";
            this.txtWeightCapacity.Size = new System.Drawing.Size(200, 20);
            this.txtWeightCapacity.TabIndex = 6;

            // lblFuelEfficiency
            this.lblFuelEfficiency.AutoSize = true;
            this.lblFuelEfficiency.Location = new System.Drawing.Point(12, 140);
            this.lblFuelEfficiency.Name = "lblFuelEfficiency";
            this.lblFuelEfficiency.Size = new System.Drawing.Size(85, 13);
            this.lblFuelEfficiency.TabIndex = 7;
            this.lblFuelEfficiency.Text = "Fuel Efficiency:";

            // txtFuelEfficiency
            this.txtFuelEfficiency.Location = new System.Drawing.Point(120, 137);
            this.txtFuelEfficiency.Name = "txtFuelEfficiency";
            this.txtFuelEfficiency.Size = new System.Drawing.Size(200, 20);
            this.txtFuelEfficiency.TabIndex = 8;

            // btnAddVessel
            this.btnAddVessel.BackColor = System.Drawing.Color.Green;
            this.btnAddVessel.ForeColor = System.Drawing.Color.White;
            this.btnAddVessel.Location = new System.Drawing.Point(12, 170);
            this.btnAddVessel.Name = "btnAddVessel";
            this.btnAddVessel.Size = new System.Drawing.Size(100, 30);
            this.btnAddVessel.TabIndex = 9;
            this.btnAddVessel.Text = "Add";
            this.btnAddVessel.UseVisualStyleBackColor = false;
            this.btnAddVessel.Click += new System.EventHandler(this.btnAddVessel_Click);

            // btnUpdateVessel
            this.btnUpdateVessel.BackColor = System.Drawing.Color.Blue;
            this.btnUpdateVessel.ForeColor = System.Drawing.Color.White;
            this.btnUpdateVessel.Location = new System.Drawing.Point(120, 170);
            this.btnUpdateVessel.Name = "btnUpdateVessel";
            this.btnUpdateVessel.Size = new System.Drawing.Size(100, 30);
            this.btnUpdateVessel.TabIndex = 10;
            this.btnUpdateVessel.Text = "Update";
            this.btnUpdateVessel.UseVisualStyleBackColor = false;
            this.btnUpdateVessel.Click += new System.EventHandler(this.btnUpdateVessel_Click);

            // btnDeleteVessel
            this.btnDeleteVessel.BackColor = System.Drawing.Color.Red;
            this.btnDeleteVessel.ForeColor = System.Drawing.Color.White;
            this.btnDeleteVessel.Location = new System.Drawing.Point(228, 170);
            this.btnDeleteVessel.Name = "btnDeleteVessel";
            this.btnDeleteVessel.Size = new System.Drawing.Size(100, 30);
            this.btnDeleteVessel.TabIndex = 11;
            this.btnDeleteVessel.Text = "Delete";
            this.btnDeleteVessel.UseVisualStyleBackColor = false;
            this.btnDeleteVessel.Click += new System.EventHandler(this.btnDeleteVessel_Click);

            // btnClear
            this.btnClear.BackColor = System.Drawing.Color.Gray;
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(336, 170);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(100, 30);
            this.btnClear.TabIndex = 12;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            // lblDataDisplay
            this.lblDataDisplay.AutoSize = true;
            this.lblDataDisplay.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.lblDataDisplay.Location = new System.Drawing.Point(12, 210);
            this.lblDataDisplay.Name = "lblDataDisplay";
            this.lblDataDisplay.Size = new System.Drawing.Size(100, 19);
            this.lblDataDisplay.TabIndex = 13;
            this.lblDataDisplay.Text = "Vessels List:";

            // dataGridViewVessels
            this.dataGridViewVessels.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewVessels.Location = new System.Drawing.Point(12, 235);
            this.dataGridViewVessels.Name = "dataGridViewVessels";
            this.dataGridViewVessels.Size = new System.Drawing.Size(760, 300);
            this.dataGridViewVessels.TabIndex = 14;
            this.dataGridViewVessels.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewVessels_CellClick);

            // VesselForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 561);
            this.Controls.Add(this.dataGridViewVessels);
            this.Controls.Add(this.lblDataDisplay);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnDeleteVessel);
            this.Controls.Add(this.btnUpdateVessel);
            this.Controls.Add(this.btnAddVessel);
            this.Controls.Add(this.txtFuelEfficiency);
            this.Controls.Add(this.lblFuelEfficiency);
            this.Controls.Add(this.txtWeightCapacity);
            this.Controls.Add(this.lblWeightCapacity);
            this.Controls.Add(this.txtRegistration);
            this.Controls.Add(this.lblRegistration);
            this.Controls.Add(this.txtVesselID);
            this.Controls.Add(this.lblVesselID);
            this.Controls.Add(this.lblTitle);
            this.Name = "VesselForm";
            this.Text = "Vessel Management";
            this.Load += new System.EventHandler(this.VesselForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewVessels)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblVesselID;
        private System.Windows.Forms.TextBox txtVesselID;
        private System.Windows.Forms.Label lblRegistration;
        private System.Windows.Forms.TextBox txtRegistration;
        private System.Windows.Forms.Label lblWeightCapacity;
        private System.Windows.Forms.TextBox txtWeightCapacity;
        private System.Windows.Forms.Label lblFuelEfficiency;
        private System.Windows.Forms.TextBox txtFuelEfficiency;
        private System.Windows.Forms.Button btnAddVessel;
        private System.Windows.Forms.Button btnUpdateVessel;
        private System.Windows.Forms.Button btnDeleteVessel;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.DataGridView dataGridViewVessels;
        private System.Windows.Forms.Label lblDataDisplay;
    }
}
