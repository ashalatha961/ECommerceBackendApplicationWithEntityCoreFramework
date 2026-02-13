using System.ComponentModel.DataAnnotations;
namespace ECommerceAPI.DTOs
{
    public class OrderCreateDTO
    {
        //DTO for creating a new order, capturing essential details without exposing internal model structure

        [Required]
        public int CustomerId { get; set; }
        [Required]
        public int ShippingAddressId { get; set; }
        [Required]
        public List<OrderItemCreateDTO>? Items { get; set; }
    }
}