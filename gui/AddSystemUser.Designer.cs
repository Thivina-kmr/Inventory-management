namespace inventroy_system.gui.admin
{
    partial class AddSystemUser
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            flowLayoutPanel1 = new FlowLayoutPanel();
            label3 = new Label();
            label6 = new Label();
            label2 = new Label();
            label4 = new Label();
            label7 = new Label();
            label1 = new Label();
            flowLayoutPanel2 = new FlowLayoutPanel();
            panel8 = new Panel();
            addBtn = new Button();
            panel1 = new Panel();
            resetBtn = new Button();
            flowLayoutPanel1.SuspendLayout();
            flowLayoutPanel2.SuspendLayout();
            panel8.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.BackColor = SystemColors.Control;
            flowLayoutPanel1.Controls.Add(label3);
            flowLayoutPanel1.Controls.Add(label6);
            flowLayoutPanel1.Controls.Add(label2);
            flowLayoutPanel1.Controls.Add(label4);
            flowLayoutPanel1.Controls.Add(label7);
            flowLayoutPanel1.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel1.Location = new Point(29, 99);
            flowLayoutPanel1.Margin = new Padding(3, 4, 3, 4);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Padding = new Padding(0, 13, 0, 0);
            flowLayoutPanel1.RightToLeft = RightToLeft.No;
            flowLayoutPanel1.Size = new Size(514, 564);
            flowLayoutPanel1.TabIndex = 11;
            flowLayoutPanel1.Paint += flowLayoutPanel1_Paint;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(3, 13);
            label3.Margin = new Padding(3, 0, 3, 7);
            label3.Name = "label3";
            label3.Size = new Size(228, 32);
            label3.TabIndex = 1;
            label3.Text = "System User Details";
            // 
            // label6
            // 
            label6.Location = new Point(3, 65);
            label6.Margin = new Padding(3, 13, 3, 0);
            label6.Name = "label6";
            label6.Size = new Size(114, 31);
            label6.TabIndex = 10;
            label6.Text = "Username :";
            label6.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            label2.Location = new Point(3, 109);
            label2.Margin = new Padding(3, 13, 3, 0);
            label2.Name = "label2";
            label2.Size = new Size(114, 31);
            label2.TabIndex = 0;
            label2.Text = "Name :";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            label4.Location = new Point(3, 160);
            label4.Margin = new Padding(3, 20, 3, 0);
            label4.Name = "label4";
            label4.Size = new Size(114, 31);
            label4.TabIndex = 3;
            label4.Text = "Email :";
            label4.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label7
            // 
            label7.Location = new Point(3, 211);
            label7.Margin = new Padding(3, 20, 3, 0);
            label7.Name = "label7";
            label7.Size = new Size(114, 31);
            label7.TabIndex = 12;
            label7.Text = "Phone Number :";
            label7.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(29, 28);
            label1.Name = "label1";
            label1.Size = new Size(274, 41);
            label1.TabIndex = 10;
            label1.Text = "ADD SYSTEM USER";
            label1.Click += label1_Click;
            // 
            // flowLayoutPanel2
            // 
            flowLayoutPanel2.Controls.Add(panel8);
            flowLayoutPanel2.Controls.Add(panel1);
            flowLayoutPanel2.Location = new Point(670, 536);
            flowLayoutPanel2.Margin = new Padding(3, 4, 3, 4);
            flowLayoutPanel2.Name = "flowLayoutPanel2";
            flowLayoutPanel2.Size = new Size(229, 132);
            flowLayoutPanel2.TabIndex = 12;
            // 
            // panel8
            // 
            panel8.Controls.Add(addBtn);
            panel8.Location = new Point(0, 4);
            panel8.Margin = new Padding(0, 4, 0, 4);
            panel8.Name = "panel8";
            panel8.Size = new Size(229, 57);
            panel8.TabIndex = 7;
            // 
            // addBtn
            // 
            addBtn.BackColor = SystemColors.ControlDarkDark;
            addBtn.FlatAppearance.MouseDownBackColor = Color.Gainsboro;
            addBtn.FlatAppearance.MouseOverBackColor = Color.Gainsboro;
            addBtn.FlatStyle = FlatStyle.Flat;
            addBtn.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            addBtn.ForeColor = SystemColors.ControlLightLight;
            addBtn.Location = new Point(-13, -16);
            addBtn.Margin = new Padding(3, 4, 3, 4);
            addBtn.Name = "addBtn";
            addBtn.Size = new Size(243, 85);
            addBtn.TabIndex = 2;
            addBtn.Text = "Add";
            addBtn.UseVisualStyleBackColor = false;
            addBtn.Click += addBtn_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(resetBtn);
            panel1.Location = new Point(0, 69);
            panel1.Margin = new Padding(0, 4, 0, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(229, 57);
            panel1.TabIndex = 8;
            // 
            // resetBtn
            // 
            resetBtn.BackColor = SystemColors.ButtonHighlight;
            resetBtn.FlatAppearance.MouseDownBackColor = Color.Gainsboro;
            resetBtn.FlatAppearance.MouseOverBackColor = Color.Gainsboro;
            resetBtn.FlatStyle = FlatStyle.Flat;
            resetBtn.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            resetBtn.ForeColor = SystemColors.ActiveCaptionText;
            resetBtn.Location = new Point(-13, -16);
            resetBtn.Margin = new Padding(3, 4, 3, 4);
            resetBtn.Name = "resetBtn";
            resetBtn.Size = new Size(243, 85);
            resetBtn.TabIndex = 2;
            resetBtn.Text = "Reset";
            resetBtn.UseVisualStyleBackColor = false;
            resetBtn.Click += resetBtn_Click;
            // 
            // AddSystemUser
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(flowLayoutPanel1);
            Controls.Add(label1);
            Controls.Add(flowLayoutPanel2);
            Margin = new Padding(3, 4, 3, 4);
            Name = "AddSystemUser";
            Size = new Size(926, 733);
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            flowLayoutPanel2.ResumeLayout(false);
            panel8.ResumeLayout(false);
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private FlowLayoutPanel flowLayoutPanel1;
        private Label label3;
        private Label label2;
        private components.CustomTextBox nameField;
        private Label label4;
        private components.CustomTextBox emailField;
        private Label label1;
        private FlowLayoutPanel flowLayoutPanel2;
        private Panel panel8;
        private Button addBtn;
        private Panel panel1;
        private Button resetBtn;
        private Label label6;
        private components.CustomTextBox usernameField;
        private Label label7;
        private components.CustomTextBox phoneNoField;
    }
}
