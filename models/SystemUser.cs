using MySql.Data.MySqlClient;
using Org.BouncyCastle.Asn1.Crmf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace inventroy_system.models
{
    public class SystemUser : User
    {

        public SystemUser() { }

        public void addItem()
        {

        }

        public void updateItem()
        {

        }

        public bool RemoveItem(int itemID, MySqlConnection conn)
        {
            // delete book by ID
            string sql = "DELETE FROM item WHERE item_id = @id";
            MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", itemID);
            int result = cmd.ExecuteNonQuery();
            if (result > 0)
            {
                //show success msg
                Console.WriteLine("Record deleted successfully.");
                return true;
            }
            else
            {
                Console.WriteLine("Error !");
                return false;
            }
        }
    }
}
