using LibraryManagementSystem.Database;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.Forms
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            lblWelcome.Parent = pictureBox1;

            lblWelcome.AutoSize = false;

            lblWelcome.BackColor = Color.FromArgb(180, 0, 0, 0);
            lblWelcome.ForeColor = Color.White;

            lblWelcome.Size = new Size(pictureBox1.Width, 200);

            lblWelcome.Location = new Point(0, (pictureBox1.Height - 200) / 2);

            lblWelcome.TextAlign = ContentAlignment.MiddleCenter;

            this.Resize += new EventHandler(MainForm_Resize);
            if (!DatabaseManager.TestConnection())
            {
                MessageBox.Show("Cannot connect to database. Please check connection settings.",
                    "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void MainForm_Resize(object sender, EventArgs e)
        {
            const int CARD_WIDTH = 600;
            const int CARD_HEIGHT = 220;

            const int OFFSET_X = -200; 
                                     

            int parentWidth = pictureBox1.Width;
            int parentHeight = pictureBox1.Height;

            int xPos = (parentWidth - CARD_WIDTH) / 2;
            xPos += OFFSET_X;

            int yPos = (parentHeight - CARD_HEIGHT) / 2;

            lblWelcome.Location = new Point(xPos, yPos);
        }

        private void booksMenuItem_Click(object sender, EventArgs e)
        {
            var form = new BooksForm();
            form.ShowDialog();
        }

        private void authorsMenuItem_Click(object sender, EventArgs e)
        {
            var form = new AuthorsForm();
            form.ShowDialog();
        }

        private void categoriesMenuItem_Click(object sender, EventArgs e)
        {
            var form = new CategoriesForm();
            form.ShowDialog();
        }

        private void readersMenuItem_Click(object sender, EventArgs e)
        {
            var form = new ReadersForm();
            form.ShowDialog();
        }

        private void loansMenuItem_Click(object sender, EventArgs e)
        {
            var form = new LoansForm();
            form.ShowDialog();
        }

        private void reportsMenuItem_Click(object sender, EventArgs e)
        {
            var form = new ReportsForm();
            form.ShowDialog();
        }

        private void lblWelcome_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}