namespace ECommerceAPI.DTOs
{
    public class TrackingDetailDTO
    {
        //this DTO represents tracking information for an order without exposing internal model details
        public string? Carrier { get; set; }
        public DateTime EstimatedDeliveryDate { get; set; }
        public string? TrackingNumber { get; set; }
    }
}