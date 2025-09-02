using inventroy_system.models;
using MySql.Data.MySqlClient;
using System.Data;

namespace inventroy_system.gui
{
    public partial class Suppliers : UserControl
    {
        private MySqlConnection conn;

        private Supplier supplier;

        private User user;

        private bool isAdmin;
        public Suppliers(bool isAdmin, MySqlConnection conn, User user)
        {
            InitializeComponent();
            this.conn = conn;
            this.user = user;
            this.isAdmin = isAdmin;
            LoadDataToTable();
            suppliersDt.ReadOnly = true;
        }

        public void LoadDataToTable()
        {

            ClearFields();
            // get suppliers and populate table
            string sql = "SELECT * FROM supplier";
            MySqlDataAdapter sqlDataAdapter = new MySqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            sqlDataAdapter.Fill(dt);

            suppliersDt.DataSource = dt;
            sqlDataAdapter.Dispose();
            // hide supplier_id 
            suppliersDt.Columns["supplier_id"].Visible = false;

        }
        private void ClearFields()
        {
            nameField.ClearField();
            phoneField.ClearField();
            addressField.ClearField();
        }

        private void suppliersDt_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // get selected row index
            int selectedRow = e.RowIndex;
            if (selectedRow < 0) return;  // Guard against header clicks

            DataGridViewRow row = suppliersDt.Rows[selectedRow];
            if (row != null)
            {
                // get supplier details and populate fields
                this.supplier = new Supplier(
                    (int)row.Cells["supplier_id"].Value,
                    row.Cells["name"].Value.ToString(),
                    (int)row.Cells["phone_no"].Value,
                    row.Cells["address"].Value.ToString()
                );

                // Update UI fields
                nameField.Texts = this.supplier.Name;
                phoneField.Texts = this.supplier.Phone.ToString();
                addressField.Texts = this.supplier.Address;
            }
        }

        private void updateBtn_Click(object sender, EventArgs e)
        {
            if (this.supplier == null)
            {
                MessageBox.Show("Please select a supplier to update!");
                return;
            }

            // Validate inputs
            if (string.IsNullOrEmpty(nameField.Texts) ||
                string.IsNullOrEmpty(phoneField.Texts) ||
                string.IsNullOrEmpty(addressField.Texts))
            {
                MessageBox.Show("All fields are required!");
                return;
            }

            int phone;
            if (!int.TryParse(phoneField.Texts, out phone))
            {
                MessageBox.Show("Please enter a valid phone number!");
                return;
            }

            try
            {
                string sql = "UPDATE supplier SET name = @name, phone_no = @phone, address = @address WHERE supplier_id = @supplier_id";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@name", nameField.Texts);
                cmd.Parameters.AddWithValue("@phone", phone);
                cmd.Parameters.AddWithValue("@address", addressField.Texts);
                cmd.Parameters.AddWithValue("@supplier_id", this.supplier.SupplierId);

                int result = cmd.ExecuteNonQuery();
                if (result > 0)
                {
                    MessageBox.Show("Supplier Updated Successfully!");
                    LoadDataToTable();
                }
                else
                {
                    MessageBox.Show("Error updating supplier!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void deleteBtn_Click(object sender, EventArgs e)
        {
            if (this.supplier == null)
            {
                MessageBox.Show("Please select a supplier to delete!");
                return;
            }

            // Confirm deletion
            DialogResult dialogResult = MessageBox.Show(
                "Are you sure you want to delete this supplier?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (dialogResult == DialogResult.Yes)
            {
                try
                {
                    string sql = "DELETE FROM supplier WHERE supplier_id = @supplier_id";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@supplier_id", this.supplier.SupplierId);

                    int result = cmd.ExecuteNonQuery();
                    if (result > 0)
                    {
                        MessageBox.Show("Supplier Deleted Successfully!");
                        ClearFields();
                        LoadDataToTable();
                    }
                    else
                    {
                        MessageBox.Show("Error deleting supplier!");
                    }
                }
                catch (MySqlException ex)
                {
                    if (ex.Number == 1451) // Foreign key constraint violation
                    {
                        MessageBox.Show("This supplier cannot be deleted because they have associated orders.");
                    }
                    else
                    {
                        MessageBox.Show("Database Error: " + ex.Message);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void addressField_Load(object sender, EventArgs e)
        {

        }
    }
}
