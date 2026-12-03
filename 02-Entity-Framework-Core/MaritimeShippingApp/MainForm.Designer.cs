namespace MaritimeShippingApp
{
    partial class MainForm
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
            lblSubtitle = new System.Windows.Forms.Label();
            btnVessels = new System.Windows.Forms.Button();
            btnPorts = new System.Windows.Forms.Button();
            btnClients = new System.Windows.Forms.Button();
            btnCrew = new System.Windows.Forms.Button();
            btnContainers = new System.Windows.Forms.Button();
            btnVoyages = new System.Windows.Forms.Button();
            btnInquiries = new System.Windows.Forms.Button();
            btnExit = new System.Windows.Forms.Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Arial", 24F, System.Drawing.FontStyle.Bold);
            lblTitle.Location = new System.Drawing.Point(168, 115);
            lblTitle.Margin = new System.Windows.Forms.Padding(10, 0, 10, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(1521, 93);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Maritime Shipping & Container Logistics";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Italic);
            lblSubtitle.Location = new System.Drawing.Point(332, 270);
            lblSubtitle.Margin = new System.Windows.Forms.Padding(10, 0, 10, 0);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new System.Drawing.Size(395, 45);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Management System";
            // 
            // btnVessels
            // 
            btnVessels.BackColor = System.Drawing.Color.FromArgb(0, 102, 204);
            btnVessels.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
            btnVessels.ForeColor = System.Drawing.Color.White;
            btnVessels.Location = new System.Drawing.Point(332, 500);
            btnVessels.Margin = new System.Windows.Forms.Padding(10, 12, 10, 12);
            btnVessels.Name = "btnVessels";
            btnVessels.Size = new System.Drawing.Size(1000, 230);
            btnVessels.TabIndex = 2;
            btnVessels.Text = "⚓ Vessel Management";
            btnVessels.UseVisualStyleBackColor = false;
            btnVessels.Click += btnVessels_Click;
            // 
            // btnPorts
            // 
            btnPorts.BackColor = System.Drawing.Color.FromArgb(0, 153, 76);
            btnPorts.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
            btnPorts.ForeColor = System.Drawing.Color.White;
            btnPorts.Location = new System.Drawing.Point(332, 808);
            btnPorts.Margin = new System.Windows.Forms.Padding(10, 12, 10, 12);
            btnPorts.Name = "btnPorts";
            btnPorts.Size = new System.Drawing.Size(1000, 230);
            btnPorts.TabIndex = 3;
            btnPorts.Text = "🏗️ Port Management";
            btnPorts.UseVisualStyleBackColor = false;
            btnPorts.Click += btnPorts_Click;
            // 
            // btnClients
            // 
            btnClients.BackColor = System.Drawing.Color.FromArgb(204, 102, 0);
            btnClients.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
            btnClients.ForeColor = System.Drawing.Color.White;
            btnClients.Location = new System.Drawing.Point(332, 1115);
            btnClients.Margin = new System.Windows.Forms.Padding(10, 12, 10, 12);
            btnClients.Name = "btnClients";
            btnClients.Size = new System.Drawing.Size(1000, 230);
            btnClients.TabIndex = 4;
            btnClients.Text = "👥 Client Management";
            btnClients.UseVisualStyleBackColor = false;
            btnClients.Click += btnClients_Click;
            // 
            // btnCrew
            // 
            btnCrew.BackColor = System.Drawing.Color.FromArgb(153, 0, 76);
            btnCrew.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
            btnCrew.ForeColor = System.Drawing.Color.White;
            btnCrew.Location = new System.Drawing.Point(332, 1422);
            btnCrew.Margin = new System.Windows.Forms.Padding(10, 12, 10, 12);
            btnCrew.Name = "btnCrew";
            btnCrew.Size = new System.Drawing.Size(1000, 230);
            btnCrew.TabIndex = 5;
            btnCrew.Text = "👨‍✈️ Crew Management";
            btnCrew.UseVisualStyleBackColor = false;
            btnCrew.Click += btnCrew_Click;
            // 
            // btnContainers
            // 
            btnContainers.BackColor = System.Drawing.Color.FromArgb(153, 102, 0);
            btnContainers.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
            btnContainers.ForeColor = System.Drawing.Color.White;
            btnContainers.Location = new System.Drawing.Point(332, 1730);
            btnContainers.Margin = new System.Windows.Forms.Padding(10, 12, 10, 12);
            btnContainers.Name = "btnContainers";
            btnContainers.Size = new System.Drawing.Size(1000, 230);
            btnContainers.TabIndex = 6;
            btnContainers.Text = "📦 Container Management";
            btnContainers.UseVisualStyleBackColor = false;
            btnContainers.Click += btnContainers_Click;
            // 
            // btnVoyages
            // 
            btnVoyages.BackColor = System.Drawing.Color.FromArgb(0, 102, 153);
            btnVoyages.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
            btnVoyages.ForeColor = System.Drawing.Color.White;
            btnVoyages.Location = new System.Drawing.Point(332, 2038);
            btnVoyages.Margin = new System.Windows.Forms.Padding(10, 12, 10, 12);
            btnVoyages.Name = "btnVoyages";
            btnVoyages.Size = new System.Drawing.Size(1000, 230);
            btnVoyages.TabIndex = 7;
            btnVoyages.Text = "🌊 Voyage Management";
            btnVoyages.UseVisualStyleBackColor = false;
            btnVoyages.Click += btnVoyages_Click;
            // 
            // btnInquiries
            // 
            btnInquiries.BackColor = System.Drawing.Color.FromArgb(102, 51, 153);
            btnInquiries.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
            btnInquiries.ForeColor = System.Drawing.Color.White;
            btnInquiries.Location = new System.Drawing.Point(332, 2345);
            btnInquiries.Margin = new System.Windows.Forms.Padding(10, 12, 10, 12);
            btnInquiries.Name = "btnInquiries";
            btnInquiries.Size = new System.Drawing.Size(1000, 230);
            btnInquiries.TabIndex = 8;
            btnInquiries.Text = "📊 System Inquiries";
            btnInquiries.UseVisualStyleBackColor = false;
            btnInquiries.Click += btnInquiries_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = System.Drawing.Color.FromArgb(128, 128, 128);
            btnExit.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            btnExit.ForeColor = System.Drawing.Color.White;
            btnExit.Location = new System.Drawing.Point(332, 2652);
            btnExit.Margin = new System.Windows.Forms.Padding(10, 12, 10, 12);
            btnExit.Name = "btnExit";
            btnExit.Size = new System.Drawing.Size(1000, 192);
            btnExit.TabIndex = 9;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(20F, 50F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            ClientSize = new System.Drawing.Size(2195, 2108);
            Controls.Add(btnExit);
            Controls.Add(btnInquiries);
            Controls.Add(btnVoyages);
            Controls.Add(btnContainers);
            Controls.Add(btnCrew);
            Controls.Add(btnClients);
            Controls.Add(btnPorts);
            Controls.Add(btnVessels);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            Margin = new System.Windows.Forms.Padding(10, 12, 10, 12);
            Name = "MainForm";
            Text = "Maritime Shipping & Container Logistics System";
            Load += MainForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Button btnVessels;
        private System.Windows.Forms.Button btnPorts;
        private System.Windows.Forms.Button btnClients;
        private System.Windows.Forms.Button btnCrew;
        private System.Windows.Forms.Button btnContainers;
        private System.Windows.Forms.Button btnVoyages;
        private System.Windows.Forms.Button btnInquiries;
        private System.Windows.Forms.Button btnExit;
    }
}

