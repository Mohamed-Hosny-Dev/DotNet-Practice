namespace MaritimeShippingApp.Forms
{
    partial class PortForm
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
            this.lblPortID = new System.Windows.Forms.Label();
            this.txtPortID = new System.Windows.Forms.TextBox();
            this.lblPortName = new System.Windows.Forms.Label();
            this.txtPortName = new System.Windows.Forms.TextBox();
            this.lblDockingFee = new System.Windows.Forms.Label();
            this.txtDockingFee = new System.Windows.Forms.TextBox();
            this.lblLatitude = new System.Windows.Forms.Label();
            this.txtLatitude = new System.Windows.Forms.TextBox();
            this.lblLongitude = new System.Windows.Forms.Label();
            this.txtLongitude = new System.Windows.Forms.TextBox();
            this.btnAddPort = new System.Windows.Forms.Button();
            this.btnUpdatePort = new System.Windows.Forms.Button();
            this.btnDeletePort = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.dataGridViewPorts = new System.Windows.Forms.DataGridView();
            this.lblDataDisplay = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPorts)).BeginInit();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Arial", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(12, 9);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(180, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Port Management";

            // lblPortID
            this.lblPortID.AutoSize = true;
            this.lblPortID.Location = new System.Drawing.Point(12, 50);
            this.lblPortID.Name = "lblPortID";
            this.lblPortID.Size = new System.Drawing.Size(50, 13);
            this.lblPortID.TabIndex = 1;
            this.lblPortID.Text = "Port ID:";

            // txtPortID
            this.txtPortID.Location = new System.Drawing.Point(120, 47);
            this.txtPortID.Name = "txtPortID";
            this.txtPortID.Size = new System.Drawing.Size(200, 20);
            this.txtPortID.TabIndex = 2;

            // lblPortName
            this.lblPortName.AutoSize = true;
            this.lblPortName.Location = new System.Drawing.Point(12, 80);
            this.lblPortName.Name = "lblPortName";
            this.lblPortName.Size = new System.Drawing.Size(65, 13);
            this.lblPortName.TabIndex = 3;
            this.lblPortName.Text = "Port Name:";

            // txtPortName
            this.txtPortName.Location = new System.Drawing.Point(120, 77);
            this.txtPortName.Name = "txtPortName";
            this.txtPortName.Size = new System.Drawing.Size(200, 20);
            this.txtPortName.TabIndex = 4;

            // lblDockingFee
            this.lblDockingFee.AutoSize = true;
            this.lblDockingFee.Location = new System.Drawing.Point(12, 110);
            this.lblDockingFee.Name = "lblDockingFee";
            this.lblDockingFee.Size = new System.Drawing.Size(75, 13);
            this.lblDockingFee.TabIndex = 5;
            this.lblDockingFee.Text = "Docking Fee:";

            // txtDockingFee
            this.txtDockingFee.Location = new System.Drawing.Point(120, 107);
            this.txtDockingFee.Name = "txtDockingFee";
            this.txtDockingFee.Size = new System.Drawing.Size(200, 20);
            this.txtDockingFee.TabIndex = 6;

            // lblLatitude
            this.lblLatitude.AutoSize = true;
            this.lblLatitude.Location = new System.Drawing.Point(12, 140);
            this.lblLatitude.Name = "lblLatitude";
            this.lblLatitude.Size = new System.Drawing.Size(50, 13);
            this.lblLatitude.TabIndex = 7;
            this.lblLatitude.Text = "Latitude:";

            // txtLatitude
            this.txtLatitude.Location = new System.Drawing.Point(120, 137);
            this.txtLatitude.Name = "txtLatitude";
            this.txtLatitude.Size = new System.Drawing.Size(200, 20);
            this.txtLatitude.TabIndex = 8;

            // lblLongitude
            this.lblLongitude.AutoSize = true;
            this.lblLongitude.Location = new System.Drawing.Point(12, 170);
            this.lblLongitude.Name = "lblLongitude";
            this.lblLongitude.Size = new System.Drawing.Size(60, 13);
            this.lblLongitude.TabIndex = 9;
            this.lblLongitude.Text = "Longitude:";

            // txtLongitude
            this.txtLongitude.Location = new System.Drawing.Point(120, 167);
            this.txtLongitude.Name = "txtLongitude";
            this.txtLongitude.Size = new System.Drawing.Size(200, 20);
            this.txtLongitude.TabIndex = 10;

            // btnAddPort
            this.btnAddPort.BackColor = System.Drawing.Color.Green;
            this.btnAddPort.ForeColor = System.Drawing.Color.White;
            this.btnAddPort.Location = new System.Drawing.Point(12, 200);
            this.btnAddPort.Name = "btnAddPort";
            this.btnAddPort.Size = new System.Drawing.Size(100, 30);
            this.btnAddPort.TabIndex = 11;
            this.btnAddPort.Text = "Add";
            this.btnAddPort.UseVisualStyleBackColor = false;
            this.btnAddPort.Click += new System.EventHandler(this.btnAddPort_Click);

            // btnUpdatePort
            this.btnUpdatePort.BackColor = System.Drawing.Color.Blue;
            this.btnUpdatePort.ForeColor = System.Drawing.Color.White;
            this.btnUpdatePort.Location = new System.Drawing.Point(120, 200);
            this.btnUpdatePort.Name = "btnUpdatePort";
            this.btnUpdatePort.Size = new System.Drawing.Size(100, 30);
            this.btnUpdatePort.TabIndex = 12;
            this.btnUpdatePort.Text = "Update";
            this.btnUpdatePort.UseVisualStyleBackColor = false;
            this.btnUpdatePort.Click += new System.EventHandler(this.btnUpdatePort_Click);

            // btnDeletePort
            this.btnDeletePort.BackColor = System.Drawing.Color.Red;
            this.btnDeletePort.ForeColor = System.Drawing.Color.White;
            this.btnDeletePort.Location = new System.Drawing.Point(228, 200);
            this.btnDeletePort.Name = "btnDeletePort";
            this.btnDeletePort.Size = new System.Drawing.Size(100, 30);
            this.btnDeletePort.TabIndex = 13;
            this.btnDeletePort.Text = "Delete";
            this.btnDeletePort.UseVisualStyleBackColor = false;
            this.btnDeletePort.Click += new System.EventHandler(this.btnDeletePort_Click);

            // btnClear
            this.btnClear.BackColor = System.Drawing.Color.Gray;
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(336, 200);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(100, 30);
            this.btnClear.TabIndex = 14;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            // lblDataDisplay
            this.lblDataDisplay.AutoSize = true;
            this.lblDataDisplay.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.lblDataDisplay.Location = new System.Drawing.Point(12, 240);
            this.lblDataDisplay.Name = "lblDataDisplay";
            this.lblDataDisplay.Size = new System.Drawing.Size(90, 19);
            this.lblDataDisplay.TabIndex = 15;
            this.lblDataDisplay.Text = "Ports List:";

            // dataGridViewPorts
            this.dataGridViewPorts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewPorts.Location = new System.Drawing.Point(12, 265);
            this.dataGridViewPorts.Name = "dataGridViewPorts";
            this.dataGridViewPorts.Size = new System.Drawing.Size(760, 300);
            this.dataGridViewPorts.TabIndex = 16;
            this.dataGridViewPorts.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewPorts_CellClick);

            // PortForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 591);
            this.Controls.Add(this.dataGridViewPorts);
            this.Controls.Add(this.lblDataDisplay);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnDeletePort);
            this.Controls.Add(this.btnUpdatePort);
            this.Controls.Add(this.btnAddPort);
            this.Controls.Add(this.txtLongitude);
            this.Controls.Add(this.lblLongitude);
            this.Controls.Add(this.txtLatitude);
            this.Controls.Add(this.lblLatitude);
            this.Controls.Add(this.txtDockingFee);
            this.Controls.Add(this.lblDockingFee);
            this.Controls.Add(this.txtPortName);
            this.Controls.Add(this.lblPortName);
            this.Controls.Add(this.txtPortID);
            this.Controls.Add(this.lblPortID);
            this.Controls.Add(this.lblTitle);
            this.Name = "PortForm";
            this.Text = "Port Management";
            this.Load += new System.EventHandler(this.PortForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPorts)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblPortID;
        private System.Windows.Forms.TextBox txtPortID;
        private System.Windows.Forms.Label lblPortName;
        private System.Windows.Forms.TextBox txtPortName;
        private System.Windows.Forms.Label lblDockingFee;
        private System.Windows.Forms.TextBox txtDockingFee;
        private System.Windows.Forms.Label lblLatitude;
        private System.Windows.Forms.TextBox txtLatitude;
        private System.Windows.Forms.Label lblLongitude;
        private System.Windows.Forms.TextBox txtLongitude;
        private System.Windows.Forms.Button btnAddPort;
        private System.Windows.Forms.Button btnUpdatePort;
        private System.Windows.Forms.Button btnDeletePort;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.DataGridView dataGridViewPorts;
        private System.Windows.Forms.Label lblDataDisplay;
    }
}
