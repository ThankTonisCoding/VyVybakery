using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VyVyStore.Models
{
    public class Product
    {
        [Key]
        public int ProductID { get; set; }
        
        public int CategoryID { get; set; }
        
        [Required]
        [MaxLength(150)]
        public string ProductName { get; set; }
        
        public string Description { get; set; }
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }
        
        public int StockQuantity { get; set; } = 0;
        
        [MaxLength(255)]
        public string ImageUrl { get; set; }
        
        public bool IsActive { get; set; } = true;

        [ForeignKey("CategoryID")]
        public Category Category { get; set; }
    }
}
