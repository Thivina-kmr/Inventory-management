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
    public partial class StkMov : UserControl
    {
        private MySqlConnection conn;

        private User user;

        private bool isAdmin;
        public StkMov(bool isAdmin, MySqlConnection conn, User user)
        {
            InitializeComponent();
            this.isAdmin = isAdmin;
            this.conn = conn;
            this.user = user;
            LoadDataToTable();
            stkMoveDt.ReadOnly = true;
        }

        public void LoadDataToTable()
        {

            // get suppliers and populate table
            string sql = "SELECT " +
                "sm.stock_movement_id," + //0
                "i.item_id," +  //1
                "i.name As Item," +  // 2
                "u.user_id," +  //3
                "u.name AS User," +  //4
                "sm.movement_type AS 'Movement Type'," + //5
                "sm.qty AS Quantity," + // 6
                "sm.reason As Reason " + // 7
                "FROM stock_movement sm " +
                "INNER JOIN item i ON i.item_id = sm.item_id " +
                "INNER JOIN USER u ON u.user_id = sm.user_id ";
            MySqlDataAdapter sqlDataAdapter = new MySqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            sqlDataAdapter.Fill(dt);

            stkMoveDt.DataSource = dt;
            sqlDataAdapter.Dispose();
            // hide stock_movement_id 
            stkMoveDt.Columns["stock_movement_id"].Visible = false;
            stkMoveDt.Columns["item_id"].Visible = false;
            stkMoveDt.Columns["user_id"].Visible = false;

        }

        private void stkMoveDt_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
