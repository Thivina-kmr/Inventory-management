using MySql.Data.MySqlClient;

namespace inventroy_system.models
{
    public class Supplier
    {
        public Supplier()
        {
        }

        public int SupplierId { get; set; }

        public string Name { get; set; }

        public int Phone { get; set; }

        public string Address { get; set; }

        public Supplier(string name, int phone, string address)
        {
            Name = name;
            Phone = phone;
            Address = address;
        }

        public Supplier(int supplierId, string name, int phone, string address)
        {
            SupplierId = supplierId;
            Name = name;
            Phone = phone;
            Address = address;
        }

        public static Supplier getSupplierByName(string supplierName, MySqlConnection conn)
        {
            string sql = "SELECT * FROM supplier WHERE name = @supplier_name";
            MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@supplier_name", supplierName);

            using (MySqlDataReader reader = cmd.ExecuteReader())
            {
                if (reader.Read())
                {
                    Supplier supplier= new Supplier
                    {
                        SupplierId = reader.GetInt32("supplier_id"),
                        Name = reader.GetString("name"),
                        Phone = reader.GetInt32("phone_no"),
                        Address = reader.GetString("address"),
                    };
                    return supplier;
                }
            }

            // Return null if not found
            return null;
        }

    }


}
