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

namespace inventroy_system.gui.admin
{
    public partial class AddSystemUser : UserControl
    {
        private MySqlConnection conn;
        private SystemUser systemUser;
        public AddSystemUser(MySqlConnection conn)
        {
            InitializeComponent();
            this.conn = conn;
        }

        private void addBtn_Click(object sender, EventArgs e)
        {

        }

        private void resetBtn_Click(object sender, EventArgs e)
        {
            ClearForm();
        }


        private bool FieldsValid()
        {
            return false;

        }

        private void ClearForm()
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
