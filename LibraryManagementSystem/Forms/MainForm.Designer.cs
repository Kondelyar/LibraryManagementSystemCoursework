namespace LibraryManagementSystem.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem booksMenuItem;
        private System.Windows.Forms.ToolStripMenuItem authorsMenuItem;
        private System.Windows.Forms.ToolStripMenuItem categoriesMenuItem;
        private System.Windows.Forms.ToolStripMenuItem readersMenuItem;
        private System.Windows.Forms.ToolStripMenuItem loansMenuItem;
        private System.Windows.Forms.ToolStripMenuItem reportsMenuItem;
        private System.Windows.Forms.Label lblWelcome;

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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.booksMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.authorsMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.categoriesMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.readersMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.loansMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.reportsMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.booksMenuItem,
            this.authorsMenuItem,
            this.categoriesMenuItem,
            this.readersMenuItem,
            this.loansMenuItem,
            this.reportsMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1000, 24);
            this.menuStrip1.TabIndex = 0;
            // 
            // booksMenuItem
            // 
            this.booksMenuItem.Name = "booksMenuItem";
            this.booksMenuItem.Size = new System.Drawing.Size(51, 20);
            this.booksMenuItem.Text = "Books";
            this.booksMenuItem.Click += new System.EventHandler(this.booksMenuItem_Click);
            // 
            // authorsMenuItem
            // 
            this.authorsMenuItem.Name = "authorsMenuItem";
            this.authorsMenuItem.Size = new System.Drawing.Size(61, 20);
            this.authorsMenuItem.Text = "Authors";
            this.authorsMenuItem.Click += new System.EventHandler(this.authorsMenuItem_Click);
            // 
            // categoriesMenuItem
            // 
            this.categoriesMenuItem.Name = "categoriesMenuItem";
            this.categoriesMenuItem.Size = new System.Drawing.Size(75, 20);
            this.categoriesMenuItem.Text = "Categories";
            this.categoriesMenuItem.Click += new System.EventHandler(this.categoriesMenuItem_Click);
            // 
            // readersMenuItem
            // 
            this.readersMenuItem.Name = "readersMenuItem";
            this.readersMenuItem.Size = new System.Drawing.Size(60, 20);
            this.readersMenuItem.Text = "Readers";
            this.readersMenuItem.Click += new System.EventHandler(this.readersMenuItem_Click);
            // 
            // loansMenuItem
            // 
            this.loansMenuItem.Name = "loansMenuItem";
            this.loansMenuItem.Size = new System.Drawing.Size(50, 20);
            this.loansMenuItem.Text = "Loans";
            this.loansMenuItem.Click += new System.EventHandler(this.loansMenuItem_Click);
            // 
            // reportsMenuItem
            // 
            this.reportsMenuItem.Name = "reportsMenuItem";
            this.reportsMenuItem.Size = new System.Drawing.Size(59, 20);
            this.reportsMenuItem.Text = "Reports";
            this.reportsMenuItem.Click += new System.EventHandler(this.reportsMenuItem_Click);
            // 
            // lblWelcome
            // 
            this.lblWelcome.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold);
            this.lblWelcome.Location = new System.Drawing.Point(0, 24);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(1000, 576);
            this.lblWelcome.TabIndex = 1;
            this.lblWelcome.Text = "Library Management System\r\nSelect menu item to start";
            this.lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblWelcome.Click += new System.EventHandler(this.lblWelcome_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, 24);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1000, 576);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Library Management System";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.PictureBox pictureBox1;
    }
}