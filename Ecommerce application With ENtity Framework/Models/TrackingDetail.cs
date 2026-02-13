using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
namespace ECommerceAPI.Models
{
    public class TrackingDetail
    {
        // This entity stores tracking information for shipped orders.
        // It is linked to the Order entity via a one-to-one relationship to tracthe shipment status.
        public int Id { get; set; } //Primary Key
        public int OrderId { get; set; } //Foreign Key
        [ForeignKey("OrderId")]
        public Order Order { get; set; }
        [Required]
        public string Carrier { get; set; }
        public DateTime EstimatedDeliveryDate { get; set; }
        [MaxLength(500)]
        public string TrackingNumber { get; set; }
    }
}