using inventroy_system.models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace inventroy_system.gui
{
    public partial class AddStockMovement : UserControl
    {
        private MySqlConnection conn;
        private SystemUser user;
        private StockMovement stockMovement;

        public AddStockMovement(MySqlConnection conn, SystemUser user)
        {
            InitializeComponent();
            this.conn = conn;
            this.user = user;
            // Populate status select with enum values
            movTypeSelect.DataSource = Enum.GetValues(typeof(StkMovType));
        }

        private void addBtn_Click(object sender, EventArgs e)
        {
            //if all fields are valid add new stock movement
            if (FieldsValid())
            {
                try
                {
                    string sql = "INSERT INTO stock_movement (item_id, movement_type, qty, reason, user_id, movement_date) " +
                                "VALUES (@item_id, @movement_type, @qty, @reason, @user_id, @movement_date)";

                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@item_id", stockMovement.ItemId);
                    cmd.Parameters.AddWithValue("@movement_type", stockMovement.MovementType.ToString());
                    cmd.Parameters.AddWithValue("@qty", stockMovement.Qty);
                    cmd.Parameters.AddWithValue("@reason", stockMovement.Reason);
                    cmd.Parameters.AddWithValue("@user_id", stockMovement.userId);
                    cmd.Parameters.AddWithValue("@movement_date", DateTime.Now);

                    int result = cmd.ExecuteNonQuery();
                    if (result > 0)
                    {
                        // Handle item quantity update based on movement type
                        string updateItemSql;
                        if (stockMovement.MovementType == StkMovType.ADJUSTMENT)
                        {
                            // For adjustment, we set the quantity directly
                            updateItemSql = "UPDATE item SET qty = @qty WHERE item_id = @item_id";
                        }
                        else
                        {
                            // For addition/reduction, we modify the existing quantity
                            string operation = stockMovement.MovementType == StkMovType.REDUCTION ? "-" : "+";
                            updateItemSql = $"UPDATE item SET qty = qty {operation} @qty WHERE item_id = @item_id";
                        }

                        cmd = new MySqlCommand(updateItemSql, conn);
                        cmd.Parameters.AddWithValue("@qty", stockMovement.Qty);
                        cmd.Parameters.AddWithValue("@item_id", stockMovement.ItemId);

                        result = cmd.ExecuteNonQuery();
                        if (result > 0)
                        {
                            MessageBox.Show("Stock Movement Added Successfully!");
                            ClearForm();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Error adding stock movement!");
                    }
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show("Database Error: " + ex.Message);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void resetBtn_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private bool FieldsValid()
        {
            bool isValid = true;
            int qty = 0;
            if (itemField.Texts == null || itemField.Texts == "") isValid = false;
            if (qtyField.Texts == null || qtyField.Texts == "" || !Utils.TryConvertToInt(qtyField.Texts, out qty)) isValid = false;
            if (reasonField.Texts == null || reasonField.Texts == "") isValid = false;
            if (movTypeSelect.SelectedIndex < 0) isValid = false; // Ensure a movement type is selected

            if (!isValid)
            {
                MessageBox.Show("Please Check the Fields again!");
                return isValid;
            }

            Item item = Item.getItemBySKU(itemField.Texts, this.conn);
            if (item == null)
            {
                MessageBox.Show("Item with SKU not found!");
                isValid = false;
                return isValid;
            }

            // Get selected status
            StkMovType movType = (StkMovType)movTypeSelect.SelectedItem;


            this.stockMovement = new StockMovement(item.ItemId, movType, qty, reasonField.Texts, user.UserId);
            return isValid;

        }

        private void ClearForm()
        {
            this.stockMovement = null;
            itemField.ClearField();
            movTypeSelect.SelectedIndex = -1; // Reset to no selection
            qtyField.ClearField();
            reasonField.ClearField();
        }

        private void AddStockMovement_Load(object sender, EventArgs e)
        {

        }

        private void movTypeSelect_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
