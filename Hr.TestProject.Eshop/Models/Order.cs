using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hr.TestProject.Eshop.Models
{
    public class Order
    {
        public int Id { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [Required]
        public int PaymentMethodId { get; set; }

        [Required]
        public int DeliveryMethodId { get; set; }

        [Required]
        public int OrderStatusId { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.UtcNow;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        [StringLength(200)]
        public string ShippingAddress { get; set; } = string.Empty;

        [Required]
        public PaymentStatus PaymentStatus { get; set; }

        // Navigation properties
        public virtual Customer Customer { get; set; } = null!;
        public virtual PaymentMethod PaymentMethod { get; set; } = null!;
        public virtual DeliveryMethod DeliveryMethod { get; set; } = null!;
        public virtual OrderStatus OrderStatus { get; set; } = null!;
        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }

    public enum PaymentStatus
    {
        NotRequired = 0,
        Paid = 1,
        NotPaid = 2,
    }
}
