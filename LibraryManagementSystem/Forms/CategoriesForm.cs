using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using LibraryManagementSystem.Database;

namespace LibraryManagementSystem.Forms
{
    public partial class CategoriesForm : Form
    {
        private int selectedCategoryId = -1;

        public CategoriesForm()
        {
            InitializeComponent();
        }

        private void CategoriesForm_Load(object sender, EventArgs e)
        {
            LoadCategories();
        }

        private void LoadCategories()
        {
            try
            {
                using (var conn = DatabaseManager.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT * FROM Categories ORDER BY category_name";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvCategories.DataSource = dt;

                    ApplyDgvStyles();
                    ApplyButtonStyles();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading categories: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ApplyDgvStyles()
        {
            // Ensure columns exist before styling
            if (dgvCategories.Columns.Count == 0) return;

            // 1. Hide the technical ID column
            if (dgvCategories.Columns.Contains("category_id"))
            {
                dgvCategories.Columns["category_id"].Visible = false;
            }

            // 2. Rename headers to be user-friendly
            if (dgvCategories.Columns.Contains("category_name"))
                dgvCategories.Columns["category_name"].HeaderText = "Category Name";

            if (dgvCategories.Columns.Contains("description"))
                dgvCategories.Columns["description"].HeaderText = "Description";

            // 3. Improve readability (wrap text and alternating rows)

            // Allow text to wrap to show full description
            dgvCategories.DefaultCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;

            // Auto-adjust row height to fit wrapped text
            dgvCategories.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;

            // Set alternating row color (optional, but good practice)
            dgvCategories.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);

            // 4. Set column widths (Description should take most of the space)
            if (dgvCategories.Columns.Contains("description"))
            {
                dgvCategories.Columns["description"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
            if (dgvCategories.Columns.Contains("category_name"))
            {
                dgvCategories.Columns["category_name"].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
            }

            // Set column header font to bold
            dgvCategories.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font(
                dgvCategories.Font.FontFamily,
                dgvCategories.Font.Size,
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
        private void dgvCategories_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvCategories.SelectedRows.Count > 0)
            {
                var row = dgvCategories.SelectedRows[0];
                selectedCategoryId = Convert.ToInt32(row.Cells["category_id"].Value);
                txtCategoryName.Text = row.Cells["category_name"].Value.ToString();
                txtDescription.Text = row.Cells["description"].Value?.ToString();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
            {
                MessageBox.Show("Category name is required", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = DatabaseManager.GetConnection())
                {
                    conn.Open();
                    string query = @"INSERT INTO Categories (category_name, description) 
                                   VALUES (@name, @desc)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@name", txtCategoryName.Text);
                    cmd.Parameters.AddWithValue("@desc", string.IsNullOrWhiteSpace(txtDescription.Text) ?
                        (object)DBNull.Value : txtDescription.Text);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Category added successfully", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadCategories();
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding category: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedCategoryId == -1)
            {
                MessageBox.Show("Please select a category to update", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
            {
                MessageBox.Show("Category name is required", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = DatabaseManager.GetConnection())
                {
                    conn.Open();
                    string query = @"UPDATE Categories 
                                   SET category_name = @name, description = @desc
                                   WHERE category_id = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", selectedCategoryId);
                    cmd.Parameters.AddWithValue("@name", txtCategoryName.Text);
                    cmd.Parameters.AddWithValue("@desc", string.IsNullOrWhiteSpace(txtDescription.Text) ?
                        (object)DBNull.Value : txtDescription.Text);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Category updated successfully", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadCategories();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating category: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedCategoryId == -1)
            {
                MessageBox.Show("Please select a category to delete", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show("Are you sure you want to delete this category? All books in this category will also be deleted!",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (var conn = DatabaseManager.GetConnection())
                    {
                        conn.Open();
                        string query = "DELETE FROM Categories WHERE category_id = @id";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@id", selectedCategoryId);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Category deleted successfully", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadCategories();
                        ClearFields();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting category: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadCategories();
            ClearFields();
        }

        private void ClearFields()
        {
            selectedCategoryId = -1;
            txtCategoryName.Clear();
            txtDescription.Clear();
        }

        private void dgvCategories_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}