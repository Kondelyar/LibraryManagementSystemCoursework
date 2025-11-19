using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using LibraryManagementSystem.Database;

namespace LibraryManagementSystem.Forms
{
    public partial class ReadersForm : Form
    {
        private int selectedReaderId = -1;

        public ReadersForm()
        {
            InitializeComponent();
        }

        private void ReadersForm_Load(object sender, EventArgs e)
        {
            dtpRegistrationDate.Value = DateTime.Now;
            if (cmbReaderType.Items.Count > 0)
                cmbReaderType.SelectedIndex = 0;
            LoadReaders();
        }

        private void LoadReaders()
        {
            try
            {
                using (var conn = DatabaseManager.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT * FROM Readers ORDER BY full_name";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvReaders.DataSource = dt;

                    ApplyDgvStyles();
                    ApplyButtonStyles();    
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading readers: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ApplyDgvStyles()
        {
            // Ensure columns exist before styling
            if (dgvReaders.Columns.Count == 0) return;

            // 1. Hide the technical ID column
            if (dgvReaders.Columns.Contains("reader_id"))
            {
                dgvReaders.Columns["reader_id"].Visible = false;
            }

            // 2. Rename headers to be user-friendly
            if (dgvReaders.Columns.Contains("full_name"))
                dgvReaders.Columns["full_name"].HeaderText = "Full Name";

            if (dgvReaders.Columns.Contains("reader_type"))
                dgvReaders.Columns["reader_type"].HeaderText = "Type";

            if (dgvReaders.Columns.Contains("phone"))
                dgvReaders.Columns["phone"].HeaderText = "Phone";

            if (dgvReaders.Columns.Contains("email"))
                dgvReaders.Columns["email"].HeaderText = "Email";

            if (dgvReaders.Columns.Contains("registration_date"))
                dgvReaders.Columns["registration_date"].HeaderText = "Registration Date";

            // 3. Improve readability (alternating rows)
            dgvReaders.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);

            // 4. Set column widths (Full Name and Email should take available space)

            // Set Full Name to fill available space first
            if (dgvReaders.Columns.Contains("full_name"))
            {
                dgvReaders.Columns["full_name"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }

            // Set other columns to fit their content
            if (dgvReaders.Columns.Contains("reader_type"))
            {
                dgvReaders.Columns["reader_type"].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
            }
            if (dgvReaders.Columns.Contains("registration_date"))
            {
                dgvReaders.Columns["registration_date"].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
            }

            // Set column header font to bold
            dgvReaders.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font(
                dgvReaders.Font.FontFamily,
                dgvReaders.Font.Size,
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
        private void dgvReaders_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvReaders.SelectedRows.Count > 0)
            {
                var row = dgvReaders.SelectedRows[0];
                selectedReaderId = Convert.ToInt32(row.Cells["reader_id"].Value);
                txtFullName.Text = row.Cells["full_name"].Value.ToString();
                cmbReaderType.Text = row.Cells["reader_type"].Value.ToString();
                txtPhone.Text = row.Cells["phone"].Value?.ToString();
                txtEmail.Text = row.Cells["email"].Value?.ToString();
                dtpRegistrationDate.Value = Convert.ToDateTime(row.Cells["registration_date"].Value);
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

            if (cmbReaderType.SelectedIndex == -1)
            {
                MessageBox.Show("Please select reader type", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Email validation
            if (!string.IsNullOrWhiteSpace(txtEmail.Text) && !txtEmail.Text.Contains("@"))
            {
                MessageBox.Show("Please enter a valid email address", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = DatabaseManager.GetConnection())
                {
                    conn.Open();
                    string query = @"INSERT INTO Readers (full_name, reader_type, phone, email, registration_date) 
                                   VALUES (@name, @type, @phone, @email, @date)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@name", txtFullName.Text);
                    cmd.Parameters.AddWithValue("@type", cmbReaderType.Text);
                    cmd.Parameters.AddWithValue("@phone", string.IsNullOrWhiteSpace(txtPhone.Text) ?
                        (object)DBNull.Value : txtPhone.Text);
                    cmd.Parameters.AddWithValue("@email", string.IsNullOrWhiteSpace(txtEmail.Text) ?
                        (object)DBNull.Value : txtEmail.Text);
                    cmd.Parameters.AddWithValue("@date", dtpRegistrationDate.Value.Date);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Reader added successfully", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadReaders();
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding reader: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedReaderId == -1)
            {
                MessageBox.Show("Please select a reader to update", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Full name is required", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Email validation
            if (!string.IsNullOrWhiteSpace(txtEmail.Text) && !txtEmail.Text.Contains("@"))
            {
                MessageBox.Show("Please enter a valid email address", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = DatabaseManager.GetConnection())
                {
                    conn.Open();
                    string query = @"UPDATE Readers 
                                   SET full_name = @name, reader_type = @type, 
                                       phone = @phone, email = @email, 
                                       registration_date = @date
                                   WHERE reader_id = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", selectedReaderId);
                    cmd.Parameters.AddWithValue("@name", txtFullName.Text);
                    cmd.Parameters.AddWithValue("@type", cmbReaderType.Text);
                    cmd.Parameters.AddWithValue("@phone", string.IsNullOrWhiteSpace(txtPhone.Text) ?
                        (object)DBNull.Value : txtPhone.Text);
                    cmd.Parameters.AddWithValue("@email", string.IsNullOrWhiteSpace(txtEmail.Text) ?
                        (object)DBNull.Value : txtEmail.Text);
                    cmd.Parameters.AddWithValue("@date", dtpRegistrationDate.Value.Date);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Reader updated successfully", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadReaders();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating reader: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedReaderId == -1)
            {
                MessageBox.Show("Please select a reader to delete", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show("Are you sure you want to delete this reader? All loan records for this reader will also be deleted!",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (var conn = DatabaseManager.GetConnection())
                    {
                        conn.Open();
                        string query = "DELETE FROM Readers WHERE reader_id = @id";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@id", selectedReaderId);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Reader deleted successfully", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadReaders();
                        ClearFields();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting reader: {ex.Message}", "Error",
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
                    string query = @"SELECT * FROM Readers 
                                   WHERE full_name LIKE @search OR 
                                         phone LIKE @search OR 
                                         email LIKE @search
                                   ORDER BY full_name";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    adapter.SelectCommand.Parameters.AddWithValue("@search", "%" + txtSearch.Text + "%");
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvReaders.DataSource = dt;

                    ApplyDgvStyles();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error searching readers: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadReaders();
            ClearFields();
        }

        private void ClearFields()
        {
            selectedReaderId = -1;
            txtFullName.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtSearch.Clear();
            dtpRegistrationDate.Value = DateTime.Now;
            if (cmbReaderType.Items.Count > 0)
                cmbReaderType.SelectedIndex = 0;
        }

        private void dgvReaders_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}