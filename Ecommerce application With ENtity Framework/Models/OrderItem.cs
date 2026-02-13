using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
namespace ECommerceAPI.Models
{
    public class OrderItem
    {
        //Represents each item within an order in the e-commerce system.
        //this is linked to both the Order and Product entities.
        public int Id { get; set; } //Primary Key
        [Required]
        public int OrderId { get; set; } //Foreign Key
        [ForeignKey("OrderId")]
        public Order? Order { get; set; }
        [Required]
        public int ProductId { get; set; } //Foreign Key
        [ForeignKey("ProductId")]
        public Product? Product { get; set; }
        [Required]
        public int Quantity { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal ProductPrice { get; set; } //Product Price
        [Column(TypeName = "decimal(18,2)")]
        public decimal Discount { get; set; } // Product Level Discount
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice { get; set; } //Product Level Total Price after Applying Discount
    }
}