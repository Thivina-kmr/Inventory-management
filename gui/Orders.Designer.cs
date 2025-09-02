namespace inventroy_system.gui
{
    partial class Orders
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
            ordersDt = new DataGridView();
            label1 = new Label();
            flowLayoutPanel1 = new FlowLayoutPanel();
            label3 = new Label();
            itemLabel = new Label();
            supplierLabel = new Label();
            orderDateLabel = new Label();
            label5 = new Label();
            qtyField = new components.CustomTextBox();
            label6 = new Label();
            statusSelect = new ComboBox();
            flowLayoutPanel2 = new FlowLayoutPanel();
            borrowPanel = new Panel();
            updateBtn = new Button();
            ((System.ComponentModel.ISupportInitialize)ordersDt).BeginInit();
            flowLayoutPanel1.SuspendLayout();
            flowLayoutPanel2.SuspendLayout();
            borrowPanel.SuspendLayout();
            SuspendLayout();
            // 
            // ordersDt
            // 
            ordersDt.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            ordersDt.Location = new Point(34, 64);
            ordersDt.Margin = new Padding(3, 4, 3, 4);
            ordersDt.Name = "ordersDt";
            ordersDt.RowHeadersWidth = 51;
            ordersDt.Size = new Size(643, 568);
            ordersDt.TabIndex = 5;
            ordersDt.CellContentClick += ordersDt_CellContentClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(34, 17);
            label1.Name = "label1";
            label1.Size = new Size(108, 41);
            label1.TabIndex = 4;
            label1.Text = "Orders";
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.BackColor = SystemColors.Control;
            flowLayoutPanel1.Controls.Add(label3);
            flowLayoutPanel1.Controls.Add(itemLabel);
            flowLayoutPanel1.Controls.Add(supplierLabel);
            flowLayoutPanel1.Controls.Add(orderDateLabel);
            flowLayoutPanel1.Controls.Add(label5);
            flowLayoutPanel1.Controls.Add(qtyField);
            flowLayoutPanel1.Controls.Add(label6);
            flowLayoutPanel1.Controls.Add(statusSelect);
            flowLayoutPanel1.Controls.Add(flowLayoutPanel2);
            flowLayoutPanel1.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel1.Location = new Point(685, 64);
            flowLayoutPanel1.Margin = new Padding(3, 4, 3, 4);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Padding = new Padding(0, 13, 0, 0);
            flowLayoutPanel1.RightToLeft = RightToLeft.No;
            flowLayoutPanel1.Size = new Size(222, 568);
            flowLayoutPanel1.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.Location = new Point(3, 13);
            label3.Margin = new Padding(3, 0, 3, 40);
            label3.Name = "label3";
            label3.Size = new Size(159, 32);
            label3.TabIndex = 1;
            label3.Text = "Order Details";
            // 
            // itemLabel
            // 
            itemLabel.Location = new Point(3, 98);
            itemLabel.Margin = new Padding(3, 13, 3, 0);
            itemLabel.Name = "itemLabel";
            itemLabel.Size = new Size(218, 31);
            itemLabel.TabIndex = 0;
            itemLabel.Text = "Item(SKU) :";
            itemLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // supplierLabel
            // 
            supplierLabel.Location = new Point(3, 149);
            supplierLabel.Margin = new Padding(3, 20, 3, 0);
            supplierLabel.Name = "supplierLabel";
            supplierLabel.Size = new Size(218, 31);
            supplierLabel.TabIndex = 3;
            supplierLabel.Text = "Supplier :";
            supplierLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // orderDateLabel
            // 
            orderDateLabel.Location = new Point(3, 200);
            orderDateLabel.Margin = new Padding(3, 20, 3, 0);
            orderDateLabel.Name = "orderDateLabel";
            orderDateLabel.Size = new Size(218, 31);
            orderDateLabel.TabIndex = 17;
            orderDateLabel.Text = "Order Date :";
            orderDateLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label5
            // 
            label5.Location = new Point(3, 251);
            label5.Margin = new Padding(3, 20, 3, 0);
            label5.Name = "label5";
            label5.Size = new Size(114, 31);
            label5.TabIndex = 7;
            label5.Text = "Quantity";
            label5.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // qtyField
            // 
            qtyField.BackColor = Color.FromArgb(232, 234, 237);
            qtyField.BorderColor = Color.Black;
            qtyField.BorderSize = 1;
            qtyField.Location = new Point(3, 287);
            qtyField.Margin = new Padding(3, 5, 3, 5);
            qtyField.Name = "qtyField";
            qtyField.Padding = new Padding(0, 7, 0, 1);
            qtyField.Size = new Size(218, 40);
            qtyField.TabIndex = 14;
            qtyField.TextEnabled = true;
            qtyField.Texts = "";
            qtyField.UnderlinedStyle = true;
            // 
            // label6
            // 
            label6.Location = new Point(3, 352);
            label6.Margin = new Padding(3, 20, 3, 0);
            label6.Name = "label6";
            label6.Size = new Size(114, 31);
            label6.TabIndex = 15;
            label6.Text = "Status :";
            label6.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // statusSelect
            // 
            statusSelect.FormattingEnabled = true;
            statusSelect.Location = new Point(3, 387);
            statusSelect.Margin = new Padding(3, 4, 3, 4);
            statusSelect.Name = "statusSelect";
            statusSelect.Size = new Size(218, 28);
            statusSelect.TabIndex = 16;
            statusSelect.SelectedIndexChanged += statusSelect_SelectedIndexChanged;
            // 
            // flowLayoutPanel2
            // 
            flowLayoutPanel2.Controls.Add(borrowPanel);
            flowLayoutPanel2.Location = new Point(23, 446);
            flowLayoutPanel2.Margin = new Padding(23, 27, 3, 4);
            flowLayoutPanel2.Name = "flowLayoutPanel2";
            flowLayoutPanel2.Size = new Size(184, 69);
            flowLayoutPanel2.TabIndex = 10;
            // 
            // borrowPanel
            // 
            borrowPanel.Controls.Add(updateBtn);
            borrowPanel.Location = new Point(3, 4);
            borrowPanel.Margin = new Padding(3, 4, 3, 4);
            borrowPanel.Name = "borrowPanel";
            borrowPanel.Size = new Size(177, 57);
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
            updateBtn.Margin = new Padding(3, 4, 3, 4);
            updateBtn.Name = "updateBtn";
            updateBtn.Size = new Size(177, 57);
            updateBtn.TabIndex = 2;
            updateBtn.Text = "Update";
            updateBtn.UseVisualStyleBackColor = false;
            updateBtn.Click += updateBtn_Click;
            // 
            // Orders
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(flowLayoutPanel1);
            Controls.Add(ordersDt);
            Controls.Add(label1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Orders";
            Size = new Size(926, 667);
            ((System.ComponentModel.ISupportInitialize)ordersDt).EndInit();
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            flowLayoutPanel2.ResumeLayout(false);
            borrowPanel.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView ordersDt;
        private Label label1;
        private FlowLayoutPanel flowLayoutPanel1;
        private Label label3;
        private Label itemLabel;
        private Label supplierLabel;
        private Label label5;
        private FlowLayoutPanel flowLayoutPanel2;
        private Panel borrowPanel;
        private Button updateBtn;
        private components.CustomTextBox qtyField;
        private Label label6;
        private ComboBox statusSelect;
        private Label orderDateLabel;
    }
}
