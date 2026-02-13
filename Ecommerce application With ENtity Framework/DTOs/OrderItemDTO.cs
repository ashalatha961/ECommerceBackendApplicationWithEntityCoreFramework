namespace ECommerceAPI.DTOs
{
    public class OrderItemDTO
    {
        //Represents individual items within an order for data transfer

        public string? ProductName { get; set; }
        public decimal ProductPrice { get; set; }
        public int Quantity { get; set; }
        public decimal Discount { get; set; }
        public decimal TotalPrice { get; set; }
    }
}