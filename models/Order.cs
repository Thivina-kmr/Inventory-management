namespace inventroy_system.models
{
    internal class Order
    {
        public Order()
        {
        }

        public int OrderId { get; set; }

        public int ItemId { get; set; }

        public int SupplierId { get; set; }

        public int Qty { get; set; }

        public int UserId { get; set; }

        public DateTime OrderDate { get; set; }

        public OrderStatus Status { get; set; }

        public Order(int itemId, int supplierId, int qty, int userId)
        {
            ItemId = itemId;
            SupplierId = supplierId;
            Qty = qty;
            UserId = userId;
            OrderDate = DateTime.Now;
            Status = OrderStatus.PENDING;
        }
    }
}
