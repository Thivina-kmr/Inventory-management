using inventroy_system.models;
using MySql.Data.MySqlClient;

namespace inventroy_system.gui
{

    public partial class AddOrder : UserControl
    {
        private MySqlConnection conn;
        private Order order;
        private SystemUser user;
        public AddOrder(MySqlConnection conn, SystemUser user)
        {
            InitializeComponent();
            this.conn = conn;
            this.user = user;
        }

        private void addBtn_Click(object sender, EventArgs e)
        {
            //if all felds are valid add new driver
            if (FieldsValid())
            {
                string sql = "INSERT INTO t_order (item_id, supplier_id, qty, user_id, order_date, status) VALUES (@item_id, @supplier_id, @qty, @user_id, @order_date,@status)";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@item_id", order.ItemId);
                cmd.Parameters.AddWithValue("@supplier_id", order.SupplierId);
                cmd.Parameters.AddWithValue("@qty", order.Qty);
                cmd.Parameters.AddWithValue("@user_id", order.UserId);
                cmd.Parameters.AddWithValue("@order_date", order.OrderDate);
                cmd.Parameters.AddWithValue("@status", order.Status.ToString());
                int result = cmd.ExecuteNonQuery();
                if (result > 0)
                {
                    // prompt success msg and clear form
                    MessageBox.Show("Order Placed Successfully!");
                    ClearForm();
                }
                else
                {
                    MessageBox.Show("Error Try again!");
                }
            }
        }

        private void resetBtn_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private bool FieldsValid()
        {
            bool isValid = true;
            int qty = 0;
            if (itemField.Texts == null || itemField.Texts == "") isValid = false;
            if (supplierField.Texts == null || supplierField.Texts == "") isValid = false;
            if (qtyField.Texts == null || qtyField.Texts == "" || !Utils.TryConvertToInt(qtyField.Texts, out qty)) isValid = false;

            if (!isValid)
            {
                MessageBox.Show("Please Check the Fields again!");
                return isValid;
            }

            Item item = Item.getItemBySKU(itemField.Texts, this.conn);
            if (item == null)
            {
                MessageBox.Show("Item with SKU not found!");
                isValid = false;
                return isValid;
            }

            Supplier supplier = Supplier.getSupplierByName(supplierField.Texts, this.conn);
            if (supplier == null)
            {
                MessageBox.Show("Supplier not found!");
                isValid = false;
                return isValid;
            }
            this.order = new Order(item.ItemId, supplier.SupplierId, qty, user.UserId);
            return isValid;

        }

        private void ClearForm()
        {
            this.order = null;
            itemField.ClearField();
            supplierField.ClearField();
            qtyField.ClearField();
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void itemField_Load(object sender, EventArgs e)
        {

        }
    }
}
