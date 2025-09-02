namespace inventroy_system.gui
{
    partial class Items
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
            itemsDt = new DataGridView();
            label1 = new Label();
            flowLayoutPanel1 = new FlowLayoutPanel();
            label3 = new Label();
            nameLabel = new Label();
            nameField = new inventroy_system.gui.components.CustomTextBox();
            skuLabel = new Label();
            qtyLabel = new Label();
            label2 = new Label();
            priceField = new inventroy_system.gui.components.CustomTextBox();
            flowLayoutPanel2 = new FlowLayoutPanel();
            borrowPanel = new Panel();
            updateBtn = new Button();
            returnPanel = new Panel();
            deleteBtn = new Button();
            ((System.ComponentModel.ISupportInitialize)itemsDt).BeginInit();
            flowLayoutPanel1.SuspendLayout();
            flowLayoutPanel2.SuspendLayout();
            borrowPanel.SuspendLayout();
            returnPanel.SuspendLayout();
            SuspendLayout();
            // 
            // itemsDt
            // 
            itemsDt.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            itemsDt.Location = new Point(39, 50);
            itemsDt.Name = "itemsDt";
            itemsDt.Size = new Size(563, 426);
            itemsDt.TabIndex = 3;
            itemsDt.CellContentClick += itemsDt_CellContentClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(39, 15);
            label1.Name = "label1";
            label1.Size = new Size(72, 32);
            label1.TabIndex = 2;
            label1.Text = "Items";
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.BackColor = SystemColors.Control;
            flowLayoutPanel1.Controls.Add(label3);
            flowLayoutPanel1.Controls.Add(nameLabel);
            flowLayoutPanel1.Controls.Add(nameField);
            flowLayoutPanel1.Controls.Add(skuLabel);
            flowLayoutPanel1.Controls.Add(qtyLabel);
            flowLayoutPanel1.Controls.Add(label2);
            flowLayoutPanel1.Controls.Add(priceField);
            flowLayoutPanel1.Controls.Add(flowLayoutPanel2);
            flowLayoutPanel1.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel1.Location = new Point(608, 50);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Padding = new Padding(0, 10, 0, 0);
            flowLayoutPanel1.RightToLeft = RightToLeft.No;
            flowLayoutPanel1.Size = new Size(194, 426);
            flowLayoutPanel1.TabIndex = 7;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.Location = new Point(3, 10);
            label3.Margin = new Padding(3, 0, 3, 30);
            label3.Name = "label3";
            label3.Size = new Size(117, 25);
            label3.TabIndex = 1;
            label3.Text = "Item Details";
            // 
            // nameLabel
            // 
            nameLabel.Location = new Point(3, 80);
            nameLabel.Margin = new Padding(3, 15, 3, 0);
            nameLabel.Name = "nameLabel";
            nameLabel.Size = new Size(191, 23);
            nameLabel.TabIndex = 3;
            nameLabel.Text = "Name :";
            nameLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // nameField
            // 
            nameField.BackColor = Color.FromArgb(232, 234, 237);
            nameField.BorderColor = Color.Black;
            nameField.BorderSize = 1;
            nameField.Location = new Point(3, 106);
            nameField.Name = "nameField";
            nameField.Padding = new Padding(0, 5, 0, 1);
            nameField.Size = new Size(191, 32);
            nameField.TabIndex = 14;
            nameField.TextEnabled = true;
            nameField.Texts = "";
            nameField.UnderlinedStyle = true;
            // 
            // skuLabel
            // 
            skuLabel.Location = new Point(3, 151);
            skuLabel.Margin = new Padding(3, 10, 3, 0);
            skuLabel.Name = "skuLabel";
            skuLabel.Size = new Size(191, 23);
            skuLabel.TabIndex = 0;
            skuLabel.Text = "SKU :";
            skuLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // qtyLabel
            // 
            qtyLabel.Location = new Point(3, 189);
            qtyLabel.Margin = new Padding(3, 15, 3, 0);
            qtyLabel.Name = "qtyLabel";
            qtyLabel.Size = new Size(191, 23);
            qtyLabel.TabIndex = 17;
            qtyLabel.Text = "Quantity :";
            qtyLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            label2.Location = new Point(3, 227);
            label2.Margin = new Padding(3, 15, 3, 0);
            label2.Name = "label2";
            label2.Size = new Size(191, 23);
            label2.TabIndex = 18;
            label2.Text = "Price :";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // priceField
            // 
            priceField.BackColor = Color.FromArgb(232, 234, 237);
            priceField.BorderColor = Color.Black;
            priceField.BorderSize = 1;
            priceField.Location = new Point(3, 253);
            priceField.Name = "priceField";
            priceField.Padding = new Padding(0, 5, 0, 1);
            priceField.Size = new Size(191, 32);
            priceField.TabIndex = 19;
            priceField.TextEnabled = true;
            priceField.Texts = "";
            priceField.UnderlinedStyle = true;
            // 
            // flowLayoutPanel2
            // 
            flowLayoutPanel2.Controls.Add(borrowPanel);
            flowLayoutPanel2.Controls.Add(returnPanel);
            flowLayoutPanel2.Location = new Point(20, 308);
            flowLayoutPanel2.Margin = new Padding(20, 20, 3, 3);
            flowLayoutPanel2.Name = "flowLayoutPanel2";
            flowLayoutPanel2.Size = new Size(161, 103);
            flowLayoutPanel2.TabIndex = 20;
            // 
            // borrowPanel
            // 
            borrowPanel.Controls.Add(updateBtn);
            borrowPanel.Location = new Point(3, 3);
            borrowPanel.Name = "borrowPanel";
            borrowPanel.Size = new Size(155, 43);
            borrowPanel.TabIndex = 9;
            // 
            // updateBtn
            // 
            updateBtn.BackColor = SystemColors.ControlDarkDark;
            updateBtn.Dock = DockStyle.Fill;
            updateBtn.FlatAppearance.MouseDownBackColor = Color.Gainsboro;
            updateBtn.FlatAppearance.MouseOverBackColor = Color.Gainsboro;
            updateBtn.FlatStyle = FlatStyle.Flat;
            updateBtn.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            updateBtn.ForeColor = SystemColors.ControlLightLight;
            updateBtn.Location = new Point(0, 0);
            updateBtn.Name = "updateBtn";
            updateBtn.Size = new Size(155, 43);
            updateBtn.TabIndex = 2;
            updateBtn.Text = "Update";
            updateBtn.UseVisualStyleBackColor = false;
            updateBtn.Click += updateBtn_Click;
            // 
            // returnPanel
            // 
            returnPanel.Controls.Add(deleteBtn);
            returnPanel.Location = new Point(3, 52);
            returnPanel.Name = "returnPanel";
            returnPanel.Size = new Size(155, 43);
            returnPanel.TabIndex = 9;
            // 
            // deleteBtn
            // 
            deleteBtn.BackColor = SystemColors.ControlDarkDark;
            deleteBtn.Dock = DockStyle.Fill;
            deleteBtn.FlatAppearance.MouseDownBackColor = Color.Gainsboro;
            deleteBtn.FlatAppearance.MouseOverBackColor = Color.Gainsboro;
            deleteBtn.FlatStyle = FlatStyle.Flat;
            deleteBtn.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            deleteBtn.ForeColor = SystemColors.ControlLightLight;
            deleteBtn.Location = new Point(0, 0);
            deleteBtn.Name = "deleteBtn";
            deleteBtn.Size = new Size(155, 43);
            deleteBtn.TabIndex = 2;
            deleteBtn.Text = "Delete";
            deleteBtn.UseVisualStyleBackColor = false;
            deleteBtn.Click += deleteBtn_Click;
            // 
            // Items
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(flowLayoutPanel1);
            Controls.Add(itemsDt);
            Controls.Add(label1);
            Name = "Items";
            Size = new Size(810, 510);
            ((System.ComponentModel.ISupportInitialize)itemsDt).EndInit();
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            flowLayoutPanel2.ResumeLayout(false);
            borrowPanel.ResumeLayout(false);
            returnPanel.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView itemsDt;
        private Label label1;
        private FlowLayoutPanel flowLayoutPanel1;
        private Label label3;
        private Label nameLabel;
        private Label skuLabel;
        private Label qtyLabel;
        private components.CustomTextBox nameField;
        private Label label2;
        private components.CustomTextBox priceField;
        private FlowLayoutPanel flowLayoutPanel2;
        private Panel borrowPanel;
        private Button updateBtn;
        private Panel returnPanel;
        private Button deleteBtn;
    }
}
