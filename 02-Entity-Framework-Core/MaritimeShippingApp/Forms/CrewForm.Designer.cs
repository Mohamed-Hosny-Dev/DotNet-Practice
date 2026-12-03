namespace MaritimeShippingApp.Forms
{
    partial class CrewForm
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
            this.lblCrewID = new System.Windows.Forms.Label();
            this.txtCrewID = new System.Windows.Forms.TextBox();
            this.lblCrewName = new System.Windows.Forms.Label();
            this.txtCrewName = new System.Windows.Forms.TextBox();
            this.lblRole = new System.Windows.Forms.Label();
            this.txtRole = new System.Windows.Forms.TextBox();
            this.btnAddCrew = new System.Windows.Forms.Button();
            this.btnUpdateCrew = new System.Windows.Forms.Button();
            this.btnDeleteCrew = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.dataGridViewCrew = new System.Windows.Forms.DataGridView();
            this.lblDataDisplay = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewCrew)).BeginInit();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Arial", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(12, 9);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(170, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Crew Management";

            // lblCrewID
            this.lblCrewID.AutoSize = true;
            this.lblCrewID.Location = new System.Drawing.Point(12, 50);
            this.lblCrewID.Name = "lblCrewID";
            this.lblCrewID.Size = new System.Drawing.Size(55, 13);
            this.lblCrewID.TabIndex = 1;
            this.lblCrewID.Text = "Crew ID:";

            // txtCrewID
            this.txtCrewID.Location = new System.Drawing.Point(120, 47);
            this.txtCrewID.Name = "txtCrewID";
            this.txtCrewID.Size = new System.Drawing.Size(200, 20);
            this.txtCrewID.TabIndex = 2;

            // lblCrewName
            this.lblCrewName.AutoSize = true;
            this.lblCrewName.Location = new System.Drawing.Point(12, 80);
            this.lblCrewName.Name = "lblCrewName";
            this.lblCrewName.Size = new System.Drawing.Size(70, 13);
            this.lblCrewName.TabIndex = 3;
            this.lblCrewName.Text = "Crew Name:";

            // txtCrewName
            this.txtCrewName.Location = new System.Drawing.Point(120, 77);
            this.txtCrewName.Name = "txtCrewName";
            this.txtCrewName.Size = new System.Drawing.Size(200, 20);
            this.txtCrewName.TabIndex = 4;

            // lblRole
            this.lblRole.AutoSize = true;
            this.lblRole.Location = new System.Drawing.Point(12, 110);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(35, 13);
            this.lblRole.TabIndex = 5;
            this.lblRole.Text = "Role:";

            // txtRole
            this.txtRole.Location = new System.Drawing.Point(120, 107);
            this.txtRole.Name = "txtRole";
            this.txtRole.Size = new System.Drawing.Size(200, 20);
            this.txtRole.TabIndex = 6;

            // btnAddCrew
            this.btnAddCrew.BackColor = System.Drawing.Color.Green;
            this.btnAddCrew.ForeColor = System.Drawing.Color.White;
            this.btnAddCrew.Location = new System.Drawing.Point(12, 140);
            this.btnAddCrew.Name = "btnAddCrew";
            this.btnAddCrew.Size = new System.Drawing.Size(100, 30);
            this.btnAddCrew.TabIndex = 7;
            this.btnAddCrew.Text = "Add";
            this.btnAddCrew.UseVisualStyleBackColor = false;
            this.btnAddCrew.Click += new System.EventHandler(this.btnAddCrew_Click);

            // btnUpdateCrew
            this.btnUpdateCrew.BackColor = System.Drawing.Color.Blue;
            this.btnUpdateCrew.ForeColor = System.Drawing.Color.White;
            this.btnUpdateCrew.Location = new System.Drawing.Point(120, 140);
            this.btnUpdateCrew.Name = "btnUpdateCrew";
            this.btnUpdateCrew.Size = new System.Drawing.Size(100, 30);
            this.btnUpdateCrew.TabIndex = 8;
            this.btnUpdateCrew.Text = "Update";
            this.btnUpdateCrew.UseVisualStyleBackColor = false;
            this.btnUpdateCrew.Click += new System.EventHandler(this.btnUpdateCrew_Click);

            // btnDeleteCrew
            this.btnDeleteCrew.BackColor = System.Drawing.Color.Red;
            this.btnDeleteCrew.ForeColor = System.Drawing.Color.White;
            this.btnDeleteCrew.Location = new System.Drawing.Point(228, 140);
            this.btnDeleteCrew.Name = "btnDeleteCrew";
            this.btnDeleteCrew.Size = new System.Drawing.Size(100, 30);
            this.btnDeleteCrew.TabIndex = 9;
            this.btnDeleteCrew.Text = "Delete";
            this.btnDeleteCrew.UseVisualStyleBackColor = false;
            this.btnDeleteCrew.Click += new System.EventHandler(this.btnDeleteCrew_Click);

            // btnClear
            this.btnClear.BackColor = System.Drawing.Color.Gray;
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(336, 140);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(100, 30);
            this.btnClear.TabIndex = 10;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            // lblDataDisplay
            this.lblDataDisplay.AutoSize = true;
            this.lblDataDisplay.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.lblDataDisplay.Location = new System.Drawing.Point(12, 180);
            this.lblDataDisplay.Name = "lblDataDisplay";
            this.lblDataDisplay.Size = new System.Drawing.Size(95, 19);
            this.lblDataDisplay.TabIndex = 11;
            this.lblDataDisplay.Text = "Crew List:";

            // dataGridViewCrew
            this.dataGridViewCrew.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewCrew.Location = new System.Drawing.Point(12, 205);
            this.dataGridViewCrew.Name = "dataGridViewCrew";
            this.dataGridViewCrew.Size = new System.Drawing.Size(760, 300);
            this.dataGridViewCrew.TabIndex = 12;
            this.dataGridViewCrew.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewCrew_CellClick);

            // CrewForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 531);
            this.Controls.Add(this.dataGridViewCrew);
            this.Controls.Add(this.lblDataDisplay);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnDeleteCrew);
            this.Controls.Add(this.btnUpdateCrew);
            this.Controls.Add(this.btnAddCrew);
            this.Controls.Add(this.txtRole);
            this.Controls.Add(this.lblRole);
            this.Controls.Add(this.txtCrewName);
            this.Controls.Add(this.lblCrewName);
            this.Controls.Add(this.txtCrewID);
            this.Controls.Add(this.lblCrewID);
            this.Controls.Add(this.lblTitle);
            this.Name = "CrewForm";
            this.Text = "Crew Management";
            this.Load += new System.EventHandler(this.CrewForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewCrew)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblCrewID;
        private System.Windows.Forms.TextBox txtCrewID;
        private System.Windows.Forms.Label lblCrewName;
        private System.Windows.Forms.TextBox txtCrewName;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.TextBox txtRole;
        private System.Windows.Forms.Button btnAddCrew;
        private System.Windows.Forms.Button btnUpdateCrew;
        private System.Windows.Forms.Button btnDeleteCrew;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.DataGridView dataGridViewCrew;
        private System.Windows.Forms.Label lblDataDisplay;
    }
}
