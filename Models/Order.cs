using System.ComponentModel.DataAnnotations;

namespace OrderManagementSystem.Models
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }
        
        public int CustomerId { get; set; }
        
        [Required]
        [StringLength(50)]
        public string OrderNo { get; set; } = string.Empty;
        
        public DateTime OrderDate { get; set; } = DateTime.Now;
        
        public int DeliveryAddressId { get; set; }
        
        public int InvoiceAddressId { get; set; }
        
        [Required]
        [Range(0, double.MaxValue)]
        public decimal TotalPrice { get; set; }
        
        public bool IsActive { get; set; } = true;

        // Navigation properties
        public Customer Customer { get; set; } = null!;
        public CustomerAddress DeliveryAddress { get; set; } = null!;
        public CustomerAddress InvoiceAddress { get; set; } = null!;
        public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    }
}
