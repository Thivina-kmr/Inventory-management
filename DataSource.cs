using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;


namespace inventroy_system
{
    internal class DataSource
    {
        private MySqlConnection conn;
        public DataSource()
        {
            // connect to db and open connection
            string connString = "server=localhost;uid=root;pwd='';database=inventory_system";
            conn = new MySqlConnection();
            conn.ConnectionString = connString;
            conn.Open();
        }

        public MySqlConnection Conn { get => conn; }
    }
}
