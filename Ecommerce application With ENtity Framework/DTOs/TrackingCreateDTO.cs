using System.ComponentModel.DataAnnotations;
namespace ECommerceAPI.DTOs
{
    public class TrackingCreateDTO
    {
        //This DTO is used when creating tracking information for an order,
        //which is required to update an order’s tracking details.

        [Required]
        public int OrderId { get; set; }
        [Required]
        public string? Carrier { get; set; }
        [Required]
        public DateTime EstimatedDeliveryDate { get; set; }
        [Required]
        public string? TrackingNumber { get; set; }
    }
}