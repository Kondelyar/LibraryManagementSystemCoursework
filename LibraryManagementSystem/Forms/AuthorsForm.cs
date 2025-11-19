using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using LibraryManagementSystem.Database;

namespace LibraryManagementSystem.Forms
{
    public partial class AuthorsForm : Form
    {
        private int selectedAuthorId = -1;

        public AuthorsForm()
        {
            InitializeComponent();
        }

        private void AuthorsForm_Load(object sender, EventArgs e)
        {
            LoadAuthors();
        }

        private void LoadAuthors()
        {
            try
            {
                using (var conn = DatabaseManager.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT * FROM Authors ORDER BY full_name";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvAuthors.DataSource = dt;

                    // Apply styling immediately after data is loaded
                    ApplyDgvStyles();
                    ApplyButtonStyles();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading authors: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyDgvStyles()
        {
            // Ensure columns exist before styling
            if (dgvAuthors.Columns.Count == 0) return;

            // 1. Hide the technical ID column
            if (dgvAuthors.Columns.Contains("author_id"))
            {
                dgvAuthors.Columns["author_id"].Visible = false;
            }

            // 2. Rename headers to be user-friendly
            if (dgvAuthors.Columns.Contains("full_name"))
                dgvAuthors.Columns["full_name"].HeaderText = "Full Name";

            if (dgvAuthors.Columns.Contains("country"))
                dgvAuthors.Columns["country"].HeaderText = "Country";

            if (dgvAuthors.Columns.Contains("biography"))
                dgvAuthors.Columns["biography"].HeaderText = "Biography";

            // 3. Improve readability (wrap text and alternating rows)

            // Allow text to wrap to show full biography
            dgvAuthors.DefaultCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;

            // Auto-adjust row height to fit wrapped text
            dgvAuthors.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;

            // Set alternating row color for better visual tracking
            dgvAuthors.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(240, 240, 240); // Light Gray/Off-white

            // 4. Set column widths (Biography should take most of the space)
            if (dgvAuthors.Columns.Contains("biography"))
            {
                dgvAuthors.Columns["biography"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
            if (dgvAuthors.Columns.Contains("full_name"))
            {
                dgvAuthors.Columns["full_name"].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
            }

            // Set column header font to bold
            dgvAuthors.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font(
                dgvAuthors.Font.FontFamily,
                dgvAuthors.Font.Size,
                System.Drawing.FontStyle.Bold
            );
        }

        private void ApplyButtonStyles()
        {
            // Забезпечуємо відображення кольору
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnDelete.FlatStyle = FlatStyle.Flat;

            // Додати (Green)
            btnAdd.BackColor = System.Drawing.Color.Green;
            btnAdd.ForeColor = System.Drawing.Color.White;

            // Оновити (RoyalBlue)
            btnUpdate.BackColor = System.Drawing.Color.RoyalBlue;
            btnUpdate.ForeColor = System.Drawing.Color.White;

            // Видалити (Red)
            btnDelete.BackColor = System.Drawing.Color.Red;
            btnDelete.ForeColor = System.Drawing.Color.White;

            // Оновити список
            btnRefresh.UseVisualStyleBackColor = true;
        }
        private void dgvAuthors_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvAuthors.SelectedRows.Count > 0)
            {
                var row = dgvAuthors.SelectedRows[0];
                selectedAuthorId = Convert.ToInt32(row.Cells["author_id"].Value);
                txtFullName.Text = row.Cells["full_name"].Value.ToString();
                txtCountry.Text = row.Cells["country"].Value?.ToString();
                txtBiography.Text = row.Cells["biography"].Value?.ToString();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Full name is required", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = DatabaseManager.GetConnection())
                {
                    conn.Open();
                    string query = @"INSERT INTO Authors (full_name, country, biography) 
                                   VALUES (@name, @country, @bio)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@name", txtFullName.Text);
                    cmd.Parameters.AddWithValue("@country", string.IsNullOrWhiteSpace(txtCountry.Text) ? (object)DBNull.Value : txtCountry.Text);
                    cmd.Parameters.AddWithValue("@bio", string.IsNullOrWhiteSpace(txtBiography.Text) ? (object)DBNull.Value : txtBiography.Text);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Author added successfully", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadAuthors();
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding author: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedAuthorId == -1)
            {
                MessageBox.Show("Please select an author to update", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = DatabaseManager.GetConnection())
                {
                    conn.Open();
                    string query = @"UPDATE Authors 
                                   SET full_name = @name, country = @country, biography = @bio
                                   WHERE author_id = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", selectedAuthorId);
                    cmd.Parameters.AddWithValue("@name", txtFullName.Text);
                    cmd.Parameters.AddWithValue("@country", string.IsNullOrWhiteSpace(txtCountry.Text) ? (object)DBNull.Value : txtCountry.Text);
                    cmd.Parameters.AddWithValue("@bio", string.IsNullOrWhiteSpace(txtBiography.Text) ? (object)DBNull.Value : txtBiography.Text);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Author updated successfully", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadAuthors();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating author: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedAuthorId == -1)
            {
                MessageBox.Show("Please select an author to delete", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show("Are you sure you want to delete this author?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (var conn = DatabaseManager.GetConnection())
                    {
                        conn.Open();
                        string query = "DELETE FROM Authors WHERE author_id = @id";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@id", selectedAuthorId);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Author deleted successfully", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadAuthors();
                        ClearFields();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting author: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadAuthors();
            ClearFields();
        }

        private void ClearFields()
        {
            selectedAuthorId = -1;
            txtFullName.Clear();
            txtCountry.Clear();
            txtBiography.Clear();
        }

        private void dgvAuthors_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}