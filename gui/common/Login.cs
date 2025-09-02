using inventroy_system.gui.admin;
using inventroy_system.models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace inventroy_system.gui.common
{
    public partial class Login : Form
    {
        private User user;

        private MySqlConnection conn;

        private Point mouseLoc;
        public Login(MySqlConnection conn)
        {
            InitializeComponent();
            this.conn = conn;
        }

        private void loginBtn_Click(object sender, EventArgs e)
        {
            string username = usernameField.Texts;
            string password = passField.Texts;

            //// create hash of user typed pass to compare with database stored pass
            SHA256 sha256 = SHA256.Create();
            byte[] hashbytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            string hashedPassword = Convert.ToBase64String(hashbytes);

            string sql = "SELECT * FROM user WHERE username = @username AND password = @password";
            MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@username", username);
            cmd.Parameters.AddWithValue("@password", hashedPassword);

            MySqlDataReader reader = cmd.ExecuteReader();
            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    user = (reader["user_type"].ToString() == "ADMIN") ? new SystemUser() : new SystemUser();
                    user.UserId = (int)reader[0];
                    user.UserName = username;
                    user.Name = reader["name"].ToString();
                    user.Email = reader["email"].ToString();
                    user.PhoneNo = Int32.Parse(reader["phone_no"].ToString());
                    user.UserType = (reader["user_type"].ToString() == "ADMIN") ? UserType.ADMIN : UserType.SYSTEM_USER;
                }


                MessageBox.Show("Login Successful!");
                this.Hide();
                //this.Close();
            }
            else
            {
                MessageBox.Show("Login Error!");
            }
            reader.Close();

            if (user != null && user.UserType == UserType.ADMIN)
            {
                MainLayout adminMain = new(this, conn, (SystemUser)user);
                adminMain.Show();
            }
        }

        public void Reset()
        {
            this.user = null;
            usernameField.ClearField();
            passField.ClearField();
        }

        private void panel1_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Point mousePose = Control.MousePosition;
                mousePose.Offset(mouseLoc.X, mouseLoc.Y);
                Location = mousePose;
            }
        }

        private void panel1_MouseDown(object sender, MouseEventArgs e)
        {

        }

        private void flowLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void flowLayoutPanel3_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
