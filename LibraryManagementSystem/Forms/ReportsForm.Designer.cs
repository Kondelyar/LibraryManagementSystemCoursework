namespace LibraryManagementSystem.Forms
{
    partial class ReportsForm
    {
        private System.Windows.Forms.Button btnTopBooks;
        private System.Windows.Forms.Button btnOverdueLoans;
        private System.Windows.Forms.Button btnCategoryStats;
        private System.Windows.Forms.Button btnActiveReaders;
        private System.Windows.Forms.DataGridView dgvReport;

        private void InitializeComponent()
        {
            this.btnTopBooks = new System.Windows.Forms.Button();
            this.btnOverdueLoans = new System.Windows.Forms.Button();
            this.btnCategoryStats = new System.Windows.Forms.Button();
            this.btnActiveReaders = new System.Windows.Forms.Button();
            this.dgvReport = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).BeginInit();
            this.SuspendLayout();
            // 
            // btnTopBooks
            // 
            this.btnTopBooks.Location = new System.Drawing.Point(12, 12);
            this.btnTopBooks.Name = "btnTopBooks";
            this.btnTopBooks.Size = new System.Drawing.Size(150, 30);
            this.btnTopBooks.TabIndex = 0;
            this.btnTopBooks.Text = "TOP-10 Popular Books";
            this.btnTopBooks.Click += new System.EventHandler(this.btnTopBooks_Click);
            // 
            // btnOverdueLoans
            // 
            this.btnOverdueLoans.Location = new System.Drawing.Point(170, 12);
            this.btnOverdueLoans.Name = "btnOverdueLoans";
            this.btnOverdueLoans.Size = new System.Drawing.Size(150, 30);
            this.btnOverdueLoans.TabIndex = 1;
            this.btnOverdueLoans.Text = "Overdue Loans";
            this.btnOverdueLoans.Click += new System.EventHandler(this.btnOverdueLoans_Click);
            // 
            // btnCategoryStats
            // 
            this.btnCategoryStats.Location = new System.Drawing.Point(328, 12);
            this.btnCategoryStats.Name = "btnCategoryStats";
            this.btnCategoryStats.Size = new System.Drawing.Size(150, 30);
            this.btnCategoryStats.TabIndex = 2;
            this.btnCategoryStats.Text = "Category Statistics";
            this.btnCategoryStats.Click += new System.EventHandler(this.btnCategoryStats_Click);
            // 
            // btnActiveReaders
            // 
            this.btnActiveReaders.Location = new System.Drawing.Point(486, 12);
            this.btnActiveReaders.Name = "btnActiveReaders";
            this.btnActiveReaders.Size = new System.Drawing.Size(150, 30);
            this.btnActiveReaders.TabIndex = 3;
            this.btnActiveReaders.Text = "Active Readers";
            this.btnActiveReaders.Click += new System.EventHandler(this.btnActiveReaders_Click);
            // 
            // dgvReport
            // 
            this.dgvReport.AllowUserToAddRows = false;
            this.dgvReport.AllowUserToDeleteRows = false;
            this.dgvReport.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReport.Location = new System.Drawing.Point(12, 55);
            this.dgvReport.Name = "dgvReport";
            this.dgvReport.ReadOnly = true;
            this.dgvReport.Size = new System.Drawing.Size(960, 493);
            this.dgvReport.TabIndex = 4;
            this.dgvReport.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvReport_CellContentClick);
            // 
            // ReportsForm
            // 
            this.ClientSize = new System.Drawing.Size(984, 561);
            this.Controls.Add(this.dgvReport);
            this.Controls.Add(this.btnActiveReaders);
            this.Controls.Add(this.btnCategoryStats);
            this.Controls.Add(this.btnOverdueLoans);
            this.Controls.Add(this.btnTopBooks);
            this.Name = "ReportsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Reports";
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).EndInit();
            this.ResumeLayout(false);

        }
    }
}