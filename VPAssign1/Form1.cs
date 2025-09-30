using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace StockROIApp
{
    public partial class Form1 : Form
    {
        double[] companyTax = { 0.05, 0.055, 0.075, 0.063, 0.099 };

        public Form1()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
        }

        // Gradient background
        protected override void OnPaintBackground(PaintEventArgs e)
        {
            using (LinearGradientBrush brush = new LinearGradientBrush(
                this.ClientRectangle,
                Color.MediumSlateBlue,
                Color.MidnightBlue,
                90F))
            {
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                int companyIndex = comboCompany.SelectedIndex;
                if (companyIndex == -1)
                {
                    MessageBox.Show("Please select a company!");
                    return;
                }

                double buyingPrice = double.Parse(txtBuying.Text);
                double sellingPrice = double.Parse(txtSelling.Text);
                double profit = sellingPrice - buyingPrice;

                string filerStatus = rdoFiler.Checked ? "Filer" : "Non-Filer";
                double govtTaxRate = rdoFiler.Checked ? 0.02 : 0.04;

                double companyTaxAmount = 0;
                double govtTaxAmount = 0;
                double finalAmount = 0;

                if (profit > 0)
                {
                    companyTaxAmount = profit * companyTax[companyIndex];
                    govtTaxAmount = profit * govtTaxRate;
                }

                finalAmount = profit - (companyTaxAmount + govtTaxAmount);

                txtResult.Text =
                    $"** Results **\r\n" +
                    $"Company Selected: {comboCompany.SelectedItem}\r\n" +
                    $"Buying Price: {buyingPrice}\r\n" +
                    $"Selling Price: {sellingPrice}\r\n" +
                    $"Profit/Loss: {profit}\r\n" +
                    $"Company Tax: {companyTaxAmount}\r\n" +
                    $"Govt Tax ({filerStatus}): {govtTaxAmount}\r\n" +
                    $"Final ROI: {finalAmount}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnCompare_Click(object sender, EventArgs e)
        {
            try
            {
                int companyIndex = comboCompany.SelectedIndex;
                if (companyIndex == -1)
                {
                    MessageBox.Show("Please select a company first!");
                    return;
                }

                double buying = double.Parse(txtBuying.Text);
                double selling = double.Parse(txtSelling.Text);

                Form2 compareForm = new Form2(buying, selling, companyIndex);
                compareForm.Show();
            }
            catch
            {
                MessageBox.Show("Please enter valid Buying and Selling Prices before comparing.");
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("📊 ROI Stock Calculator\nEnhanced Visual Programming Assignment");
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }
    }
}
