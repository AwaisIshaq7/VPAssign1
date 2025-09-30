namespace StockROIApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.ComboBox comboCompany;
        private System.Windows.Forms.Label lblCompany;
        private System.Windows.Forms.TextBox txtBuying;
        private System.Windows.Forms.TextBox txtSelling;
        private System.Windows.Forms.Label lblBuying;
        private System.Windows.Forms.Label lblSelling;
        private System.Windows.Forms.RadioButton rdoFiler;
        private System.Windows.Forms.RadioButton rdoNonFiler;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.TextBox txtResult;
        private System.Windows.Forms.Button btnCompare;
        private System.Windows.Forms.GroupBox grpInputs;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.comboCompany = new System.Windows.Forms.ComboBox();
            this.lblCompany = new System.Windows.Forms.Label();
            this.txtBuying = new System.Windows.Forms.TextBox();
            this.txtSelling = new System.Windows.Forms.TextBox();
            this.lblBuying = new System.Windows.Forms.Label();
            this.lblSelling = new System.Windows.Forms.Label();
            this.rdoFiler = new System.Windows.Forms.RadioButton();
            this.rdoNonFiler = new System.Windows.Forms.RadioButton();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.txtResult = new System.Windows.Forms.TextBox();
            this.btnCompare = new System.Windows.Forms.Button();
            this.grpInputs = new System.Windows.Forms.GroupBox();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.grpInputs.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.LavenderBlush;
            this.lblTitle.Location = new System.Drawing.Point(0, 33);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(420, 60);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "📊 ROI Stock Calculator";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTitle.Click += new System.EventHandler(this.lblTitle_Click);
            // 
            // comboCompany
            // 
            this.comboCompany.Items.AddRange(new object[] {
            "Company 1",
            "Company 2",
            "Company 3",
            "Company 4",
            "Company 5"});
            this.comboCompany.Location = new System.Drawing.Point(150, 40);
            this.comboCompany.Name = "comboCompany";
            this.comboCompany.Size = new System.Drawing.Size(180, 36);
            this.comboCompany.TabIndex = 1;
            // 
            // lblCompany
            // 
            this.lblCompany.AutoSize = true;
            this.lblCompany.Location = new System.Drawing.Point(20, 40);
            this.lblCompany.Name = "lblCompany";
            this.lblCompany.Size = new System.Drawing.Size(168, 28);
            this.lblCompany.TabIndex = 0;
            this.lblCompany.Text = "Select Company:";
            // 
            // txtBuying
            // 
            this.txtBuying.Location = new System.Drawing.Point(150, 80);
            this.txtBuying.Name = "txtBuying";
            this.txtBuying.Size = new System.Drawing.Size(180, 34);
            this.txtBuying.TabIndex = 3;
            // 
            // txtSelling
            // 
            this.txtSelling.Location = new System.Drawing.Point(150, 120);
            this.txtSelling.Name = "txtSelling";
            this.txtSelling.Size = new System.Drawing.Size(180, 34);
            this.txtSelling.TabIndex = 5;
            // 
            // lblBuying
            // 
            this.lblBuying.AutoSize = true;
            this.lblBuying.Location = new System.Drawing.Point(20, 80);
            this.lblBuying.Name = "lblBuying";
            this.lblBuying.Size = new System.Drawing.Size(136, 28);
            this.lblBuying.TabIndex = 2;
            this.lblBuying.Text = "Buying Price:";
            // 
            // lblSelling
            // 
            this.lblSelling.AutoSize = true;
            this.lblSelling.Location = new System.Drawing.Point(20, 120);
            this.lblSelling.Name = "lblSelling";
            this.lblSelling.Size = new System.Drawing.Size(134, 28);
            this.lblSelling.TabIndex = 4;
            this.lblSelling.Text = "Selling Price:";
            // 
            // rdoFiler
            // 
            this.rdoFiler.Checked = true;
            this.rdoFiler.Location = new System.Drawing.Point(20, 160);
            this.rdoFiler.Name = "rdoFiler";
            this.rdoFiler.Size = new System.Drawing.Size(104, 24);
            this.rdoFiler.TabIndex = 6;
            this.rdoFiler.TabStop = true;
            this.rdoFiler.Text = "Filer";
            // 
            // rdoNonFiler
            // 
            this.rdoNonFiler.Location = new System.Drawing.Point(150, 160);
            this.rdoNonFiler.Name = "rdoNonFiler";
            this.rdoNonFiler.Size = new System.Drawing.Size(104, 24);
            this.rdoNonFiler.TabIndex = 7;
            this.rdoNonFiler.Text = "Non-Filer";
            // 
            // btnCalculate
            // 
            this.btnCalculate.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.btnCalculate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalculate.ForeColor = System.Drawing.Color.White;
            this.btnCalculate.Location = new System.Drawing.Point(30, 300);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(140, 40);
            this.btnCalculate.TabIndex = 2;
            this.btnCalculate.Text = "Calculate ROI";
            this.btnCalculate.UseVisualStyleBackColor = false;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // txtResult
            // 
            this.txtResult.BackColor = System.Drawing.Color.Black;
            this.txtResult.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.txtResult.ForeColor = System.Drawing.Color.Lime;
            this.txtResult.Location = new System.Drawing.Point(30, 360);
            this.txtResult.Multiline = true;
            this.txtResult.Name = "txtResult";
            this.txtResult.ReadOnly = true;
            this.txtResult.Size = new System.Drawing.Size(350, 140);
            this.txtResult.TabIndex = 4;
            // 
            // btnCompare
            // 
            this.btnCompare.BackColor = System.Drawing.Color.OrangeRed;
            this.btnCompare.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCompare.ForeColor = System.Drawing.Color.White;
            this.btnCompare.Location = new System.Drawing.Point(200, 300);
            this.btnCompare.Name = "btnCompare";
            this.btnCompare.Size = new System.Drawing.Size(180, 40);
            this.btnCompare.TabIndex = 3;
            this.btnCompare.Text = "Compare Companies";
            this.btnCompare.UseVisualStyleBackColor = false;
            this.btnCompare.Click += new System.EventHandler(this.btnCompare_Click);
            // 
            // grpInputs
            // 
            this.grpInputs.BackColor = System.Drawing.Color.Transparent;
            this.grpInputs.Controls.Add(this.lblCompany);
            this.grpInputs.Controls.Add(this.comboCompany);
            this.grpInputs.Controls.Add(this.lblBuying);
            this.grpInputs.Controls.Add(this.txtBuying);
            this.grpInputs.Controls.Add(this.lblSelling);
            this.grpInputs.Controls.Add(this.txtSelling);
            this.grpInputs.Controls.Add(this.rdoFiler);
            this.grpInputs.Controls.Add(this.rdoNonFiler);
            this.grpInputs.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpInputs.ForeColor = System.Drawing.Color.White;
            this.grpInputs.Location = new System.Drawing.Point(30, 80);
            this.grpInputs.Name = "grpInputs";
            this.grpInputs.Size = new System.Drawing.Size(360, 200);
            this.grpInputs.TabIndex = 1;
            this.grpInputs.TabStop = false;
            this.grpInputs.Text = "Stock Information";
            // 
            // menuStrip1
            // 
            this.menuStrip1.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.helpToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(420, 33);
            this.menuStrip1.TabIndex = 5;
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.exitToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(54, 29);
            this.fileToolStripMenuItem.Text = "File";
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(141, 34);
            this.exitToolStripMenuItem.Text = "Exit";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            // 
            // helpToolStripMenuItem
            // 
            this.helpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.aboutToolStripMenuItem});
            this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            this.helpToolStripMenuItem.Size = new System.Drawing.Size(65, 29);
            this.helpToolStripMenuItem.Text = "Help";
            // 
            // aboutToolStripMenuItem
            // 
            this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            this.aboutToolStripMenuItem.Size = new System.Drawing.Size(164, 34);
            this.aboutToolStripMenuItem.Text = "About";
            this.aboutToolStripMenuItem.Click += new System.EventHandler(this.aboutToolStripMenuItem_Click);
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(420, 520);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.grpInputs);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.btnCompare);
            this.Controls.Add(this.txtResult);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "ROI Stock Calculator";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.grpInputs.ResumeLayout(false);
            this.grpInputs.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
