using inventroy_system.models;
using MySql.Data.MySqlClient;

namespace inventroy_system.gui.admin
{
    public partial class AddSupplier : UserControl
    {
        private MySqlConnection conn;
        private Supplier supplier;
        public AddSupplier(MySqlConnection conn)
        {
            InitializeComponent();
            this.conn = conn;
        }

        private void addBtn_Click(object sender, EventArgs e)
        {
            //if all felds are valid add new driver
            if (FieldsValid())
            {

                string sql = "INSERT INTO supplier (name, phone_no, address) VALUES (@name, @phone_no, @address)";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@name", this.supplier.Name);
                cmd.Parameters.AddWithValue("@phone_no", this.supplier.Phone);
                cmd.Parameters.AddWithValue("@address", this.supplier.Address);
                int result = cmd.ExecuteNonQuery();
                if (result > 0)
                {
                    // prompt success msg and clear form
                    MessageBox.Show("Supplier Added Successfully!");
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
            int phone = 0;
            if (nameField.Texts == null || nameField.Texts == "") isValid = false;
            if (phoneField.Texts == null || phoneField.Texts == "" || !Utils.TryConvertToInt(phoneField.Texts, out phone)) isValid = false;
            if (addressField.Texts == null || addressField.Texts == "") isValid = false;


            if (!isValid)
            {
                MessageBox.Show("Please Check the Fields again!");
                return isValid;
            }
            this.supplier = new Supplier(nameField.Texts, phone, addressField.Texts);
            return isValid;

        }

        private void ClearForm()
        {
            this.supplier = null;
            nameField.ClearField();
            phoneField.ClearField();
            addressField.ClearField();
        }

        private void phoneField_Load(object sender, EventArgs e)
        {

        }
    }
}
