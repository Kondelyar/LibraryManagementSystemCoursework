using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using LibraryManagementSystem.Database;

namespace LibraryManagementSystem.Forms
{
    public partial class ReportsForm : Form
    {
        public ReportsForm()
        {
            InitializeComponent();
        }
        private void ApplyReportStyles()
        {
            // Ensure columns exist and the DGV is the data source owner
            if (dgvReport.Columns.Count == 0) return;

            // Base styling for readability
            dgvReport.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            dgvReport.DefaultCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            dgvReport.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;

            // Set all columns initially to fit content
            foreach (DataGridViewColumn col in dgvReport.Columns)
            {
                col.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
            }

            // Set column header font to bold
            dgvReport.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font(
                dgvReport.Font.FontFamily,
                dgvReport.Font.Size,
                System.Drawing.FontStyle.Bold
            );
        }
        private void btnTopBooks_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = DatabaseManager.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT TOP 10
                            b.title,
                            a.full_name AS author_name,
                            COUNT(l.loan_id) AS loan_count
                        FROM Books b
                        INNER JOIN Authors a ON b.author_id = a.author_id
                        LEFT JOIN Loans l ON b.book_id = l.book_id
                        GROUP BY b.title, a.full_name
                        ORDER BY loan_count DESC";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvReport.DataSource = dt;
                }

                // 1. Apply general styles
                ApplyReportStyles();

                // 2. Apply specific column renaming and sizing
                if (dgvReport.Columns.Contains("title"))
                {
                    dgvReport.Columns["title"].HeaderText = "Book Title";
                    dgvReport.Columns["title"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; // Fill available space
                }
                if (dgvReport.Columns.Contains("author_name"))
                    dgvReport.Columns["author_name"].HeaderText = "Author";

                if (dgvReport.Columns.Contains("loan_count"))
                {
                    dgvReport.Columns["loan_count"].HeaderText = "Loan Count";
                    dgvReport.Columns["loan_count"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnOverdueLoans_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = DatabaseManager.GetConnection())
                {
                    conn.Open();

                    string query = @"
                SELECT 
                    l.loan_id,
                    b.title,
                    r.full_name AS reader_name,
                    l.loan_date,
                    l.due_date,
                    l.status,
                    DATEDIFF(DAY, l.due_date, GETDATE()) AS days_overdue
                FROM Loans l
                INNER JOIN Books b ON l.book_id = b.book_id
                INNER JOIN Readers r ON l.reader_id = r.reader_id
                WHERE l.status = 'overdue'
                ORDER BY days_overdue DESC";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvReport.DataSource = dt;
                }

                // 1. Apply general styles
                ApplyReportStyles();

                // 2. Apply specific column renaming and sizing
                if (dgvReport.Columns.Contains("loan_id"))
                    dgvReport.Columns["loan_id"].Visible = false;

                if (dgvReport.Columns.Contains("title"))
                {
                    dgvReport.Columns["title"].HeaderText = "Book Title";
                    dgvReport.Columns["title"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }
                if (dgvReport.Columns.Contains("reader_name"))
                    dgvReport.Columns["reader_name"].HeaderText = "Reader";

                if (dgvReport.Columns.Contains("loan_date"))
                    dgvReport.Columns["loan_date"].HeaderText = "Loan Date";
                if (dgvReport.Columns.Contains("due_date"))
                    dgvReport.Columns["due_date"].HeaderText = "Due Date";
                if (dgvReport.Columns.Contains("status"))
                    dgvReport.Columns["status"].HeaderText = "Status";

                if (dgvReport.Columns.Contains("days_overdue"))
                {
                    dgvReport.Columns["days_overdue"].HeaderText = "Days Overdue";
                    dgvReport.Columns["days_overdue"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void btnCategoryStats_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = DatabaseManager.GetConnection())
                {
                    conn.Open();
                    string query = @"
                SELECT 
                    c.category_name,
                    COUNT(b.book_id) AS total_books,
                    SUM(CASE WHEN b.is_available = 1 THEN 1 ELSE 0 END) AS available_books,
                    SUM(CASE WHEN b.is_available = 0 THEN 1 ELSE 0 END) AS loaned_books
                FROM Categories c
                LEFT JOIN Books b ON c.category_id = b.category_id
                GROUP BY c.category_name
                ORDER BY total_books DESC";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvReport.DataSource = dt;
                }

                // 1. Apply general styles
                ApplyReportStyles();

                // 2. Apply specific column renaming and sizing
                if (dgvReport.Columns.Contains("category_name"))
                {
                    dgvReport.Columns["category_name"].HeaderText = "Category Name";
                    dgvReport.Columns["category_name"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }

                if (dgvReport.Columns.Contains("total_books"))
                {
                    dgvReport.Columns["total_books"].HeaderText = "Total Books";
                    dgvReport.Columns["total_books"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }

                if (dgvReport.Columns.Contains("available_books"))
                {
                    dgvReport.Columns["available_books"].HeaderText = "Available";
                    dgvReport.Columns["available_books"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }

                if (dgvReport.Columns.Contains("loaned_books"))
                {
                    dgvReport.Columns["loaned_books"].HeaderText = "Loaned";
                    dgvReport.Columns["loaned_books"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnActiveReaders_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = DatabaseManager.GetConnection())
                {
                    conn.Open();
                    string query = @"
                SELECT TOP 10
                    r.full_name,
                    r.reader_type,
                    COUNT(l.loan_id) AS total_loans,
                    SUM(CASE WHEN l.status = 'active' THEN 1 ELSE 0 END) AS active_loans
                FROM Readers r
                LEFT JOIN Loans l ON r.reader_id = l.reader_id
                GROUP BY r.full_name, r.reader_type
                HAVING COUNT(l.loan_id) > 0
                ORDER BY total_loans DESC";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvReport.DataSource = dt;
                }

                // 1. Apply general styles
                ApplyReportStyles();

                // 2. Apply specific column renaming and sizing
                if (dgvReport.Columns.Contains("full_name"))
                {
                    dgvReport.Columns["full_name"].HeaderText = "Reader Name";
                    dgvReport.Columns["full_name"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }

                if (dgvReport.Columns.Contains("reader_type"))
                    dgvReport.Columns["reader_type"].HeaderText = "Type";

                if (dgvReport.Columns.Contains("total_loans"))
                {
                    dgvReport.Columns["total_loans"].HeaderText = "Total Loans";
                    dgvReport.Columns["total_loans"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }

                if (dgvReport.Columns.Contains("active_loans"))
                {
                    dgvReport.Columns["active_loans"].HeaderText = "Active Loans";
                    dgvReport.Columns["active_loans"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvReport_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}