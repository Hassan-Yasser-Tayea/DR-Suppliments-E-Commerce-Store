namespace DRSupplements_API.Requests { 
    public class AddOrderRequest
    {
        public int UserID { get; set; }
        public int? CouponID { get; set; }
        public int ProductID { get; set; }
        public int Quantity { get; set; }
    }
}
