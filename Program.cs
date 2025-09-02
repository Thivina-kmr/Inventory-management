using inventroy_system.gui.common;
using inventroy_system.models;

namespace inventroy_system
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            DataSource ds = new DataSource();

            // to add initial user
            //User user = new User("SYSTEM", "password@123", "System", "system@test.io", 0711234567, UserType.ADMIN);
            //user.AddUser(ds.Conn);
            //Application.Run(new Login(ds.Conn));
            Application.Run(new Login(ds.Conn));

        }
    }
}