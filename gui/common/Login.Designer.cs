namespace inventroy_system.gui.common
{
    partial class Login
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            panel1 = new Panel();
            flowLayoutPanel1 = new FlowLayoutPanel();
            nightControlBox1 = new ReaLTaiizor.Controls.NightControlBox();
            label1 = new Label();
            flowLayoutPanel2 = new FlowLayoutPanel();
            flowLayoutPanel3 = new FlowLayoutPanel();
            label2 = new Label();
            label3 = new Label();
            usernameField = new components.CustomTextBox();
            label4 = new Label();
            passField = new components.CustomTextBox();
            panel8 = new Panel();
            loginBtn = new Button();
            panel1.SuspendLayout();
            flowLayoutPanel3.SuspendLayout();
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
            panel1.TabIndex = 1;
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
            label1.Size = new Size(358, 37);
            label1.TabIndex = 0;
            label1.Text = "INVENTORY SYSTEM | LOGIN";
            // 
            // flowLayoutPanel2
            // 
            flowLayoutPanel2.BackgroundImage = (Image)resources.GetObject("flowLayoutPanel2.BackgroundImage");
            flowLayoutPanel2.Dock = DockStyle.Right;
            flowLayoutPanel2.Location = new Point(657, 47);
            flowLayoutPanel2.Margin = new Padding(0);
            flowLayoutPanel2.Name = "flowLayoutPanel2";
            flowLayoutPanel2.Size = new Size(486, 686);
            flowLayoutPanel2.TabIndex = 2;
            flowLayoutPanel2.Paint += flowLayoutPanel2_Paint;
            // 
            // flowLayoutPanel3
            // 
            flowLayoutPanel3.Controls.Add(label2);
            flowLayoutPanel3.Controls.Add(label3);
            flowLayoutPanel3.Controls.Add(usernameField);
            flowLayoutPanel3.Controls.Add(label4);
            flowLayoutPanel3.Controls.Add(passField);
            flowLayoutPanel3.Controls.Add(panel8);
            flowLayoutPanel3.Dock = DockStyle.Left;
            flowLayoutPanel3.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel3.Location = new Point(0, 47);
            flowLayoutPanel3.Margin = new Padding(0);
            flowLayoutPanel3.Name = "flowLayoutPanel3";
            flowLayoutPanel3.Padding = new Padding(114, 133, 0, 0);
            flowLayoutPanel3.Size = new Size(657, 686);
            flowLayoutPanel3.TabIndex = 3;
            flowLayoutPanel3.Paint += flowLayoutPanel3_Paint;
            // 
            // label2
            // 
            label2.BackColor = SystemColors.Control;
            label2.Font = new Font("Segoe UI", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(117, 133);
            label2.Margin = new Padding(3, 0, 3, 27);
            label2.Name = "label2";
            label2.Size = new Size(153, 60);
            label2.TabIndex = 0;
            label2.Text = "LOGIN";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(117, 233);
            label3.Margin = new Padding(3, 13, 3, 0);
            label3.Name = "label3";
            label3.Size = new Size(99, 28);
            label3.TabIndex = 2;
            label3.Text = "Username";
            // 
            // usernameField
            // 
            usernameField.BackColor = SystemColors.Control;
            usernameField.BorderColor = Color.Black;
            usernameField.BorderSize = 1;
            usernameField.Location = new Point(117, 266);
            usernameField.Margin = new Padding(3, 5, 3, 5);
            usernameField.Name = "usernameField";
            usernameField.Padding = new Padding(0, 7, 0, 1);
            usernameField.Size = new Size(286, 40);
            usernameField.TabIndex = 1;
            usernameField.TextEnabled = true;
            usernameField.Texts = "";
            usernameField.UnderlinedStyle = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(117, 324);
            label4.Margin = new Padding(3, 13, 3, 0);
            label4.Name = "label4";
            label4.Size = new Size(93, 28);
            label4.TabIndex = 4;
            label4.Text = "Password";
            // 
            // passField
            // 
            passField.BackColor = SystemColors.Control;
            passField.BorderColor = Color.Black;
            passField.BorderSize = 1;
            passField.Location = new Point(117, 357);
            passField.Margin = new Padding(3, 5, 3, 5);
            passField.Name = "passField";
            passField.Padding = new Padding(0, 7, 0, 1);
            passField.Size = new Size(286, 40);
            passField.TabIndex = 3;
            passField.TextEnabled = true;
            passField.Texts = "";
            passField.UnderlinedStyle = true;
            // 
            // panel8
            // 
            panel8.Controls.Add(loginBtn);
            panel8.Location = new Point(114, 442);
            panel8.Margin = new Padding(0, 40, 0, 4);
            panel8.Name = "panel8";
            panel8.Size = new Size(157, 57);
            panel8.TabIndex = 8;
            // 
            // loginBtn
            // 
            loginBtn.BackColor = SystemColors.ControlDarkDark;
            loginBtn.Dock = DockStyle.Fill;
            loginBtn.FlatAppearance.MouseDownBackColor = Color.Gainsboro;
            loginBtn.FlatAppearance.MouseOverBackColor = Color.Gainsboro;
            loginBtn.FlatStyle = FlatStyle.Flat;
            loginBtn.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            loginBtn.ForeColor = SystemColors.ControlLightLight;
            loginBtn.Location = new Point(0, 0);
            loginBtn.Margin = new Padding(3, 4, 3, 4);
            loginBtn.Name = "loginBtn";
            loginBtn.Size = new Size(157, 57);
            loginBtn.TabIndex = 2;
            loginBtn.Text = "Login";
            loginBtn.UseVisualStyleBackColor = false;
            loginBtn.Click += loginBtn_Click;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1143, 733);
            Controls.Add(flowLayoutPanel3);
            Controls.Add(flowLayoutPanel2);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(3, 4, 3, 4);
            Name = "Login";
            Text = "Login";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            flowLayoutPanel3.ResumeLayout(false);
            flowLayoutPanel3.PerformLayout();
            panel8.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private FlowLayoutPanel flowLayoutPanel1;
        private ReaLTaiizor.Controls.NightControlBox nightControlBox1;
        private Label label1;
        private FlowLayoutPanel flowLayoutPanel2;
        private FlowLayoutPanel flowLayoutPanel3;
        private Label label2;
        private Label label3;
        private components.CustomTextBox usernameField;
        private Label label4;
        private components.CustomTextBox passField;
        private Panel panel8;
        private Button loginBtn;
    }
}