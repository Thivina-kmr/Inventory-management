namespace inventroy_system.gui
{
    partial class AddOrder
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
            itemField = new components.CustomTextBox();
            label4 = new Label();
            supplierField = new components.CustomTextBox();
            label2 = new Label();
            qtyField = new components.CustomTextBox();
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
            flowLayoutPanel1.Controls.Add(itemField);
            flowLayoutPanel1.Controls.Add(label4);
            flowLayoutPanel1.Controls.Add(supplierField);
            flowLayoutPanel1.Controls.Add(label2);
            flowLayoutPanel1.Controls.Add(qtyField);
            flowLayoutPanel1.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel1.Location = new Point(29, 107);
            flowLayoutPanel1.Margin = new Padding(3, 4, 3, 4);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Padding = new Padding(0, 13, 0, 0);
            flowLayoutPanel1.RightToLeft = RightToLeft.No;
            flowLayoutPanel1.Size = new Size(514, 535);
            flowLayoutPanel1.TabIndex = 11;
            flowLayoutPanel1.Paint += flowLayoutPanel1_Paint;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(3, 13);
            label3.Margin = new Padding(3, 0, 3, 40);
            label3.Name = "label3";
            label3.Size = new Size(158, 32);
            label3.TabIndex = 1;
            label3.Text = "Order Details";
            // 
            // label6
            // 
            label6.Location = new Point(3, 105);
            label6.Margin = new Padding(3, 20, 3, 0);
            label6.Name = "label6";
            label6.Size = new Size(177, 31);
            label6.TabIndex = 9;
            label6.Text = "Item (Enter Item SKU):";
            label6.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // itemField
            // 
            itemField.BackColor = Color.FromArgb(232, 234, 237);
            itemField.BorderColor = Color.Black;
            itemField.BorderSize = 1;
            itemField.Location = new Point(3, 141);
            itemField.Margin = new Padding(3, 5, 3, 5);
            itemField.Name = "itemField";
            itemField.Padding = new Padding(0, 7, 0, 1);
            itemField.Size = new Size(511, 40);
            itemField.TabIndex = 10;
            itemField.TextEnabled = true;
            itemField.Texts = "";
            itemField.UnderlinedStyle = true;
            itemField.Load += itemField_Load;
            // 
            // label4
            // 
            label4.Location = new Point(3, 206);
            label4.Margin = new Padding(3, 20, 3, 0);
            label4.Name = "label4";
            label4.Size = new Size(229, 31);
            label4.TabIndex = 3;
            label4.Text = "Supplier (Enter supplier name):";
            label4.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // supplierField
            // 
            supplierField.BackColor = Color.FromArgb(232, 234, 237);
            supplierField.BorderColor = Color.Black;
            supplierField.BorderSize = 1;
            supplierField.Location = new Point(3, 242);
            supplierField.Margin = new Padding(3, 5, 3, 5);
            supplierField.Name = "supplierField";
            supplierField.Padding = new Padding(0, 7, 0, 1);
            supplierField.Size = new Size(511, 40);
            supplierField.TabIndex = 6;
            supplierField.TextEnabled = true;
            supplierField.Texts = "";
            supplierField.UnderlinedStyle = true;
            // 
            // label2
            // 
            label2.Location = new Point(3, 307);
            label2.Margin = new Padding(3, 20, 3, 0);
            label2.Name = "label2";
            label2.Size = new Size(229, 31);
            label2.TabIndex = 12;
            label2.Text = "Quantity";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // qtyField
            // 
            qtyField.BackColor = Color.FromArgb(232, 234, 237);
            qtyField.BorderColor = Color.Black;
            qtyField.BorderSize = 1;
            qtyField.Location = new Point(3, 343);
            qtyField.Margin = new Padding(3, 5, 3, 5);
            qtyField.Name = "qtyField";
            qtyField.Padding = new Padding(0, 7, 0, 1);
            qtyField.Size = new Size(511, 40);
            qtyField.TabIndex = 13;
            qtyField.TextEnabled = true;
            qtyField.Texts = "";
            qtyField.UnderlinedStyle = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(29, 39);
            label1.Name = "label1";
            label1.Size = new Size(186, 41);
            label1.TabIndex = 10;
            label1.Text = "ADD ORDER";
            // 
            // flowLayoutPanel2
            // 
            flowLayoutPanel2.Controls.Add(panel8);
            flowLayoutPanel2.Controls.Add(panel1);
            flowLayoutPanel2.Location = new Point(670, 509);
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
            // AddOrder
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(flowLayoutPanel1);
            Controls.Add(label1);
            Controls.Add(flowLayoutPanel2);
            Margin = new Padding(3, 4, 3, 4);
            Name = "AddOrder";
            Size = new Size(926, 680);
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
        private Label label4;
        private components.CustomTextBox supplierField;
        private Label label6;
        private components.CustomTextBox itemField;
        private Label label1;
        private FlowLayoutPanel flowLayoutPanel2;
        private Panel panel8;
        private Button addBtn;
        private Panel panel1;
        private Button resetBtn;
        private Label label2;
        private components.CustomTextBox qtyField;
    }
}
