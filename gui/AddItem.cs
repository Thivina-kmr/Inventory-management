using inventroy_system.models;
using MySql.Data.MySqlClient;

namespace inventroy_system.gui.admin
{
    public partial class AddItem : UserControl
    {
        private MySqlConnection conn;
        private Item item;
        public AddItem(MySqlConnection conn)
        {
            InitializeComponent();
            this.conn = conn;
        }

        private void AddBook_Load(object sender, EventArgs e)
        {

        }

        private void addBtn_Click(object sender, EventArgs e)
        {
            //if all felds are valid add new driver
            if (FieldsValid())
            {

                string sql = "INSERT INTO item (name, SKU, qty, price) VALUES (@name, @sku, @qty, @price)";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@name", item.Name);
                cmd.Parameters.AddWithValue("@sku", item.SKU);
                cmd.Parameters.AddWithValue("@qty", item.Qty);
                cmd.Parameters.AddWithValue("@price", item.Price);
                int result = cmd.ExecuteNonQuery();
                if (result > 0)
                {
                    // prompt success msg and clear form
                    MessageBox.Show("Item Added Successfully!");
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
            float price = 0;
            if (nameField.Texts == null || nameField.Texts == "") isValid = false;
            if (skuField.Texts == null || skuField.Texts == "") isValid = false;
            if (qtyField.Texts == null || qtyField.Texts == "" || !Utils.TryConvertToInt(qtyField.Texts, out qty)) isValid = false;
            if (priceField.Texts == null || priceField.Texts == "" || !Utils.TryConvertToFloat(priceField.Texts, out price)) isValid = false;

            if (!isValid)
            {
                MessageBox.Show("Please Check the Fields again!");
                return isValid;
            }

            Item item = Item.getItemBySKU(skuField.Texts, this.conn);
            if (item != null)
            {
                MessageBox.Show("Item with SKU already present in the system!");
                isValid = false;
                return isValid;
            }
            this.item = new Item(nameField.Texts, skuField.Texts, qty, price);
            return isValid;

        }

        private void ClearForm()
        {
            this.item = null;
            nameField.ClearField();
            skuField.ClearField();
            qtyField.ClearField();
            priceField.ClearField();
        }

        private void customTextBox1_Load(object sender, EventArgs e)
        {

        }

        private void nameField_Load(object sender, EventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
