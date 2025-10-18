using System.ComponentModel.DataAnnotations;

namespace OrderManagementSystem.Models
{
    public class CustomerAddress
    {
        [Key]
        public int AddressId { get; set; }
        
        [Required]
        public int CustomerId { get; set; }
        
        [Required]
        [StringLength(50)]
        public string Country { get; set; } = string.Empty;
        
        [Required]
        [StringLength(50)]
        public string City { get; set; } = string.Empty;
        
        [Required]
        [StringLength(50)]
        public string Town { get; set; } = string.Empty;
        
        [Required]
        [StringLength(200)]
        public string Address { get; set; } = string.Empty;
        
        [StringLength(10)]
        public string PostalCode { get; set; } = string.Empty;
        
        [Required]
        [StringLength(20)]
        public string AddressType { get; set; } = string.Empty; // Invoice veya Delivery
        
        public bool IsActive { get; set; } = true;

        // Navigation properties
        public Customer Customer { get; set; } = null!;
    }
}
