namespace inventroy_system.gui.admin
{
    partial class SystemUsers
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
            label2 = new Label();
            label5 = new Label();
            label4 = new Label();
            label6 = new Label();
            removePanel = new Panel();
            removeBtn = new Button();
            membersDt = new DataGridView();
            label1 = new Label();
            flowLayoutPanel1.SuspendLayout();
            removePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)membersDt).BeginInit();
            SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.BackColor = SystemColors.Control;
            flowLayoutPanel1.Controls.Add(label3);
            flowLayoutPanel1.Controls.Add(label2);
            flowLayoutPanel1.Controls.Add(label5);
            flowLayoutPanel1.Controls.Add(label4);
            flowLayoutPanel1.Controls.Add(label6);
            flowLayoutPanel1.Controls.Add(removePanel);
            flowLayoutPanel1.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel1.Location = new Point(600, 56);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Padding = new Padding(0, 10, 0, 0);
            flowLayoutPanel1.RightToLeft = RightToLeft.No;
            flowLayoutPanel1.Size = new Size(194, 426);
            flowLayoutPanel1.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.Location = new Point(3, 10);
            label3.Margin = new Padding(3, 0, 3, 5);
            label3.Name = "label3";
            label3.Size = new Size(115, 25);
            label3.TabIndex = 1;
            label3.Text = "User Details";
            // 
            // label2
            // 
            label2.Location = new Point(3, 50);
            label2.Margin = new Padding(3, 10, 3, 0);
            label2.Name = "label2";
            label2.Size = new Size(100, 23);
            label2.TabIndex = 0;
            label2.Text = "Name :";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label5
            // 
            label5.Location = new Point(3, 83);
            label5.Margin = new Padding(3, 10, 3, 0);
            label5.Name = "label5";
            label5.Size = new Size(100, 23);
            label5.TabIndex = 13;
            label5.Text = "Username :";
            label5.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            label4.Location = new Point(3, 121);
            label4.Margin = new Padding(3, 15, 3, 0);
            label4.Name = "label4";
            label4.Size = new Size(100, 23);
            label4.TabIndex = 3;
            label4.Text = "Email :";
            label4.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label6
            // 
            label6.Location = new Point(3, 159);
            label6.Margin = new Padding(3, 15, 3, 0);
            label6.Name = "label6";
            label6.Size = new Size(100, 23);
            label6.TabIndex = 11;
            label6.Text = "Phone Number :";
            label6.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // removePanel
            // 
            removePanel.Controls.Add(removeBtn);
            removePanel.Location = new Point(20, 202);
            removePanel.Margin = new Padding(20, 20, 3, 3);
            removePanel.Name = "removePanel";
            removePanel.Size = new Size(155, 43);
            removePanel.TabIndex = 8;
            // 
            // removeBtn
            // 
            removeBtn.BackColor = SystemColors.ControlDarkDark;
            removeBtn.Dock = DockStyle.Fill;
            removeBtn.FlatAppearance.MouseDownBackColor = Color.Gainsboro;
            removeBtn.FlatAppearance.MouseOverBackColor = Color.Gainsboro;
            removeBtn.FlatStyle = FlatStyle.Flat;
            removeBtn.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            removeBtn.ForeColor = SystemColors.ControlLightLight;
            removeBtn.Location = new Point(0, 0);
            removeBtn.Name = "removeBtn";
            removeBtn.Size = new Size(155, 43);
            removeBtn.TabIndex = 2;
            removeBtn.Text = "Remove";
            removeBtn.UseVisualStyleBackColor = false;
            removeBtn.Click += removeBtn_Click;
            // 
            // membersDt
            // 
            membersDt.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            membersDt.Location = new Point(21, 56);
            membersDt.Name = "membersDt";
            membersDt.Size = new Size(563, 426);
            membersDt.TabIndex = 4;
            membersDt.CellContentClick += membersDt_CellContentClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(21, 21);
            label1.Name = "label1";
            label1.Size = new Size(172, 32);
            label1.TabIndex = 3;
            label1.Text = "SYSTEM USERS";
            // 
            // SystemUsers
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(flowLayoutPanel1);
            Controls.Add(membersDt);
            Controls.Add(label1);
            Name = "SystemUsers";
            Size = new Size(810, 550);
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            removePanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)membersDt).EndInit();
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
        private Panel removePanel;
        private Button removeBtn;
        private DataGridView membersDt;
        private Label label1;
        private Label label6;
        private components.CustomTextBox phoneNoField;
        private Label label5;
        private components.CustomTextBox usernameField;
    }
}
