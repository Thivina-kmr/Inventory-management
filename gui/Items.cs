using inventroy_system.models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace inventroy_system.gui
{
    public partial class Items : UserControl
    {
        private MySqlConnection conn;

        private Item item;

        private User user;

        private bool isAdmin;

        public Items(bool isAdmin, MySqlConnection conn, User user)
        {
            InitializeComponent();
            this.conn = conn;
            this.user = user;
            this.isAdmin = isAdmin;
            LoadDataToTable();
            itemsDt.ReadOnly = true;
        }

        public void LoadDataToTable()
        {
            ClearFields();

            // get items and populate table
            string sql = "SELECT * FROM item";
            MySqlDataAdapter sqlDataAdapter = new MySqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            sqlDataAdapter.Fill(dt);

            itemsDt.DataSource = dt;
            sqlDataAdapter.Dispose();
            // hide item_id 
            itemsDt.Columns["item_id"].Visible = false;

        }
        private void ClearFields()
        {
            nameField.ClearField();
            skuLabel.Text = "SKU : ";
            qtyLabel.Text = "Qty : ";
            priceField.ClearField();
        }

        private void itemsDt_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // get selected row index
            int selectedRow = e.RowIndex;
            if (selectedRow < 0) return;  // Guard against header clicks

            DataGridViewRow row = itemsDt.Rows[selectedRow];
            if (row != null)
            {
                // get item details and populate fields
                this.item = new Item();
                this.item.ItemId = (int)row.Cells["item_id"].Value;
                this.item.Name = row.Cells["name"].Value.ToString();
                this.item.SKU = row.Cells["SKU"].Value.ToString();
                this.item.Qty = (int)row.Cells["qty"].Value;
                this.item.Price = float.Parse(row.Cells["price"].Value.ToString());

                // Update UI fields
                nameField.Texts = this.item.Name;
                skuLabel.Text = "SKU: " + this.item.SKU;
                qtyLabel.Text = "Qty: " + this.item.Qty.ToString();
                priceField.Texts = this.item.Price.ToString();
            }
        }

        private void updateBtn_Click(object sender, EventArgs e)
        {
            if (this.item == null)
            {
                MessageBox.Show("Please select an item to update!");
                return;
            }

            // Validate inputs
            if (string.IsNullOrEmpty(nameField.Texts) || string.IsNullOrEmpty(priceField.Texts))
            {
                MessageBox.Show("Name and Price fields cannot be empty!");
                return;
            }

            float price;
            if (!float.TryParse(priceField.Texts, out price) || price <= 0)
            {
                MessageBox.Show("Please enter a valid price!");
                return;
            }

            try
            {
                string sql = "UPDATE item SET name = @name, price = @price WHERE item_id = @item_id";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@name", nameField.Texts);
                cmd.Parameters.AddWithValue("@price", price);
                cmd.Parameters.AddWithValue("@item_id", this.item.ItemId);

                int result = cmd.ExecuteNonQuery();
                if (result > 0)
                {
                    MessageBox.Show("Item Updated Successfully!");
                    LoadDataToTable();
                }
                else
                {
                    MessageBox.Show("Error updating item!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void deleteBtn_Click(object sender, EventArgs e)
        {
            if (this.item == null)
            {
                MessageBox.Show("Please select an item to delete!");
                return;
            }

            // Confirm deletion
            DialogResult dialogResult = MessageBox.Show(
                "Are you sure you want to delete this item?", 
                "Confirm Delete", 
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (dialogResult == DialogResult.Yes)
            {
                try
                {
                    string sql = "DELETE FROM item WHERE item_id = @item_id";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@item_id", this.item.ItemId);

                    int result = cmd.ExecuteNonQuery();
                    if (result > 0)
                    {
                        MessageBox.Show("Item Deleted Successfully!");
                        ClearFields();
                        LoadDataToTable();
                    }
                    else
                    {
                        MessageBox.Show("Error deleting item!");
                    }
                }
                catch (MySqlException ex)
                {
                    if (ex.Number == 1451) // Foreign key constraint violation
                    {
                        MessageBox.Show("This item cannot be deleted because it is referenced by orders or stock movements.");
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
    }
}
