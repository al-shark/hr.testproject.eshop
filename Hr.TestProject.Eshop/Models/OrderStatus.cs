using System.ComponentModel.DataAnnotations;

namespace Hr.TestProject.Eshop.Models
{
    public class OrderStatus
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;
        
        public bool IsCancelled { get; set; }
        
        // Navigation property
        public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
