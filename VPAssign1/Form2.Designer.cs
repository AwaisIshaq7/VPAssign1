namespace StockROIApp
{
    partial class Form2
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvResults;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Label lblSelectedCompany;

        private void InitializeComponent()
        {
            this.dgvResults = new System.Windows.Forms.DataGridView();
            this.btnBack = new System.Windows.Forms.Button();
            this.lblSelectedCompany = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResults)).BeginInit();
            this.SuspendLayout();

            // lblSelectedCompany
            this.lblSelectedCompany.AutoSize = true;
            this.lblSelectedCompany.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblSelectedCompany.ForeColor = System.Drawing.Color.Navy;
            this.lblSelectedCompany.Location = new System.Drawing.Point(30, 20);
            this.lblSelectedCompany.Text = "Selected Company: ";

            // dgvResults
            this.dgvResults.Location = new System.Drawing.Point(30, 70);
            this.dgvResults.Size = new System.Drawing.Size(600, 250);
            this.dgvResults.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvResults.BackgroundColor = System.Drawing.Color.WhiteSmoke;
            this.dgvResults.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.LightGray;
            this.dgvResults.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.dgvResults.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvResults.EnableHeadersVisualStyles = false;

            // btnBack
            this.btnBack.Text = "⬅ Back";
            this.btnBack.Location = new System.Drawing.Point(530, 20);
            this.btnBack.Size = new System.Drawing.Size(100, 30);
            this.btnBack.BackColor = System.Drawing.Color.DarkRed;
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);

            // Form2
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.ClientSize = new System.Drawing.Size(680, 360);
            this.Controls.Add(this.lblSelectedCompany);
            this.Controls.Add(this.dgvResults);
            this.Controls.Add(this.btnBack);
            this.Text = "Company Comparison";
            ((System.ComponentModel.ISupportInitialize)(this.dgvResults)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
