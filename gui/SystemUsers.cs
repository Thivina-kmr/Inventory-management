using inventroy_system.models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace inventroy_system.gui.admin
{
    public partial class SystemUsers : UserControl
    {
        private MySqlConnection conn;

        private SystemUser systemUser;
        public SystemUsers(MySqlConnection conn)
        {
            InitializeComponent();
            this.conn = conn;
            LoadMembersToTable();
        }

        private void removeBtn_Click(object sender, EventArgs e)
        {
            
        }

        public void LoadMembersToTable()
        {

            
        }

        private void membersDt_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void ClearFields()
        {
        }
    }
}
