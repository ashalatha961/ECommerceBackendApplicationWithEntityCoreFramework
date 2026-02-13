using System.ComponentModel.DataAnnotations;
namespace ECommerceAPI.DTOs
{
    public class AddressDTO
    {
        //represents minimal representation of an address model showing only essential fields for data transfer

        [Required, MaxLength(200)]
        public string? Street { get; set; }

        [Required, MaxLength(100)]
        public string? City { get; set; }

        [Required, MaxLength(10)]
        public string? ZipCode { get; set; }
    }
}