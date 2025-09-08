using System.ComponentModel.DataAnnotations;

namespace Hr.TestProject.Eshop.Models
{
    public class PaymentMethod
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
        
        public bool RequiresPrepayment { get; set; }
        
        // Navigation property
        public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
