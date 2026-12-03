namespace MaritimeShippingApp.Forms
{
    partial class ContainerForm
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
            this.lblContainerID = new System.Windows.Forms.Label();
            this.txtContainerID = new System.Windows.Forms.TextBox();
            this.lblClientID = new System.Windows.Forms.Label();
            this.txtClientID = new System.Windows.Forms.TextBox();
            this.lblSerialNumber = new System.Windows.Forms.Label();
            this.txtSerialNumber = new System.Windows.Forms.TextBox();
            this.lblDimensions = new System.Windows.Forms.Label();
            this.txtDimensions = new System.Windows.Forms.TextBox();
            this.lblCargoType = new System.Windows.Forms.Label();
            this.txtCargoType = new System.Windows.Forms.TextBox();
            this.btnAddContainer = new System.Windows.Forms.Button();
            this.btnUpdateContainer = new System.Windows.Forms.Button();
            this.btnDeleteContainer = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.dataGridViewContainers = new System.Windows.Forms.DataGridView();
            this.lblDataDisplay = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewContainers)).BeginInit();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Arial", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(12, 9);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(250, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Container Management";

            // lblContainerID
            this.lblContainerID.AutoSize = true;
            this.lblContainerID.Location = new System.Drawing.Point(12, 50);
            this.lblContainerID.Name = "lblContainerID";
            this.lblContainerID.Size = new System.Drawing.Size(80, 13);
            this.lblContainerID.TabIndex = 1;
            this.lblContainerID.Text = "Container ID:";

            // txtContainerID
            this.txtContainerID.Location = new System.Drawing.Point(120, 47);
            this.txtContainerID.Name = "txtContainerID";
            this.txtContainerID.Size = new System.Drawing.Size(200, 20);
            this.txtContainerID.TabIndex = 2;

            // lblClientID
            this.lblClientID.AutoSize = true;
            this.lblClientID.Location = new System.Drawing.Point(12, 80);
            this.lblClientID.Name = "lblClientID";
            this.lblClientID.Size = new System.Drawing.Size(60, 13);
            this.lblClientID.TabIndex = 3;
            this.lblClientID.Text = "Client ID:";

            // txtClientID
            this.txtClientID.Location = new System.Drawing.Point(120, 77);
            this.txtClientID.Name = "txtClientID";
            this.txtClientID.Size = new System.Drawing.Size(200, 20);
            this.txtClientID.TabIndex = 4;

            // lblSerialNumber
            this.lblSerialNumber.AutoSize = true;
            this.lblSerialNumber.Location = new System.Drawing.Point(12, 110);
            this.lblSerialNumber.Name = "lblSerialNumber";
            this.lblSerialNumber.Size = new System.Drawing.Size(85, 13);
            this.lblSerialNumber.TabIndex = 5;
            this.lblSerialNumber.Text = "Serial Number:";

            // txtSerialNumber
            this.txtSerialNumber.Location = new System.Drawing.Point(120, 107);
            this.txtSerialNumber.Name = "txtSerialNumber";
            this.txtSerialNumber.Size = new System.Drawing.Size(200, 20);
            this.txtSerialNumber.TabIndex = 6;

            // lblDimensions
            this.lblDimensions.AutoSize = true;
            this.lblDimensions.Location = new System.Drawing.Point(12, 140);
            this.lblDimensions.Name = "lblDimensions";
            this.lblDimensions.Size = new System.Drawing.Size(70, 13);
            this.lblDimensions.TabIndex = 7;
            this.lblDimensions.Text = "Dimensions:";

            // txtDimensions
            this.txtDimensions.Location = new System.Drawing.Point(120, 137);
            this.txtDimensions.Name = "txtDimensions";
            this.txtDimensions.Size = new System.Drawing.Size(200, 20);
            this.txtDimensions.TabIndex = 8;

            // lblCargoType
            this.lblCargoType.AutoSize = true;
            this.lblCargoType.Location = new System.Drawing.Point(12, 170);
            this.lblCargoType.Name = "lblCargoType";
            this.lblCargoType.Size = new System.Drawing.Size(75, 13);
            this.lblCargoType.TabIndex = 9;
            this.lblCargoType.Text = "Cargo Type:";

            // txtCargoType
            this.txtCargoType.Location = new System.Drawing.Point(120, 167);
            this.txtCargoType.Name = "txtCargoType";
            this.txtCargoType.Size = new System.Drawing.Size(200, 20);
            this.txtCargoType.TabIndex = 10;

            // btnAddContainer
            this.btnAddContainer.BackColor = System.Drawing.Color.Green;
            this.btnAddContainer.ForeColor = System.Drawing.Color.White;
            this.btnAddContainer.Location = new System.Drawing.Point(12, 200);
            this.btnAddContainer.Name = "btnAddContainer";
            this.btnAddContainer.Size = new System.Drawing.Size(100, 30);
            this.btnAddContainer.TabIndex = 11;
            this.btnAddContainer.Text = "Add";
            this.btnAddContainer.UseVisualStyleBackColor = false;
            this.btnAddContainer.Click += new System.EventHandler(this.btnAddContainer_Click);

            // btnUpdateContainer
            this.btnUpdateContainer.BackColor = System.Drawing.Color.Blue;
            this.btnUpdateContainer.ForeColor = System.Drawing.Color.White;
            this.btnUpdateContainer.Location = new System.Drawing.Point(120, 200);
            this.btnUpdateContainer.Name = "btnUpdateContainer";
            this.btnUpdateContainer.Size = new System.Drawing.Size(100, 30);
            this.btnUpdateContainer.TabIndex = 12;
            this.btnUpdateContainer.Text = "Update";
            this.btnUpdateContainer.UseVisualStyleBackColor = false;
            this.btnUpdateContainer.Click += new System.EventHandler(this.btnUpdateContainer_Click);

            // btnDeleteContainer
            this.btnDeleteContainer.BackColor = System.Drawing.Color.Red;
            this.btnDeleteContainer.ForeColor = System.Drawing.Color.White;
            this.btnDeleteContainer.Location = new System.Drawing.Point(228, 200);
            this.btnDeleteContainer.Name = "btnDeleteContainer";
            this.btnDeleteContainer.Size = new System.Drawing.Size(100, 30);
            this.btnDeleteContainer.TabIndex = 13;
            this.btnDeleteContainer.Text = "Delete";
            this.btnDeleteContainer.UseVisualStyleBackColor = false;
            this.btnDeleteContainer.Click += new System.EventHandler(this.btnDeleteContainer_Click);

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
            this.lblDataDisplay.Size = new System.Drawing.Size(130, 19);
            this.lblDataDisplay.TabIndex = 15;
            this.lblDataDisplay.Text = "Containers List:";

            // dataGridViewContainers
            this.dataGridViewContainers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewContainers.Location = new System.Drawing.Point(12, 265);
            this.dataGridViewContainers.Name = "dataGridViewContainers";
            this.dataGridViewContainers.Size = new System.Drawing.Size(760, 300);
            this.dataGridViewContainers.TabIndex = 16;
            this.dataGridViewContainers.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewContainers_CellClick);

            // ContainerForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 591);
            this.Controls.Add(this.dataGridViewContainers);
            this.Controls.Add(this.lblDataDisplay);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnDeleteContainer);
            this.Controls.Add(this.btnUpdateContainer);
            this.Controls.Add(this.btnAddContainer);
            this.Controls.Add(this.txtCargoType);
            this.Controls.Add(this.lblCargoType);
            this.Controls.Add(this.txtDimensions);
            this.Controls.Add(this.lblDimensions);
            this.Controls.Add(this.txtSerialNumber);
            this.Controls.Add(this.lblSerialNumber);
            this.Controls.Add(this.txtClientID);
            this.Controls.Add(this.lblClientID);
            this.Controls.Add(this.txtContainerID);
            this.Controls.Add(this.lblContainerID);
            this.Controls.Add(this.lblTitle);
            this.Name = "ContainerForm";
            this.Text = "Container Management";
            this.Load += new System.EventHandler(this.ContainerForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewContainers)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblContainerID;
        private System.Windows.Forms.TextBox txtContainerID;
        private System.Windows.Forms.Label lblClientID;
        private System.Windows.Forms.TextBox txtClientID;
        private System.Windows.Forms.Label lblSerialNumber;
        private System.Windows.Forms.TextBox txtSerialNumber;
        private System.Windows.Forms.Label lblDimensions;
        private System.Windows.Forms.TextBox txtDimensions;
        private System.Windows.Forms.Label lblCargoType;
        private System.Windows.Forms.TextBox txtCargoType;
        private System.Windows.Forms.Button btnAddContainer;
        private System.Windows.Forms.Button btnUpdateContainer;
        private System.Windows.Forms.Button btnDeleteContainer;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.DataGridView dataGridViewContainers;
        private System.Windows.Forms.Label lblDataDisplay;
    }
}
