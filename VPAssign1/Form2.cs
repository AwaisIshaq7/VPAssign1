using System;
using System.Data;
using System.Windows.Forms;

namespace StockROIApp
{
    public partial class Form2 : Form
    {
        double[] companyTax = { 0.05, 0.055, 0.075, 0.063, 0.099 };
        private double buyingPrice;
        private double sellingPrice;
        private int selectedCompany;

        public Form2(double buying, double selling, int companyIndex)
        {
            InitializeComponent();
            this.buyingPrice = buying;
            this.sellingPrice = selling;
            this.selectedCompany = companyIndex;

            ShowComparison();
        }

        private void ShowComparison()
        {
            double profit = sellingPrice - buyingPrice;

            lblSelectedCompany.Text = $"Selected Company: Company {selectedCompany + 1}";

            DataTable dt = new DataTable();
            dt.Columns.Add("Company");
            dt.Columns.Add("Profit");
            dt.Columns.Add("Company Tax");
            dt.Columns.Add("Govt Tax (Filer)");
            dt.Columns.Add("Final ROI (Filer)");
            dt.Columns.Add("Govt Tax (Non-Filer)");
            dt.Columns.Add("Final ROI (Non-Filer)");

            for (int i = 0; i < companyTax.Length; i++)
            {
                double compTax = profit > 0 ? profit * companyTax[i] : 0;
                double govtFiler = profit > 0 ? profit * 0.02 : 0;
                double govtNonFiler = profit > 0 ? profit * 0.04 : 0;

                double roiFiler = profit - (compTax + govtFiler);
                double roiNonFiler = profit - (compTax + govtNonFiler);

                dt.Rows.Add($"Company {i + 1}", profit, compTax, govtFiler, roiFiler, govtNonFiler, roiNonFiler);
            }

            dgvResults.DataSource = dt;

            // Highlight selected row
            dgvResults.Rows[selectedCompany].DefaultCellStyle.BackColor = System.Drawing.Color.LightGreen;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
