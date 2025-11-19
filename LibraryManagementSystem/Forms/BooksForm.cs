using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using LibraryManagementSystem.Database;

namespace LibraryManagementSystem.Forms
{
    public partial class BooksForm : Form
    {
        private int selectedBookId = -1;

        public BooksForm()
        {
            InitializeComponent();
        }

        private void BooksForm_Load(object sender, EventArgs e)
        {
            LoadBooks();
            LoadAuthors();
            LoadCategories();
            ApplyButtonStyles();
            ApplyDgvStyles();
        }
        private void ApplyDgvStyles()
        {
            // Ensure columns exist before styling
            if (dgvBooks.Columns.Count == 0) return;

            // Global styling for data rows
            dgvBooks.DefaultCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            dgvBooks.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
            dgvBooks.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.LightGray;

            // Set column header font to bold
            dgvBooks.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font(
                dgvBooks.Font.FontFamily,
                dgvBooks.Font.Size,
                System.Drawing.FontStyle.Bold
            );

            // Hides ID and renames columns
            if (dgvBooks.Columns.Contains("book_id"))
            {
                dgvBooks.Columns["book_id"].Visible = false;
            }

            if (dgvBooks.Columns.Contains("title"))
            {
                dgvBooks.Columns["title"].HeaderText = "Title";
                dgvBooks.Columns["title"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }

            if (dgvBooks.Columns.Contains("author_name"))
                dgvBooks.Columns["author_name"].HeaderText = "Author";

            if (dgvBooks.Columns.Contains("category_name"))
                dgvBooks.Columns["category_name"].HeaderText = "Category";

            if (dgvBooks.Columns.Contains("isbn"))
                dgvBooks.Columns["isbn"].HeaderText = "ISBN";

            if (dgvBooks.Columns.Contains("publisher"))
                dgvBooks.Columns["publisher"].HeaderText = "Publisher";

            // Centering and sizing for numerical fields
            if (dgvBooks.Columns.Contains("publication_year"))
            {
                dgvBooks.Columns["publication_year"].HeaderText = "Year";
                dgvBooks.Columns["publication_year"].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
                dgvBooks.Columns["publication_year"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            if (dgvBooks.Columns.Contains("pages_count"))
            {
                dgvBooks.Columns["pages_count"].HeaderText = "Pages";
                dgvBooks.Columns["pages_count"].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
                dgvBooks.Columns["pages_count"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            if (dgvBooks.Columns.Contains("is_available"))
            {
                dgvBooks.Columns["is_available"].HeaderText = "Available";
                dgvBooks.Columns["is_available"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvBooks.Columns["is_available"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
        }
        private void ApplyButtonStyles()
        {
            // Set FlatStyle to allow BackColor to be visible
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnDelete.FlatStyle = FlatStyle.Flat;

            // Styling the Add button (Green - Positive action)
            btnAdd.BackColor = System.Drawing.Color.Green;
            btnAdd.ForeColor = System.Drawing.Color.White;

            // Styling the Update button (Blue - Neutral/Warning)
            btnUpdate.BackColor = System.Drawing.Color.RoyalBlue; 
            btnUpdate.ForeColor = System.Drawing.Color.White;

            // Styling the Delete button (Red - Dangerous action)
            btnDelete.BackColor = System.Drawing.Color.Red;
            btnDelete.ForeColor = System.Drawing.Color.White;

            // Optional: Refresh button can stay neutral
            btnRefresh.UseVisualStyleBackColor = true;
        }

        private void LoadBooks()
        {
            try
            {
                using (var conn = DatabaseManager.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT b.book_id, b.title, a.full_name AS author_name, 
                               c.category_name, b.isbn, b.publication_year, 
                               b.publisher, b.pages_count, b.is_available
                        FROM Books b
                        INNER JOIN Authors a ON b.author_id = a.author_id
                        INNER JOIN Categories c ON b.category_id = c.category_id
                        ORDER BY b.title";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvBooks.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading books: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadAuthors()
        {
            try
            {
                using (var conn = DatabaseManager.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT author_id, full_name FROM Authors ORDER BY full_name";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    cmbAuthor.DisplayMember = "full_name";
                    cmbAuthor.ValueMember = "author_id";
                    cmbAuthor.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading authors: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadCategories()
        {
            try
            {
                using (var conn = DatabaseManager.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT category_id, category_name FROM Categories ORDER BY category_name";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    cmbCategory.DisplayMember = "category_name";
                    cmbCategory.ValueMember = "category_id";
                    cmbCategory.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading categories: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvBooks_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvBooks.SelectedRows.Count > 0)
            {
                var row = dgvBooks.SelectedRows[0];
                selectedBookId = Convert.ToInt32(row.Cells["book_id"].Value);
                txtTitle.Text = row.Cells["title"].Value.ToString();
                txtISBN.Text = row.Cells["isbn"].Value.ToString();
                numYear.Value = Convert.ToInt32(row.Cells["publication_year"].Value);
                txtPublisher.Text = row.Cells["publisher"].Value.ToString();
                numPages.Value = Convert.ToInt32(row.Cells["pages_count"].Value);
                chkAvailable.Checked = Convert.ToBoolean(row.Cells["is_available"].Value);

                cmbAuthor.Text = row.Cells["author_name"].Value.ToString();
                cmbCategory.Text = row.Cells["category_name"].Value.ToString();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Title is required", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = DatabaseManager.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        INSERT INTO Books (title, author_id, isbn, publication_year, 
                                         publisher, pages_count, category_id, is_available)
                        VALUES (@title, @author_id, @isbn, @year, 
                               @publisher, @pages, @category_id, @available)";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@title", txtTitle.Text);
                    cmd.Parameters.AddWithValue("@author_id", cmbAuthor.SelectedValue);
                    cmd.Parameters.AddWithValue("@isbn", txtISBN.Text);
                    cmd.Parameters.AddWithValue("@year", numYear.Value);
                    cmd.Parameters.AddWithValue("@publisher", txtPublisher.Text);
                    cmd.Parameters.AddWithValue("@pages", numPages.Value);
                    cmd.Parameters.AddWithValue("@category_id", cmbCategory.SelectedValue);
                    cmd.Parameters.AddWithValue("@available", chkAvailable.Checked);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Book added successfully", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadBooks();
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding book: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedBookId == -1)
            {
                MessageBox.Show("Please select a book to update", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = DatabaseManager.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        UPDATE Books 
                        SET title = @title, author_id = @author_id, isbn = @isbn,
                            publication_year = @year, publisher = @publisher,
                            pages_count = @pages, category_id = @category_id,
                            is_available = @available
                        WHERE book_id = @book_id";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@book_id", selectedBookId);
                    cmd.Parameters.AddWithValue("@title", txtTitle.Text);
                    cmd.Parameters.AddWithValue("@author_id", cmbAuthor.SelectedValue);
                    cmd.Parameters.AddWithValue("@isbn", txtISBN.Text);
                    cmd.Parameters.AddWithValue("@year", numYear.Value);
                    cmd.Parameters.AddWithValue("@publisher", txtPublisher.Text);
                    cmd.Parameters.AddWithValue("@pages", numPages.Value);
                    cmd.Parameters.AddWithValue("@category_id", cmbCategory.SelectedValue);
                    cmd.Parameters.AddWithValue("@available", chkAvailable.Checked);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Book updated successfully", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadBooks();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating book: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedBookId == -1)
            {
                MessageBox.Show("Please select a book to delete", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show("Are you sure you want to delete this book?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (var conn = DatabaseManager.GetConnection())
                    {
                        conn.Open();
                        string query = "DELETE FROM Books WHERE book_id = @book_id";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@book_id", selectedBookId);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Book deleted successfully", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadBooks();
                        ClearFields();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting book: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = DatabaseManager.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT b.book_id, b.title, a.full_name AS author_name, 
                               c.category_name, b.isbn, b.publication_year, 
                               b.publisher, b.pages_count, b.is_available
                        FROM Books b
                        INNER JOIN Authors a ON b.author_id = a.author_id
                        INNER JOIN Categories c ON b.category_id = c.category_id
                        WHERE b.title LIKE @search OR a.full_name LIKE @search
                        ORDER BY b.title";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    adapter.SelectCommand.Parameters.AddWithValue("@search", "%" + txtSearch.Text + "%");
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvBooks.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error searching books: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadBooks();
            ClearFields();
        }

        private void ClearFields()
        {
            selectedBookId = -1;
            txtTitle.Clear();
            txtISBN.Clear();
            txtPublisher.Clear();
            txtSearch.Clear();
            numYear.Value = 2024;
            numPages.Value = 100;
            chkAvailable.Checked = true;
            if (cmbAuthor.Items.Count > 0) cmbAuthor.SelectedIndex = 0;
            if (cmbCategory.Items.Count > 0) cmbCategory.SelectedIndex = 0;
        }

        private void dgvBooks_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}