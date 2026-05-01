namespace DRSupplements_API.Requests
{
    public class UpdateOrderRequest
    {
        public int OrderID { get; set; }
        public int ProductID { get; set; }
        public int Quantity { get; set; }
    }
}
