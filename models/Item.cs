using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace inventroy_system.models
{
    public class Item
    {
        public int ItemId { get; set; }

        public string Name { get; set; }

        public string SKU { get; set; }

        public int Qty { get; set; }

        public float Price { get; set; }



        public Item(string name, string sKU, int qty, float price)
        {
            Name = name;
            SKU = sKU;
            Qty = qty;
            Price = price;
        }

        public Item()
        {
        }

        public static Item getItemBySKU(string sku, MySqlConnection conn)
        {
            string sql = "SELECT * FROM item WHERE SKU = @sku";
            MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@sku", sku);

            using (MySqlDataReader reader = cmd.ExecuteReader())
            {
                if (reader.Read())
                {
                    Item item = new Item
                    {
                        ItemId = reader.GetInt32("item_id"),
                        Name = reader.GetString("name"),
                        SKU = reader.GetString("SKU"),
                        Qty = reader.GetInt32("qty"),
                        Price = reader.GetFloat("price")
                    };
                    return item;
                }
            }

            // Return null if not found
            return null;
        }



    }
}
