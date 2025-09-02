using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace inventroy_system.models
{
    public class StockMovement
    {
        public StockMovement()
        {
        }

        public int StockMovementId { get; set; }

        public int ItemId { get; set; }

        public StkMovType MovementType { get; set; }

        public int Qty { get; set; }

        public string Reason { get; set; }

        public int userId { get; set; }

        public StockMovement(int itemId, StkMovType movementType, int qty, string reason, int userId)
        {
            ItemId = itemId;
            MovementType = movementType;
            Qty = qty;
            Reason = reason;
            this.userId = userId;
        }
    }
}
