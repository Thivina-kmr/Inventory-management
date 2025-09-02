namespace inventroy_system.gui
{
    partial class StkMov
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
            stkMoveDt = new DataGridView();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)stkMoveDt).BeginInit();
            SuspendLayout();
            // 
            // stkMoveDt
            // 
            stkMoveDt.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            stkMoveDt.Location = new Point(22, 73);
            stkMoveDt.Margin = new Padding(3, 4, 3, 4);
            stkMoveDt.Name = "stkMoveDt";
            stkMoveDt.RowHeadersWidth = 51;
            stkMoveDt.Size = new Size(871, 568);
            stkMoveDt.TabIndex = 10;
            stkMoveDt.CellContentClick += stkMoveDt_CellContentClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(22, 27);
            label1.Name = "label1";
            label1.Size = new Size(239, 41);
            label1.TabIndex = 9;
            label1.Text = "Stock Movement";
            // 
            // StkMov
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(stkMoveDt);
            Controls.Add(label1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "StkMov";
            Size = new Size(926, 667);
            ((System.ComponentModel.ISupportInitialize)stkMoveDt).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView stkMoveDt;
        private Label label1;
    }
}
