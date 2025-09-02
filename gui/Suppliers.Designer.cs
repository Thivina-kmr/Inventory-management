namespace inventroy_system.gui
{
    partial class Suppliers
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
            suppliersDt = new DataGridView();
            label1 = new Label();
            flowLayoutPanel1 = new FlowLayoutPanel();
            label3 = new Label();
            nameLabel = new Label();
            nameField = new components.CustomTextBox();
            phonelabel = new Label();
            phoneField = new components.CustomTextBox();
            label2 = new Label();
            addressField = new components.CustomTextBox();
            flowLayoutPanel2 = new FlowLayoutPanel();
            borrowPanel = new Panel();
            updateBtn = new Button();
            returnPanel = new Panel();
            deleteBtn = new Button();
            ((System.ComponentModel.ISupportInitialize)suppliersDt).BeginInit();
            flowLayoutPanel1.SuspendLayout();
            flowLayoutPanel2.SuspendLayout();
            borrowPanel.SuspendLayout();
            returnPanel.SuspendLayout();
            SuspendLayout();
            // 
            // suppliersDt
            // 
            suppliersDt.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            suppliersDt.Location = new Point(26, 64);
            suppliersDt.Margin = new Padding(3, 4, 3, 4);
            suppliersDt.Name = "suppliersDt";
            suppliersDt.RowHeadersWidth = 51;
            suppliersDt.Size = new Size(643, 568);
            suppliersDt.TabIndex = 5;
            suppliersDt.CellContentClick += suppliersDt_CellContentClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(26, 17);
            label1.Name = "label1";
            label1.Size = new Size(142, 41);
            label1.TabIndex = 4;
            label1.Text = "Suppliers";
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.BackColor = SystemColors.Control;
            flowLayoutPanel1.Controls.Add(label3);
            flowLayoutPanel1.Controls.Add(nameLabel);
            flowLayoutPanel1.Controls.Add(nameField);
            flowLayoutPanel1.Controls.Add(phonelabel);
            flowLayoutPanel1.Controls.Add(phoneField);
            flowLayoutPanel1.Controls.Add(label2);
            flowLayoutPanel1.Controls.Add(addressField);
            flowLayoutPanel1.Controls.Add(flowLayoutPanel2);
            flowLayoutPanel1.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel1.Location = new Point(688, 64);
            flowLayoutPanel1.Margin = new Padding(3, 4, 3, 4);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Padding = new Padding(0, 13, 0, 0);
            flowLayoutPanel1.RightToLeft = RightToLeft.No;
            flowLayoutPanel1.Size = new Size(222, 568);
            flowLayoutPanel1.TabIndex = 8;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.Location = new Point(3, 13);
            label3.Margin = new Padding(3, 0, 3, 40);
            label3.Name = "label3";
            label3.Size = new Size(186, 32);
            label3.TabIndex = 1;
            label3.Text = "Supplier Details";
            // 
            // nameLabel
            // 
            nameLabel.Location = new Point(3, 105);
            nameLabel.Margin = new Padding(3, 20, 3, 0);
            nameLabel.Name = "nameLabel";
            nameLabel.Size = new Size(218, 31);
            nameLabel.TabIndex = 3;
            nameLabel.Text = "Name :";
            nameLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // nameField
            // 
            nameField.BackColor = Color.FromArgb(232, 234, 237);
            nameField.BorderColor = Color.Black;
            nameField.BorderSize = 1;
            nameField.Location = new Point(3, 141);
            nameField.Margin = new Padding(3, 5, 3, 5);
            nameField.Name = "nameField";
            nameField.Padding = new Padding(0, 7, 0, 1);
            nameField.Size = new Size(218, 40);
            nameField.TabIndex = 14;
            nameField.TextEnabled = true;
            nameField.Texts = "";
            nameField.UnderlinedStyle = true;
            // 
            // phonelabel
            // 
            phonelabel.Location = new Point(3, 206);
            phonelabel.Margin = new Padding(3, 20, 3, 0);
            phonelabel.Name = "phonelabel";
            phonelabel.Size = new Size(218, 31);
            phonelabel.TabIndex = 18;
            phonelabel.Text = "Phone :";
            phonelabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // phoneField
            // 
            phoneField.BackColor = Color.FromArgb(232, 234, 237);
            phoneField.BorderColor = Color.Black;
            phoneField.BorderSize = 1;
            phoneField.Location = new Point(3, 242);
            phoneField.Margin = new Padding(3, 5, 3, 5);
            phoneField.Name = "phoneField";
            phoneField.Padding = new Padding(0, 7, 0, 1);
            phoneField.Size = new Size(218, 40);
            phoneField.TabIndex = 19;
            phoneField.TextEnabled = true;
            phoneField.Texts = "";
            phoneField.UnderlinedStyle = true;
            // 
            // label2
            // 
            label2.Location = new Point(3, 307);
            label2.Margin = new Padding(3, 20, 3, 0);
            label2.Name = "label2";
            label2.Size = new Size(218, 31);
            label2.TabIndex = 21;
            label2.Text = "Address :";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // addressField
            // 
            addressField.BackColor = Color.FromArgb(232, 234, 237);
            addressField.BorderColor = Color.Black;
            addressField.BorderSize = 1;
            addressField.Location = new Point(3, 343);
            addressField.Margin = new Padding(3, 5, 3, 5);
            addressField.Name = "addressField";
            addressField.Padding = new Padding(0, 7, 0, 1);
            addressField.Size = new Size(218, 40);
            addressField.TabIndex = 22;
            addressField.TextEnabled = true;
            addressField.Texts = "";
            addressField.UnderlinedStyle = true;
            addressField.Load += addressField_Load;
            // 
            // flowLayoutPanel2
            // 
            flowLayoutPanel2.Controls.Add(borrowPanel);
            flowLayoutPanel2.Controls.Add(returnPanel);
            flowLayoutPanel2.Location = new Point(23, 415);
            flowLayoutPanel2.Margin = new Padding(23, 27, 3, 4);
            flowLayoutPanel2.Name = "flowLayoutPanel2";
            flowLayoutPanel2.Size = new Size(184, 137);
            flowLayoutPanel2.TabIndex = 20;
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
            // returnPanel
            // 
            returnPanel.Controls.Add(deleteBtn);
            returnPanel.Location = new Point(3, 69);
            returnPanel.Margin = new Padding(3, 4, 3, 4);
            returnPanel.Name = "returnPanel";
            returnPanel.Size = new Size(177, 57);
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
            deleteBtn.Margin = new Padding(3, 4, 3, 4);
            deleteBtn.Name = "deleteBtn";
            deleteBtn.Size = new Size(177, 57);
            deleteBtn.TabIndex = 2;
            deleteBtn.Text = "Delete";
            deleteBtn.UseVisualStyleBackColor = false;
            deleteBtn.Click += deleteBtn_Click;
            // 
            // Suppliers
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(flowLayoutPanel1);
            Controls.Add(suppliersDt);
            Controls.Add(label1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Suppliers";
            Size = new Size(926, 667);
            ((System.ComponentModel.ISupportInitialize)suppliersDt).EndInit();
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            flowLayoutPanel2.ResumeLayout(false);
            borrowPanel.ResumeLayout(false);
            returnPanel.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView suppliersDt;
        private Label label1;
        private FlowLayoutPanel flowLayoutPanel1;
        private Label label3;
        private Label nameLabel;
        private components.CustomTextBox nameField;
        private Label skuLabel;
        private Label qtyLabel;
        private Label phonelabel;
        private components.CustomTextBox phoneField;
        private FlowLayoutPanel flowLayoutPanel2;
        private Panel borrowPanel;
        private Button updateBtn;
        private Panel returnPanel;
        private Button deleteBtn;
        private Label label2;
        private components.CustomTextBox addressField;
    }
}
