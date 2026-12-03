namespace MaritimeShippingApp.Forms
{
    partial class InquiriesForm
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
            this.lblSelectInquiry = new System.Windows.Forms.Label();
            this.cmbInquiries = new System.Windows.Forms.ComboBox();
            this.btnExecuteInquiry = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnExportResults = new System.Windows.Forms.Button();
            this.lblResults = new System.Windows.Forms.Label();
            this.dataGridViewResults = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewResults)).BeginInit();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Arial", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(12, 9);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(300, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "System Inquiries & Reports";

            // lblSelectInquiry
            this.lblSelectInquiry.AutoSize = true;
            this.lblSelectInquiry.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.lblSelectInquiry.Location = new System.Drawing.Point(12, 50);
            this.lblSelectInquiry.Name = "lblSelectInquiry";
            this.lblSelectInquiry.Size = new System.Drawing.Size(150, 19);
            this.lblSelectInquiry.TabIndex = 1;
            this.lblSelectInquiry.Text = "Select an Inquiry:";

            // cmbInquiries
            this.cmbInquiries.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbInquiries.FormattingEnabled = true;
            this.cmbInquiries.Location = new System.Drawing.Point(12, 75);
            this.cmbInquiries.Name = "cmbInquiries";
            this.cmbInquiries.Size = new System.Drawing.Size(500, 21);
            this.cmbInquiries.TabIndex = 2;

            // btnExecuteInquiry
            this.btnExecuteInquiry.BackColor = System.Drawing.Color.FromArgb(0, 102, 204);
            this.btnExecuteInquiry.ForeColor = System.Drawing.Color.White;
            this.btnExecuteInquiry.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnExecuteInquiry.Location = new System.Drawing.Point(12, 110);
            this.btnExecuteInquiry.Name = "btnExecuteInquiry";
            this.btnExecuteInquiry.Size = new System.Drawing.Size(120, 35);
            this.btnExecuteInquiry.TabIndex = 3;
            this.btnExecuteInquiry.Text = "Execute";
            this.btnExecuteInquiry.UseVisualStyleBackColor = false;
            this.btnExecuteInquiry.Click += new System.EventHandler(this.btnExecuteInquiry_Click);

            // btnClear
            this.btnClear.BackColor = System.Drawing.Color.Gray;
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnClear.Location = new System.Drawing.Point(140, 110);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(120, 35);
            this.btnClear.TabIndex = 4;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            // btnExportResults
            this.btnExportResults.BackColor = System.Drawing.Color.FromArgb(0, 153, 76);
            this.btnExportResults.ForeColor = System.Drawing.Color.White;
            this.btnExportResults.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnExportResults.Location = new System.Drawing.Point(268, 110);
            this.btnExportResults.Name = "btnExportResults";
            this.btnExportResults.Size = new System.Drawing.Size(120, 35);
            this.btnExportResults.TabIndex = 5;
            this.btnExportResults.Text = "Export (CSV)";
            this.btnExportResults.UseVisualStyleBackColor = false;
            this.btnExportResults.Click += new System.EventHandler(this.btnExportResults_Click);

            // lblResults
            this.lblResults.AutoSize = true;
            this.lblResults.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.lblResults.Location = new System.Drawing.Point(12, 160);
            this.lblResults.Name = "lblResults";
            this.lblResults.Size = new System.Drawing.Size(100, 19);
            this.lblResults.TabIndex = 6;
            this.lblResults.Text = "Results:";

            // dataGridViewResults
            this.dataGridViewResults.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewResults.Location = new System.Drawing.Point(12, 185);
            this.dataGridViewResults.Name = "dataGridViewResults";
            this.dataGridViewResults.Size = new System.Drawing.Size(760, 400);
            this.dataGridViewResults.TabIndex = 7;

            // InquiriesForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 611);
            this.Controls.Add(this.dataGridViewResults);
            this.Controls.Add(this.lblResults);
            this.Controls.Add(this.btnExportResults);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnExecuteInquiry);
            this.Controls.Add(this.cmbInquiries);
            this.Controls.Add(this.lblSelectInquiry);
            this.Controls.Add(this.lblTitle);
            this.Name = "InquiriesForm";
            this.Text = "System Inquiries & Reports";
            this.Load += new System.EventHandler(this.InquiriesForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewResults)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSelectInquiry;
        private System.Windows.Forms.ComboBox cmbInquiries;
        private System.Windows.Forms.Button btnExecuteInquiry;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnExportResults;
        private System.Windows.Forms.Label lblResults;
        private System.Windows.Forms.DataGridView dataGridViewResults;
    }
}
