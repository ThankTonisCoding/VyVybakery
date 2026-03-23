using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VyVyStore.Models
{
    public class Order
    {
        [Key]
        public int OrderID { get; set; }
        
        public int UserID { get; set; }
        
        public DateTime OrderDate { get; set; } = DateTime.Now;
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }
        
        [Required]
        [MaxLength(255)]
        public string ShippingAddress { get; set; }
        
        [Required]
        [MaxLength(50)]
        public string PaymentMethod { get; set; }
        
        [MaxLength(50)]
        public string OrderStatus { get; set; } = "Pending";

        [ForeignKey("UserID")]
        public User User { get; set; }
        
        public ICollection<OrderDetail> OrderDetails { get; set; }
    }
}
