using LibraryManagementSystem.Database;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Xml;

namespace LibraryManagementSystem.Forms
{
    public partial class LoansForm : Form
    {
        private int selectedLoanId = -1;

        public LoansForm()
        {
            InitializeComponent();
        }

        private void LoansForm_Load(object sender, EventArgs e)
        {
            dtpLoanDate.Value = DateTime.Now;
            dtpDueDate.Value = DateTime.Now.AddDays(30);
            LoadLoans();
            LoadAvailableBooks();
            LoadReaders();
        }

        private void LoadLoans()
        {
            try
            {
                using (var conn = DatabaseManager.GetConnection())
                {
                    conn.Open();

                    // автоматичне оновлення прострочених позик
                    string updateOverdueQuery = @"
                UPDATE Loans
                SET status = 'overdue'
                WHERE (status = 'active' OR status = 'overdue') 
                  AND return_date IS NULL 
                  AND DATEDIFF(DAY, due_date, GETDATE()) > 0";

                    SqlCommand updateCmd = new SqlCommand(updateOverdueQuery, conn);
                    updateCmd.ExecuteNonQuery();

                    // формуємо фільтр по радіокнопках
                    string filter = "";
                    if (rbAll.Checked)
                        filter = ""; //всі позики
                    else if (rbActive.Checked)
                        filter = "WHERE l.status = 'active'";
                    else if (rbReturned.Checked)
                        filter = "WHERE l.status = 'returned'";
                    else if (rbOverdue.Checked)
                        filter = "WHERE l.status = 'overdue'";

                    // завантаження даних з обчисленням прострочених днів
                    string query = $@"
                SELECT 
                    l.loan_id,
                    b.title AS book_title,
                    r.full_name AS reader_name,
                    r.reader_type,
                    l.loan_date,
                    l.due_date,
                    l.return_date,
                    l.status,
                    CASE 
                        WHEN l.return_date IS NULL AND l.status = 'overdue' 
                        THEN DATEDIFF(DAY, l.due_date, GETDATE())
                        ELSE 0
                    END AS days_overdue
                FROM Loans l
                INNER JOIN Books b ON l.book_id = b.book_id
                INNER JOIN Readers r ON l.reader_id = r.reader_id
                {filter}
                ORDER BY l.loan_date DESC";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvLoans.DataSource = dt;

                    ApplyDgvStyles();
                    ApplyButtonStyles();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading loans: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyDgvStyles()
        {
            // Ensure columns exist before styling
            if (dgvLoans.Columns.Count == 0) return;

            // 1. Hide the technical ID column
            if (dgvLoans.Columns.Contains("loan_id"))
            {
                dgvLoans.Columns["loan_id"].Visible = false;
            }

            // 2. Rename headers to be user-friendly (English)
            if (dgvLoans.Columns.Contains("book_title"))
                dgvLoans.Columns["book_title"].HeaderText = "Book Title";

            if (dgvLoans.Columns.Contains("reader_name"))
                dgvLoans.Columns["reader_name"].HeaderText = "Reader Name";

            if (dgvLoans.Columns.Contains("reader_type"))
                dgvLoans.Columns["reader_type"].HeaderText = "Type";

            if (dgvLoans.Columns.Contains("loan_date"))
                dgvLoans.Columns["loan_date"].HeaderText = "Loan Date";

            if (dgvLoans.Columns.Contains("due_date"))
                dgvLoans.Columns["due_date"].HeaderText = "Due Date";

            if (dgvLoans.Columns.Contains("return_date"))
                dgvLoans.Columns["return_date"].HeaderText = "Return Date";

            if (dgvLoans.Columns.Contains("status"))
                dgvLoans.Columns["status"].HeaderText = "Status";

            if (dgvLoans.Columns.Contains("days_overdue"))
                dgvLoans.Columns["days_overdue"].HeaderText = "Overdue Days";

            // 3. Improve readability and set cell style

            // Set alternating row color
            dgvLoans.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);

            // Allow text to wrap for long titles (if needed) and adjust row height automatically
            dgvLoans.DefaultCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            dgvLoans.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;

            // 4. Set column widths (Book Title and Reader Name should fill space)
            if (dgvLoans.Columns.Contains("book_title"))
                dgvLoans.Columns["book_title"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            if (dgvLoans.Columns.Contains("reader_name"))
                dgvLoans.Columns["reader_name"].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;

            if (dgvLoans.Columns.Contains("days_overdue"))
            {
                // Center text in the Overdue Days column for better visibility
                dgvLoans.Columns["days_overdue"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvLoans.Columns["days_overdue"].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
            }

            // Set column header font to bold
            dgvLoans.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font(
                dgvLoans.Font.FontFamily,
                dgvLoans.Font.Size,
                System.Drawing.FontStyle.Bold
            );
        }

        private void LoadAvailableBooks()
        {
            try
            {
                using (var conn = DatabaseManager.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT b.book_id, CONCAT(b.title, ' - ', a.full_name) AS display_name
                        FROM Books b
                        INNER JOIN Authors a ON b.author_id = a.author_id
                        WHERE b.is_available = 1
                        ORDER BY b.title";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    cmbBook.DisplayMember = "display_name";
                    cmbBook.ValueMember = "book_id";
                    cmbBook.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading books: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ApplyButtonStyles()
        {
            // Забезпечуємо відображення кольору
            btnLoanBook.FlatStyle = FlatStyle.Flat;
            btnReturnBook.FlatStyle = FlatStyle.Flat;
            btnDeleteLoan.FlatStyle = FlatStyle.Flat;

            // Видати книгу (Green - Позитивна дія)
            btnLoanBook.BackColor = System.Drawing.Color.Green;
            btnLoanBook.ForeColor = System.Drawing.Color.White;

            // Повернути книгу (RoyalBlue - Завершення транзакції)
            btnReturnBook.BackColor = System.Drawing.Color.RoyalBlue;
            btnReturnBook.ForeColor = System.Drawing.Color.White;

            // Видалити позику (Red - Небезпечна дія)
            btnDeleteLoan.BackColor = System.Drawing.Color.Red;
            btnDeleteLoan.ForeColor = System.Drawing.Color.White;

            // Оновити список
            btnRefresh.UseVisualStyleBackColor = true;
        }
        private void LoadReaders()
        {
            try
            {
                using (var conn = DatabaseManager.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT reader_id, CONCAT(full_name, ' (', reader_type, ')') AS display_name
                        FROM Readers
                        ORDER BY full_name";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    cmbReader.DisplayMember = "display_name";
                    cmbReader.ValueMember = "reader_id";
                    cmbReader.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading readers: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLoanBook_Click(object sender, EventArgs e)
        {
            if (cmbBook.SelectedValue == null || cmbReader.SelectedValue == null)
            {
                MessageBox.Show("Please select book and reader", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dtpLoanDate.Value.Date > dtpDueDate.Value.Date)
            {
                MessageBox.Show(
                    "Loan date cannot be later than the book return date.",
                    "Input error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            try
            {
                using (var conn = DatabaseManager.GetConnection())
                {
                    conn.Open();
                    using (var transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            // Insert loan record
                            string insertQuery = @"
                                INSERT INTO Loans (book_id, reader_id, loan_date, due_date, status)
                                VALUES (@book_id, @reader_id, @loan_date, @due_date, 'active')";

                            SqlCommand cmd = new SqlCommand(insertQuery, conn, transaction);
                            cmd.Parameters.AddWithValue("@book_id", cmbBook.SelectedValue);
                            cmd.Parameters.AddWithValue("@reader_id", cmbReader.SelectedValue);
                            cmd.Parameters.AddWithValue("@loan_date", dtpLoanDate.Value.Date);
                            cmd.Parameters.AddWithValue("@due_date", dtpDueDate.Value.Date);
                            cmd.ExecuteNonQuery();

                            // Update book availability
                            string updateQuery = "UPDATE Books SET is_available = 0 WHERE book_id = @book_id";
                            cmd = new SqlCommand(updateQuery, conn, transaction);
                            cmd.Parameters.AddWithValue("@book_id", cmbBook.SelectedValue);
                            cmd.ExecuteNonQuery();

                            transaction.Commit();
                            MessageBox.Show("Book loaned successfully", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                            LoadLoans();
                            LoadAvailableBooks();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loaning book: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReturnBook_Click(object sender, EventArgs e)
        {
            if (dgvLoans.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a loan to return", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dgvLoans.SelectedRows[0];
            int loanId = Convert.ToInt32(row.Cells["loan_id"].Value);
            string status = row.Cells["status"].Value.ToString();

            if (status == "returned")
            {
                MessageBox.Show("This book is already returned", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                using (var conn = DatabaseManager.GetConnection())
                {
                    conn.Open();
                    using (var transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            // Get book_id
                            string getBookQuery = "SELECT book_id FROM Loans WHERE loan_id = @loan_id";
                            SqlCommand cmd = new SqlCommand(getBookQuery, conn, transaction);
                            cmd.Parameters.AddWithValue("@loan_id", loanId);
                            int bookId = (int)cmd.ExecuteScalar();

                            // Update loan record
                            string updateLoanQuery = @"
                                UPDATE Loans 
                                SET return_date = @return_date, status = 'returned'
                                WHERE loan_id = @loan_id";

                            cmd = new SqlCommand(updateLoanQuery, conn, transaction);
                            cmd.Parameters.AddWithValue("@loan_id", loanId);
                            cmd.Parameters.AddWithValue("@return_date", DateTime.Now);
                            cmd.ExecuteNonQuery();

                            // Update book availability
                            string updateBookQuery = "UPDATE Books SET is_available = 1 WHERE book_id = @book_id";
                            cmd = new SqlCommand(updateBookQuery, conn, transaction);
                            cmd.Parameters.AddWithValue("@book_id", bookId);
                            cmd.ExecuteNonQuery();

                            transaction.Commit();
                            MessageBox.Show("Book returned successfully", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                            LoadLoans();
                            LoadAvailableBooks();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error returning book: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnDeleteLoan_Click(object sender, EventArgs e)
        {
            if (dgvLoans.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a loan to delete", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dgvLoans.SelectedRows[0];
            int loanId = Convert.ToInt32(row.Cells["loan_id"].Value);
            string status = row.Cells["status"].Value.ToString();

            var result = MessageBox.Show("Are you sure you want to delete this loan?",
                "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                using (var conn = DatabaseManager.GetConnection())
                {
                    conn.Open();
                    using (var transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            // отримуємо book_id
                            string getBookQuery = "SELECT book_id FROM Loans WHERE loan_id = @loan_id";
                            SqlCommand cmd = new SqlCommand(getBookQuery, conn, transaction);
                            cmd.Parameters.AddWithValue("@loan_id", loanId);
                            int bookId = (int)cmd.ExecuteScalar();

                            // видаляємо запис позики
                            string deleteQuery = "DELETE FROM Loans WHERE loan_id = @loan_id";
                            cmd = new SqlCommand(deleteQuery, conn, transaction);
                            cmd.Parameters.AddWithValue("@loan_id", loanId);
                            cmd.ExecuteNonQuery();

                            // якщо книга не повернута, робимо її доступною
                            if (status != "returned")
                            {
                                string updateBookQuery = "UPDATE Books SET is_available = 1 WHERE book_id = @book_id";
                                cmd = new SqlCommand(updateBookQuery, conn, transaction);
                                cmd.Parameters.AddWithValue("@book_id", bookId);
                                cmd.ExecuteNonQuery();
                            }

                            transaction.Commit();
                            MessageBox.Show("Loan deleted successfully", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                            LoadLoans();
                            LoadAvailableBooks();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting loan: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void rbFilter_CheckedChanged(object sender, EventArgs e)
        {
            LoadLoans();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadLoans();
            LoadAvailableBooks();
            LoadReaders();
        }

        private void dgvLoans_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}