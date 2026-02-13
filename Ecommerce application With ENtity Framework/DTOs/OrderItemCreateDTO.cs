using System.ComponentModel.DataAnnotations;
namespace ECommerceAPI.DTOs
{
    public class OrderItemCreateDTO
    {
        //This DTO is used within OrderCreateDTO,
        //representing product ID and quantity information required to create an Order Item.

        [Required]
        public int ProductId { get; set; }

        [Required]
        public int Quantity { get; set; }
    }
}