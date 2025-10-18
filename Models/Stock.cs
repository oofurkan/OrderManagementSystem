using System.ComponentModel.DataAnnotations;

namespace OrderManagementSystem.Models
{
    public class Stock
    {
        public int StockId { get; set; }
        
        [Required]
        [StringLength(100)]
        public string StockName { get; set; } = string.Empty;
        
        [Required]
        [StringLength(50)]
        public string Barcode { get; set; } = string.Empty;
        
        [Required]
        [StringLength(20)]
        public string Unit { get; set; } = string.Empty;
        
        [Required]
        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }
        
        [Required]
        [Range(0, 100)]
        public decimal Tax { get; set; }
        
        public bool IsActive { get; set; } = true;

        // Navigation properties
        public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    }
}
