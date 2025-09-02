using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace inventroy_system.models
{
    public class User
    {
        public int UserId { get; set; }

        public string UserName { get; set; }

        public string Password { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public int PhoneNo { get; set; }

        public UserType UserType { get; set; }

        public User()
        {
        }

        // constructor to be used when creating a new user
        public User(string userName, string password, string name, string email, int phoneNo, UserType userType)
        {
            UserName = userName;
            Password = password;
            Name = name;
            Email = email;
            PhoneNo = phoneNo;
            UserType = userType;
        }

        public User(int userId, string userName, string name, string email, int phoneNo, string userType)
        {
            UserId = userId;
            UserName = userName;
            Name = name;
            Email = email;
            PhoneNo = phoneNo;
            UserType = userType == "ADMIN" ? UserType.ADMIN : UserType.SYSTEM_USER;
        }

        public bool AddUser(MySqlConnection conn)
        {
            // get password and create hash to store in database
            try
            {
                SHA256 sha256 = SHA256.Create();
                byte[] hashbytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(Password));
                string hashedPassword = Convert.ToBase64String(hashbytes);

                string sql = "INSERT INTO user (username, password, name, email, phone_no, user_type, created_date) VALUES (@username, @password, @name, @email, @phone_no, @user_type, @created_date)";

                MySqlCommand cmd = new MySqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@username", UserName);
                cmd.Parameters.AddWithValue("@password", hashedPassword);
                cmd.Parameters.AddWithValue("@name", Name);
                cmd.Parameters.AddWithValue("@email", Email);
                cmd.Parameters.AddWithValue("@phone_no", PhoneNo);
                cmd.Parameters.AddWithValue("@user_type", UserType.ToString());
                cmd.Parameters.AddWithValue("@created_date", DateTime.Now);

                int result = cmd.ExecuteNonQuery();
                if (result > 0)
                {
                    Console.WriteLine("Insert Successful!");
                    return true;
                }
                else
                {
                    Console.WriteLine("Insert Failed.");
                    return false;
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine("Error !");
                return false;
            }
        }

        public bool UpdateUser(MySqlConnection conn)
        {
            // get password and create hash to store in database
            try
            {
                SHA256 sha256 = SHA256.Create();
                byte[] hashbytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(Password));
                string hashedPassword = Convert.ToBase64String(hashbytes);

                string sql = @"
                    UPDATE user
                    SET 
                        username = @username,
                        password = @password,
                        name = @name,
                        email = @email,
                        phone_no = @phone_no,
                        user_type = @user_type
                    WHERE user_id = @user_id";

                MySqlCommand cmd = new MySqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@username", UserName);
                cmd.Parameters.AddWithValue("@password", hashedPassword);
                cmd.Parameters.AddWithValue("@name", Name);
                cmd.Parameters.AddWithValue("@email", Email);
                cmd.Parameters.AddWithValue("@phone_no", PhoneNo);
                cmd.Parameters.AddWithValue("@user_type", UserType.ToString());
                cmd.Parameters.AddWithValue("@user_id", UserId);

                int result = cmd.ExecuteNonQuery();
                if (result > 0)
                {
                    Console.WriteLine("Update Successful!");
                    return true;
                }
                else
                {
                    Console.WriteLine("Update Failed.");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error !");
                return false;
            }
        }
    }
}
