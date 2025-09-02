namespace inventroy_system.gui.admin
{
    partial class MainLayout
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            panel1 = new Panel();
            flowLayoutPanel1 = new FlowLayoutPanel();
            nightControlBox1 = new ReaLTaiizor.Controls.NightControlBox();
            label1 = new Label();
            flowLayoutPanel2 = new FlowLayoutPanel();
            itemsSubMenu = new FlowLayoutPanel();
            panel2 = new Panel();
            itemsBtn = new Button();
            bookBtn = new Button();
            panel6 = new Panel();
            addItemBtn = new Button();
            suppliersSubMenu = new FlowLayoutPanel();
            panel4 = new Panel();
            supplierBtn = new Button();
            button6 = new Button();
            panel10 = new Panel();
            addSupplierBtn = new Button();
            odersSubMenu = new FlowLayoutPanel();
            panel3 = new Panel();
            ordersBtn = new Button();
            button9 = new Button();
            panel5 = new Panel();
            addOrderBtn = new Button();
            stkMovSubMenu = new FlowLayoutPanel();
            panel7 = new Panel();
            stkMoveBtn = new Button();
            button3 = new Button();
            panel9 = new Panel();
            addStkMovBtn = new Button();
            panel8 = new Panel();
            logoutBtn = new Button();
            mySqlCommand1 = new MySql.Data.MySqlClient.MySqlCommand();
            sMenuTransistion = new System.Windows.Forms.Timer(components);
            iMenuTransistion = new System.Windows.Forms.Timer(components);
            adminMainV = new Panel();
            stkMenuTransistion = new System.Windows.Forms.Timer(components);
            oMenuTransistion = new System.Windows.Forms.Timer(components);
            panel1.SuspendLayout();
            flowLayoutPanel2.SuspendLayout();
            itemsSubMenu.SuspendLayout();
            panel2.SuspendLayout();
            panel6.SuspendLayout();
            suppliersSubMenu.SuspendLayout();
            panel4.SuspendLayout();
            panel10.SuspendLayout();
            odersSubMenu.SuspendLayout();
            panel3.SuspendLayout();
            panel5.SuspendLayout();
            stkMovSubMenu.SuspendLayout();
            panel7.SuspendLayout();
            panel9.SuspendLayout();
            panel8.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(flowLayoutPanel1);
            panel1.Controls.Add(nightControlBox1);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(1143, 47);
            panel1.TabIndex = 0;
            panel1.MouseDown += panel1_MouseDown;
            panel1.MouseMove += panel1_MouseMove;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Location = new Point(0, 48);
            flowLayoutPanel1.Margin = new Padding(3, 4, 3, 4);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(229, 753);
            flowLayoutPanel1.TabIndex = 1;
            // 
            // nightControlBox1
            // 
            nightControlBox1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            nightControlBox1.BackColor = Color.Transparent;
            nightControlBox1.CloseHoverColor = Color.FromArgb(199, 80, 80);
            nightControlBox1.CloseHoverForeColor = Color.White;
            nightControlBox1.DefaultLocation = true;
            nightControlBox1.DisableMaximizeColor = Color.FromArgb(105, 105, 105);
            nightControlBox1.DisableMinimizeColor = Color.FromArgb(105, 105, 105);
            nightControlBox1.EnableCloseColor = Color.FromArgb(160, 160, 160);
            nightControlBox1.EnableMaximizeButton = false;
            nightControlBox1.EnableMaximizeColor = Color.FromArgb(160, 160, 160);
            nightControlBox1.EnableMinimizeButton = true;
            nightControlBox1.EnableMinimizeColor = Color.FromArgb(160, 160, 160);
            nightControlBox1.Location = new Point(984, 0);
            nightControlBox1.MaximizeHoverColor = Color.FromArgb(15, 255, 255, 255);
            nightControlBox1.MaximizeHoverForeColor = Color.White;
            nightControlBox1.MinimizeHoverColor = Color.FromArgb(15, 255, 255, 255);
            nightControlBox1.MinimizeHoverForeColor = Color.White;
            nightControlBox1.Name = "nightControlBox1";
            nightControlBox1.Size = new Size(139, 31);
            nightControlBox1.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(24, 4);
            label1.Name = "label1";
            label1.Size = new Size(260, 37);
            label1.TabIndex = 0;
            label1.Text = "INVENTORY SYSTEM";
            // 
            // flowLayoutPanel2
            // 
            flowLayoutPanel2.BackColor = SystemColors.ActiveCaptionText;
            flowLayoutPanel2.Controls.Add(itemsSubMenu);
            flowLayoutPanel2.Controls.Add(suppliersSubMenu);
            flowLayoutPanel2.Controls.Add(odersSubMenu);
            flowLayoutPanel2.Controls.Add(stkMovSubMenu);
            flowLayoutPanel2.Controls.Add(panel8);
            flowLayoutPanel2.Dock = DockStyle.Left;
            flowLayoutPanel2.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel2.Location = new Point(0, 47);
            flowLayoutPanel2.Margin = new Padding(3, 4, 3, 4);
            flowLayoutPanel2.Name = "flowLayoutPanel2";
            flowLayoutPanel2.Padding = new Padding(0, 67, 0, 0);
            flowLayoutPanel2.Size = new Size(229, 686);
            flowLayoutPanel2.TabIndex = 11;
            // 
            // itemsSubMenu
            // 
            itemsSubMenu.BackColor = Color.FromArgb(64, 64, 64);
            itemsSubMenu.Controls.Add(panel2);
            itemsSubMenu.Controls.Add(panel6);
            itemsSubMenu.Location = new Point(3, 71);
            itemsSubMenu.Margin = new Padding(3, 4, 3, 4);
            itemsSubMenu.Name = "itemsSubMenu";
            itemsSubMenu.Size = new Size(226, 57);
            itemsSubMenu.TabIndex = 6;
            // 
            // panel2
            // 
            panel2.Controls.Add(itemsBtn);
            panel2.Controls.Add(bookBtn);
            panel2.Location = new Point(0, 0);
            panel2.Margin = new Padding(0);
            panel2.Name = "panel2";
            panel2.Size = new Size(229, 57);
            panel2.TabIndex = 3;
            // 
            // itemsBtn
            // 
            itemsBtn.BackColor = SystemColors.ActiveCaptionText;
            itemsBtn.FlatAppearance.MouseDownBackColor = Color.Gainsboro;
            itemsBtn.FlatAppearance.MouseOverBackColor = Color.Gainsboro;
            itemsBtn.FlatStyle = FlatStyle.Flat;
            itemsBtn.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            itemsBtn.ForeColor = SystemColors.ControlLightLight;
            itemsBtn.Location = new Point(-7, -15);
            itemsBtn.Margin = new Padding(3, 4, 3, 4);
            itemsBtn.Name = "itemsBtn";
            itemsBtn.Size = new Size(243, 85);
            itemsBtn.TabIndex = 3;
            itemsBtn.Text = "Items";
            itemsBtn.UseVisualStyleBackColor = false;
            itemsBtn.Click += itemsBtn_Click;
            // 
            // bookBtn
            // 
            bookBtn.Location = new Point(0, 0);
            bookBtn.Margin = new Padding(3, 4, 3, 4);
            bookBtn.Name = "bookBtn";
            bookBtn.Size = new Size(86, 31);
            bookBtn.TabIndex = 4;
            // 
            // panel6
            // 
            panel6.Controls.Add(addItemBtn);
            panel6.Location = new Point(0, 57);
            panel6.Margin = new Padding(0);
            panel6.Name = "panel6";
            panel6.Size = new Size(229, 57);
            panel6.TabIndex = 8;
            // 
            // addItemBtn
            // 
            addItemBtn.BackColor = Color.FromArgb(64, 64, 64);
            addItemBtn.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            addItemBtn.ForeColor = SystemColors.ControlLightLight;
            addItemBtn.Location = new Point(-13, -16);
            addItemBtn.Margin = new Padding(3, 4, 3, 4);
            addItemBtn.Name = "addItemBtn";
            addItemBtn.Size = new Size(243, 85);
            addItemBtn.TabIndex = 2;
            addItemBtn.Text = "Add";
            addItemBtn.UseVisualStyleBackColor = false;
            addItemBtn.Click += addItemBtn_Click;
            // 
            // suppliersSubMenu
            // 
            suppliersSubMenu.BackColor = Color.FromArgb(64, 64, 64);
            suppliersSubMenu.Controls.Add(panel4);
            suppliersSubMenu.Controls.Add(panel10);
            suppliersSubMenu.Location = new Point(3, 136);
            suppliersSubMenu.Margin = new Padding(3, 4, 3, 4);
            suppliersSubMenu.Name = "suppliersSubMenu";
            suppliersSubMenu.Size = new Size(226, 57);
            suppliersSubMenu.TabIndex = 9;
            // 
            // panel4
            // 
            panel4.Controls.Add(supplierBtn);
            panel4.Controls.Add(button6);
            panel4.Location = new Point(0, 0);
            panel4.Margin = new Padding(0);
            panel4.Name = "panel4";
            panel4.Size = new Size(229, 57);
            panel4.TabIndex = 3;
            // 
            // supplierBtn
            // 
            supplierBtn.BackColor = SystemColors.ActiveCaptionText;
            supplierBtn.FlatAppearance.MouseDownBackColor = Color.Gainsboro;
            supplierBtn.FlatAppearance.MouseOverBackColor = Color.Gainsboro;
            supplierBtn.FlatStyle = FlatStyle.Flat;
            supplierBtn.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            supplierBtn.ForeColor = SystemColors.ControlLightLight;
            supplierBtn.Location = new Point(-7, -15);
            supplierBtn.Margin = new Padding(3, 4, 3, 4);
            supplierBtn.Name = "supplierBtn";
            supplierBtn.Size = new Size(243, 85);
            supplierBtn.TabIndex = 3;
            supplierBtn.Text = "Suppliers";
            supplierBtn.UseVisualStyleBackColor = false;
            supplierBtn.Click += supplierBtn_Click;
            // 
            // button6
            // 
            button6.BackColor = SystemColors.ActiveCaptionText;
            button6.FlatAppearance.MouseDownBackColor = Color.Gainsboro;
            button6.FlatAppearance.MouseOverBackColor = Color.Gainsboro;
            button6.FlatStyle = FlatStyle.Flat;
            button6.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button6.ForeColor = SystemColors.ControlLightLight;
            button6.Location = new Point(-13, -13);
            button6.Margin = new Padding(3, 4, 3, 4);
            button6.Name = "button6";
            button6.Size = new Size(243, 85);
            button6.TabIndex = 2;
            button6.Text = "Items";
            button6.UseVisualStyleBackColor = false;
            // 
            // panel10
            // 
            panel10.Controls.Add(addSupplierBtn);
            panel10.Location = new Point(0, 57);
            panel10.Margin = new Padding(0);
            panel10.Name = "panel10";
            panel10.Size = new Size(229, 57);
            panel10.TabIndex = 8;
            // 
            // addSupplierBtn
            // 
            addSupplierBtn.BackColor = Color.FromArgb(64, 64, 64);
            addSupplierBtn.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            addSupplierBtn.ForeColor = SystemColors.ControlLightLight;
            addSupplierBtn.Location = new Point(-13, -16);
            addSupplierBtn.Margin = new Padding(3, 4, 3, 4);
            addSupplierBtn.Name = "addSupplierBtn";
            addSupplierBtn.Size = new Size(243, 85);
            addSupplierBtn.TabIndex = 2;
            addSupplierBtn.Text = "Add";
            addSupplierBtn.UseVisualStyleBackColor = false;
            addSupplierBtn.Click += addSupplierBtn_Click;
            // 
            // odersSubMenu
            // 
            odersSubMenu.BackColor = Color.FromArgb(64, 64, 64);
            odersSubMenu.Controls.Add(panel3);
            odersSubMenu.Controls.Add(panel5);
            odersSubMenu.Location = new Point(3, 201);
            odersSubMenu.Margin = new Padding(3, 4, 3, 4);
            odersSubMenu.Name = "odersSubMenu";
            odersSubMenu.Size = new Size(226, 57);
            odersSubMenu.TabIndex = 10;
            // 
            // panel3
            // 
            panel3.Controls.Add(ordersBtn);
            panel3.Controls.Add(button9);
            panel3.Location = new Point(0, 0);
            panel3.Margin = new Padding(0);
            panel3.Name = "panel3";
            panel3.Size = new Size(229, 57);
            panel3.TabIndex = 3;
            // 
            // ordersBtn
            // 
            ordersBtn.BackColor = SystemColors.ActiveCaptionText;
            ordersBtn.FlatAppearance.MouseDownBackColor = Color.Gainsboro;
            ordersBtn.FlatAppearance.MouseOverBackColor = Color.Gainsboro;
            ordersBtn.FlatStyle = FlatStyle.Flat;
            ordersBtn.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ordersBtn.ForeColor = SystemColors.ControlLightLight;
            ordersBtn.Location = new Point(-7, -15);
            ordersBtn.Margin = new Padding(3, 4, 3, 4);
            ordersBtn.Name = "ordersBtn";
            ordersBtn.Size = new Size(243, 85);
            ordersBtn.TabIndex = 3;
            ordersBtn.Text = "Orders";
            ordersBtn.UseVisualStyleBackColor = false;
            ordersBtn.Click += ordersBtn_Click;
            // 
            // button9
            // 
            button9.BackColor = SystemColors.ActiveCaptionText;
            button9.FlatAppearance.MouseDownBackColor = Color.Gainsboro;
            button9.FlatAppearance.MouseOverBackColor = Color.Gainsboro;
            button9.FlatStyle = FlatStyle.Flat;
            button9.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button9.ForeColor = SystemColors.ControlLightLight;
            button9.Location = new Point(-13, -13);
            button9.Margin = new Padding(3, 4, 3, 4);
            button9.Name = "button9";
            button9.Size = new Size(243, 85);
            button9.TabIndex = 2;
            button9.Text = "Items";
            button9.UseVisualStyleBackColor = false;
            // 
            // panel5
            // 
            panel5.Controls.Add(addOrderBtn);
            panel5.Location = new Point(0, 57);
            panel5.Margin = new Padding(0);
            panel5.Name = "panel5";
            panel5.Size = new Size(229, 57);
            panel5.TabIndex = 8;
            // 
            // addOrderBtn
            // 
            addOrderBtn.BackColor = Color.FromArgb(64, 64, 64);
            addOrderBtn.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            addOrderBtn.ForeColor = SystemColors.ControlLightLight;
            addOrderBtn.Location = new Point(-13, -16);
            addOrderBtn.Margin = new Padding(3, 4, 3, 4);
            addOrderBtn.Name = "addOrderBtn";
            addOrderBtn.Size = new Size(243, 85);
            addOrderBtn.TabIndex = 2;
            addOrderBtn.Text = "Add";
            addOrderBtn.UseVisualStyleBackColor = false;
            addOrderBtn.Click += addOrderBtn_Click;
            // 
            // stkMovSubMenu
            // 
            stkMovSubMenu.BackColor = Color.FromArgb(64, 64, 64);
            stkMovSubMenu.Controls.Add(panel7);
            stkMovSubMenu.Controls.Add(panel9);
            stkMovSubMenu.Location = new Point(3, 266);
            stkMovSubMenu.Margin = new Padding(3, 4, 3, 4);
            stkMovSubMenu.Name = "stkMovSubMenu";
            stkMovSubMenu.Size = new Size(226, 57);
            stkMovSubMenu.TabIndex = 11;
            // 
            // panel7
            // 
            panel7.Controls.Add(stkMoveBtn);
            panel7.Controls.Add(button3);
            panel7.Location = new Point(0, 0);
            panel7.Margin = new Padding(0);
            panel7.Name = "panel7";
            panel7.Size = new Size(229, 57);
            panel7.TabIndex = 3;
            // 
            // stkMoveBtn
            // 
            stkMoveBtn.BackColor = SystemColors.ActiveCaptionText;
            stkMoveBtn.FlatAppearance.MouseDownBackColor = Color.Gainsboro;
            stkMoveBtn.FlatAppearance.MouseOverBackColor = Color.Gainsboro;
            stkMoveBtn.FlatStyle = FlatStyle.Flat;
            stkMoveBtn.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            stkMoveBtn.ForeColor = SystemColors.ControlLightLight;
            stkMoveBtn.Location = new Point(-7, -15);
            stkMoveBtn.Margin = new Padding(3, 4, 3, 4);
            stkMoveBtn.Name = "stkMoveBtn";
            stkMoveBtn.Size = new Size(243, 85);
            stkMoveBtn.TabIndex = 3;
            stkMoveBtn.Text = "Stock Movements";
            stkMoveBtn.UseVisualStyleBackColor = false;
            stkMoveBtn.Click += stkMoveBtn_Click;
            // 
            // button3
            // 
            button3.BackColor = SystemColors.ActiveCaptionText;
            button3.FlatAppearance.MouseDownBackColor = Color.Gainsboro;
            button3.FlatAppearance.MouseOverBackColor = Color.Gainsboro;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button3.ForeColor = SystemColors.ControlLightLight;
            button3.Location = new Point(-13, -13);
            button3.Margin = new Padding(3, 4, 3, 4);
            button3.Name = "button3";
            button3.Size = new Size(243, 85);
            button3.TabIndex = 2;
            button3.Text = "Items";
            button3.UseVisualStyleBackColor = false;
            // 
            // panel9
            // 
            panel9.Controls.Add(addStkMovBtn);
            panel9.Location = new Point(0, 57);
            panel9.Margin = new Padding(0);
            panel9.Name = "panel9";
            panel9.Size = new Size(229, 57);
            panel9.TabIndex = 8;
            // 
            // addStkMovBtn
            // 
            addStkMovBtn.BackColor = Color.FromArgb(64, 64, 64);
            addStkMovBtn.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            addStkMovBtn.ForeColor = SystemColors.ControlLightLight;
            addStkMovBtn.Location = new Point(-13, -16);
            addStkMovBtn.Margin = new Padding(3, 4, 3, 4);
            addStkMovBtn.Name = "addStkMovBtn";
            addStkMovBtn.Size = new Size(243, 85);
            addStkMovBtn.TabIndex = 2;
            addStkMovBtn.Text = "Add";
            addStkMovBtn.UseVisualStyleBackColor = false;
            addStkMovBtn.Click += addStkMovBtn_Click;
            // 
            // panel8
            // 
            panel8.Controls.Add(logoutBtn);
            panel8.Location = new Point(3, 331);
            panel8.Margin = new Padding(3, 4, 3, 4);
            panel8.Name = "panel8";
            panel8.Size = new Size(229, 57);
            panel8.TabIndex = 6;
            // 
            // logoutBtn
            // 
            logoutBtn.BackColor = SystemColors.ActiveCaptionText;
            logoutBtn.FlatAppearance.MouseDownBackColor = Color.Gainsboro;
            logoutBtn.FlatAppearance.MouseOverBackColor = Color.Gainsboro;
            logoutBtn.FlatStyle = FlatStyle.Flat;
            logoutBtn.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            logoutBtn.ForeColor = SystemColors.ControlLightLight;
            logoutBtn.Location = new Point(-13, -16);
            logoutBtn.Margin = new Padding(3, 4, 3, 4);
            logoutBtn.Name = "logoutBtn";
            logoutBtn.Size = new Size(243, 85);
            logoutBtn.TabIndex = 2;
            logoutBtn.Text = "Logout";
            logoutBtn.UseVisualStyleBackColor = false;
            logoutBtn.Click += logoutBtn_Click;
            // 
            // mySqlCommand1
            // 
            mySqlCommand1.CacheAge = 0;
            mySqlCommand1.Connection = null;
            mySqlCommand1.EnableCaching = false;
            mySqlCommand1.Transaction = null;
            // 
            // sMenuTransistion
            // 
            sMenuTransistion.Interval = 10;
            sMenuTransistion.Tick += sMenuTransistion_Tick;
            // 
            // iMenuTransistion
            // 
            iMenuTransistion.Interval = 10;
            iMenuTransistion.Tick += iMenuTransistion_Tick;
            // 
            // adminMainV
            // 
            adminMainV.Location = new Point(229, 49);
            adminMainV.Margin = new Padding(3, 4, 3, 4);
            adminMainV.Name = "adminMainV";
            adminMainV.Size = new Size(914, 680);
            adminMainV.TabIndex = 12;
            adminMainV.Paint += adminMainV_Paint;
            // 
            // stkMenuTransistion
            // 
            stkMenuTransistion.Interval = 10;
            stkMenuTransistion.Tick += stkMenuTransistion_Tick;
            // 
            // oMenuTransistion
            // 
            oMenuTransistion.Interval = 10;
            oMenuTransistion.Tick += oMenuTransistion_Tick;
            // 
            // MainLayout
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1143, 733);
            Controls.Add(flowLayoutPanel2);
            Controls.Add(panel1);
            Controls.Add(adminMainV);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(3, 4, 3, 4);
            Name = "MainLayout";
            Text = "Books";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            flowLayoutPanel2.ResumeLayout(false);
            itemsSubMenu.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel6.ResumeLayout(false);
            suppliersSubMenu.ResumeLayout(false);
            panel4.ResumeLayout(false);
            panel10.ResumeLayout(false);
            odersSubMenu.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel5.ResumeLayout(false);
            stkMovSubMenu.ResumeLayout(false);
            panel7.ResumeLayout(false);
            panel9.ResumeLayout(false);
            panel8.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private ReaLTaiizor.Controls.NightControlBox nightControlBox1;
        private FlowLayoutPanel flowLayoutPanel1;
        private FlowLayoutPanel flowLayoutPanel2;
        private Button bookBtn;
        private Panel panel2;
        private Panel panel4;
        private Button issueHisBtn;
        private FlowLayoutPanel itemsSubMenu;
        private Panel panel6;
        private Button addItemBtn;
        private MySql.Data.MySqlClient.MySqlCommand mySqlCommand1;
        private System.Windows.Forms.Timer sMenuTransistion;
        private System.Windows.Forms.Timer iMenuTransistion;
        private Panel adminMainV;
        private Panel panel8;
        private Button logoutBtn;
        private Button itemsBtn;
        private FlowLayoutPanel suppliersSubMenu;
        private Button supplierBtn;
        private Button button6;
        private Panel panel10;
        private Button addSupplierBtn;
        private FlowLayoutPanel stkMovSubMenu;
        private Panel panel7;
        private Button stkMoveBtn;
        private Button button3;
        private Panel panel9;
        private Button addStkMovBtn;
        private FlowLayoutPanel odersSubMenu;
        private Panel panel3;
        private Button ordersBtn;
        private Button button9;
        private Panel panel5;
        private Button addOrderBtn;
        private System.Windows.Forms.Timer stkMenuTransistion;
        private System.Windows.Forms.Timer oMenuTransistion;
    }
}