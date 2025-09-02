using inventroy_system.gui.common;
using inventroy_system.models;
using MySql.Data.MySqlClient;

namespace inventroy_system.gui.admin
{
    public partial class MainLayout : Form
    {

        private MySqlConnection conn;

        private SystemUser user;

        private NavControl navControl;

        private bool iMenuExpand;

        private bool sMenuExpand;

        private bool stkMenuExpand;

        private bool oMenuExpand;

        private Login loginScreen;

        private Items items;

        private Suppliers suppliers;

        private Orders orders;

        private StkMov stkMov;

        private Point mouseLoc;

        public MainLayout(Login loginScreen, MySqlConnection conn, SystemUser user)
        {
            InitializeComponent();
            this.conn = conn;
            this.user = user;
            this.iMenuExpand = false;
            this.sMenuExpand = false;
            this.stkMenuExpand = false;
            this.oMenuExpand = false;
            this.loginScreen = loginScreen;
            initNavControl();

        }

        public void initNavControl()
        {
            this.items = new Items(true, conn, this.user);
            this.suppliers = new Suppliers(true, conn, this.user);
            this.orders = new Orders(true, conn, this.user);
            this.stkMov = new StkMov(true, conn, this.user);
            List<UserControl> userControls = new List<UserControl>()
            { new CommonMain(), this.items, new AddItem(conn), this.suppliers, new AddSupplier(conn), this.orders, new AddOrder(conn, this.user), this.stkMov, new AddStockMovement(conn, this.user) };

            navControl = new NavControl(userControls, adminMainV);
            navControl.Display(0);
        }

        private void itemsBtn_Click(object sender, EventArgs e)
        {
            iMenuTransistion.Start();
            navControl.Display(1);
            this.items.LoadDataToTable();

        }
        private void addItemBtn_Click(object sender, EventArgs e)
        {
            navControl.Display(2);
        }

        private void supplierBtn_Click(object sender, EventArgs e)
        {
            sMenuTransistion.Start();
            navControl.Display(3);
            this.suppliers.LoadDataToTable();
        }
        private void addSupplierBtn_Click(object sender, EventArgs e)
        {
            navControl.Display(4);
        }

        private void ordersBtn_Click(object sender, EventArgs e)
        {
            oMenuTransistion.Start();
            navControl.Display(5);
            this.orders.LoadDataToTable();
        }

        private void addOrderBtn_Click(object sender, EventArgs e)
        {
            navControl.Display(6);
        }

        private void stkMoveBtn_Click(object sender, EventArgs e)
        {
            stkMenuTransistion.Start();
            navControl.Display(7);
            this.stkMov.LoadDataToTable();
        }

        private void addStkMovBtn_Click(object sender, EventArgs e)
        {
            navControl.Display(8);
        }



        private void logoutBtn_Click(object sender, EventArgs e)
        {
            this.Close();
            loginScreen.Reset();
            loginScreen.Show();
        }

        private void iMenuTransistion_Tick(object sender, EventArgs e)
        {
            if (!iMenuExpand)
            {
                itemsSubMenu.Height += 10;
                if (itemsSubMenu.Height >= 100)
                {
                    iMenuTransistion.Stop();
                    iMenuExpand = true;
                }
            }
            else
            {
                itemsSubMenu.Height -= 10;
                if (itemsSubMenu.Height <= 43)
                {
                    iMenuTransistion.Stop();
                    iMenuExpand = false;
                }
            }
        }

        private void sMenuTransistion_Tick(object sender, EventArgs e)
        {
            if (!sMenuExpand)
            {
                suppliersSubMenu.Height += 10;
                if (suppliersSubMenu.Height >= 100)
                {
                    sMenuTransistion.Stop();
                    sMenuExpand = true;
                }
            }
            else
            {
                suppliersSubMenu.Height -= 10;
                if (suppliersSubMenu.Height <= 43)
                {
                    sMenuTransistion.Stop();
                    sMenuExpand = false;
                }
            }
        }

        private void stkMenuTransistion_Tick(object sender, EventArgs e)
        {
            if (!stkMenuExpand)
            {
                stkMovSubMenu.Height += 10;
                if (stkMovSubMenu.Height >= 100)
                {
                    stkMenuTransistion.Stop();
                    stkMenuExpand = true;
                }
            }
            else
            {
                stkMovSubMenu.Height -= 10;
                if (stkMovSubMenu.Height <= 43)
                {
                    stkMenuTransistion.Stop();
                    stkMenuExpand = false;
                }
            }
        }

        private void oMenuTransistion_Tick(object sender, EventArgs e)
        {
            if (!oMenuExpand)
            {
                odersSubMenu.Height += 10;
                if (odersSubMenu.Height >= 100)
                {
                    oMenuTransistion.Stop();
                    oMenuExpand = true;
                }
            }
            else
            {
                odersSubMenu.Height -= 10;
                if (odersSubMenu.Height <= 43)
                {
                    oMenuTransistion.Stop();
                    oMenuExpand = false;
                }
            }
        }

        private void panel1_MouseDown(object sender, MouseEventArgs e)
        {
            this.mouseLoc = new Point(-e.X, -e.Y);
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

        private void adminMainV_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
