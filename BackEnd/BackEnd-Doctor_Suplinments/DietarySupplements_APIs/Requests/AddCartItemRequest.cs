namespace DRSupplements_API.Requests
{
    public class AddCartItemRequest
    {
        public int CartId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }

}
