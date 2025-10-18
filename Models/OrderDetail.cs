using System.ComponentModel.DataAnnotations;

namespace OrderManagementSystem.Models
{
    public class OrderDetail
    {
        public int OrderDetailId { get; set; }
        
        public int OrderId { get; set; }
        
        public int StockId { get; set; }
        
        [Required]
        [Range(1, int.MaxValue)]
        public int Amount { get; set; }
        
        [Required]
        [Range(0, double.MaxValue)]
        public decimal UnitPrice { get; set; }
        
        [Required]
        [Range(0, 100)]
        public decimal Tax { get; set; }
        
        [Required]
        [Range(0, double.MaxValue)]
        public decimal Total { get; set; }
        
        public bool IsActive { get; set; } = true;

        // Navigation properties
        public Order Order { get; set; } = null!;
        public Stock Stock { get; set; } = null!;
    }
}
