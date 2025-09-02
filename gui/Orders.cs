using inventroy_system.models;
using MySql.Data.MySqlClient;
using System.Data;

namespace inventroy_system.gui
{

    public partial class Orders : UserControl
    {
        private MySqlConnection conn;

        private Order order;

        private User user;

        private bool isAdmin;
        public Orders(bool isAdmin, MySqlConnection conn, User user)
        {
            InitializeComponent();
            this.conn = conn;
            this.user = user;
            this.isAdmin = isAdmin;

            // Populate status select with enum values
            statusSelect.DataSource = Enum.GetValues(typeof(OrderStatus));

            LoadDataToTable();

            ordersDt.ReadOnly = true;
        }

        public void LoadDataToTable()
        {
            // get orders and populate table
            string sql = "SELECT " +
                "tor.order_id," + //0
                "i.item_id," +  //1
                "i.name As Item," +  // 2
                "s.supplier_id," +  // 3
                "s.name AS Supplier," +  // 4
                "u.user_id," +  //5
                "u.name AS User," +  //6
                "tor.order_date AS 'Order Date'," + //7
                "tor.qty AS Quantity," + // 8
                "tor.status As Status " + // 9
                "FROM t_order tor " +
                "INNER JOIN item i ON i.item_id = tor.item_id " +
                "INNER JOIN supplier s ON s.supplier_id = tor.supplier_id " +
                "INNER JOIN USER u ON u.user_id = tor.user_id ";

            MySqlDataAdapter sqlDataAdapter = new MySqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            sqlDataAdapter.Fill(dt);

            ordersDt.DataSource = dt;
            sqlDataAdapter.Dispose();
            // hide id cols 
            ordersDt.Columns["order_id"].Visible = false;
            ordersDt.Columns["item_id"].Visible = false;
            ordersDt.Columns["supplier_id"].Visible = false;
            ordersDt.Columns["user_id"].Visible = false;

            ClearFields();
        }
        private void ClearFields()
        {
            itemLabel.Text = "Item(SKU) : ";
            supplierLabel.Text = "Supplier : ";
            orderDateLabel.Text = "Order Date : ";
            qtyField.ClearField();
            statusSelect.SelectedIndex = -1;

        }

        private void ordersDt_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // get selected row index
            int selectedRow = e.RowIndex;
            DataGridViewRow row = ordersDt.Rows[selectedRow];
            if (row != null)
            {
                // get order details and populate fields
                this.order = new Order();
                this.order.OrderId = (int)row.Cells[0].Value;
                this.order.ItemId = (int)row.Cells[1].Value;
                this.order.SupplierId = (int)row.Cells[3].Value;
                this.order.Qty = (int)row.Cells[8].Value;
                this.order.UserId = (int)row.Cells[5].Value;
                if (row.Cells[7] != null && row.Cells[7].Value != DBNull.Value)
                {
                    this.order.OrderDate = (DateTime)row.Cells[7].Value;
                    orderDateLabel.Text = "Order Date : " + this.order.OrderDate.ToString();
                }

                OrderStatus status;
                OrderStatusResolver.TryResolve(row.Cells[9].Value.ToString(), out status);
                this.order.Status = status;
                statusSelect.SelectedItem = status; // Set the combo box selection

                if (status.Equals(OrderStatus.DONE))
                {
                    statusSelect.Enabled = false;
                    qtyField.Enabled = false;
                    updateBtn.Visible = false;
                }
                else
                {
                    statusSelect.Enabled = true;
                    qtyField.Enabled = true;
                    updateBtn.Visible = true;
                }

                itemLabel.Text = "Item(SKU) : " + row.Cells[2].Value.ToString();
                supplierLabel.Text = "Supplier : " + row.Cells[4].Value.ToString();
                qtyField.Texts = this.order.Qty.ToString();
            }
        }

        private void updateBtn_Click(object sender, EventArgs e)
        {
            if (this.order == null)
            {
                MessageBox.Show("Please select an order to update!");
                return;
            }

            // Validate quantity
            int qty;
            if (!int.TryParse(qtyField.Texts, out qty) || qty <= 0)
            {
                MessageBox.Show("Please enter a valid quantity!");
                return;
            }

            // Get selected status
            OrderStatus selectedStatus = (OrderStatus)statusSelect.SelectedItem;

            try
            {
                // Update order
                string sql = "UPDATE t_order SET qty = @qty, status = @status WHERE order_id = @order_id";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@qty", qty);
                cmd.Parameters.AddWithValue("@status", selectedStatus.ToString());
                cmd.Parameters.AddWithValue("@order_id", this.order.OrderId);

                int result = cmd.ExecuteNonQuery();

                // If status is changed to DONE, update item quantity
                if (result > 0 && selectedStatus == OrderStatus.DONE)
                {
                    string updateItemSql = "UPDATE item SET qty = qty + @qty WHERE item_id = @item_id";
                    cmd = new MySqlCommand(updateItemSql, conn);
                    cmd.Parameters.AddWithValue("@qty", qty);
                    cmd.Parameters.AddWithValue("@item_id", this.order.ItemId);

                    int itemUpdateResult = cmd.ExecuteNonQuery();
                    if (itemUpdateResult <= 0)
                    {
                        MessageBox.Show("Error updating item quantity!");
                        return;
                    }
                }

                // If we got here, everything succeeded
                MessageBox.Show("Order Updated Successfully!");
                LoadDataToTable();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void statusSelect_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
