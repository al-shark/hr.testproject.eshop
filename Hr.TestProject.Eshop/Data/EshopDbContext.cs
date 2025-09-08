using Hr.TestProject.Eshop.Models;
using Microsoft.EntityFrameworkCore;

namespace Hr.TestProject.Eshop.Data
{
    public class EshopDbContext : DbContext
    {
        public EshopDbContext(DbContextOptions<EshopDbContext> options) : base(options) {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<PaymentMethod> PaymentMethods { get; set; }
        public DbSet<DeliveryMethod> DeliveryMethods { get; set; }
        public DbSet<OrderStatus> OrderStatuses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder) {
            base.OnModelCreating(modelBuilder);

            // Configure relationships
            modelBuilder.Entity<Order>()
                .HasOne(o => o.Customer)
                .WithMany(c => c.Orders)
                .HasForeignKey(o => o.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.PaymentMethod)
                .WithMany(pm => pm.Orders)
                .HasForeignKey(o => o.PaymentMethodId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.DeliveryMethod)
                .WithMany(dm => dm.Orders)
                .HasForeignKey(o => o.DeliveryMethodId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.OrderStatus)
                .WithMany(os => os.Orders)
                .HasForeignKey(o => o.OrderStatusId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Product)
                .WithMany()
                .HasForeignKey(oi => oi.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // Seed sample data
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder) {
            // Fixed date for consistent seed data across multiple runs
            var currentDate = new DateTime(2025, 9, 8); // Fixed current date
            var baseDate = currentDate.AddDays(-30); // Start 30 days ago
            
            // Seed PaymentMethods
            modelBuilder.Entity<PaymentMethod>().HasData(
                new PaymentMethod {
                    Id = 1,
                    Name = "Credit Card",
                    RequiresPrepayment = true
                },
                new PaymentMethod {
                    Id = 2,
                    Name = "Cash on Delivery",
                    RequiresPrepayment = false
                },
                new PaymentMethod {
                    Id = 3,
                    Name = "Bank Transfer",
                    RequiresPrepayment = true
                },
                new PaymentMethod {
                    Id = 4,
                    Name = "PayPal",
                    RequiresPrepayment = true
                }
            );

            // Seed DeliveryMethods
            modelBuilder.Entity<DeliveryMethod>().HasData(
                new DeliveryMethod {
                    Id = 1,
                    Name = "Standard Delivery (3-5 days)",
                    Price = 5.99m
                },
                new DeliveryMethod {
                    Id = 2,
                    Name = "Express Delivery (1-2 days)",
                    Price = 12.99m
                }
            );

            // Seed OrderStatuses
            modelBuilder.Entity<OrderStatus>().HasData(
                new OrderStatus {
                    Id = 1,
                    Name = "New",
                    IsCancelled = false
                },
                new OrderStatus {
                    Id = 2,
                    Name = "Confirmed",
                    IsCancelled = false
                },
                new OrderStatus {
                    Id = 3,
                    Name = "Completed",
                    IsCancelled = false
                },
                new OrderStatus {
                    Id = 4,
                    Name = "Cancelled",
                    IsCancelled = true
                }
            );

            // Seed Products
            modelBuilder.Entity<Product>().HasData(
                new Product {
                    Id = 1,
                    Name = "Laptop",
                    Description = "High-performance laptop for work and gaming",
                    Price = 999.99m,
                    StockQuantity = 50,
                    Category = "Electronics",
                    CreatedAt = currentDate.AddDays(-15), // Created 15 days ago
                    IsActive = true
                },
                new Product {
                    Id = 2,
                    Name = "Smartphone",
                    Description = "Latest model smartphone with advanced features",
                    Price = 699.99m,
                    StockQuantity = 100,
                    Category = "Electronics",
                    CreatedAt = currentDate.AddDays(-15), // Created 15 days ago
                    IsActive = true
                },
                new Product {
                    Id = 3,
                    Name = "Coffee Mug",
                    Description = "Ceramic coffee mug with elegant design",
                    Price = 15.99m,
                    StockQuantity = 200,
                    Category = "Home & Kitchen",
                    CreatedAt = currentDate.AddDays(-15), // Created 15 days ago
                    IsActive = true
                }
            );

            // Seed Customers
            modelBuilder.Entity<Customer>().HasData(
                new Customer {
                    Id = 1,
                    FirstName = "John",
                    LastName = "Doe",
                    Email = "john.doe@email.com",
                    PhoneNumber = "123-456-7890",
                    Address = "123 Main St, City, State",
                    CreatedAt = currentDate.AddDays(-20), // Created 20 days ago
                    IsActive = true
                },
                new Customer {
                    Id = 2,
                    FirstName = "Jane",
                    LastName = "Smith",
                    Email = "jane.smith@email.com",
                    PhoneNumber = "098-765-4321",
                    Address = "456 Oak Ave, City, State",
                    CreatedAt = currentDate.AddDays(-20), // Created 20 days ago
                    IsActive = true
                }
            );

            // Seed Orders - 26 testing orders with different combinations
            // Payment Status Logic:
            // - PaymentMethod 1 (Credit Card): RequiresPrepayment = true -> Paid/NotPaid
            // - PaymentMethod 2 (Cash on Delivery): RequiresPrepayment = false -> NotRequired  
            // - PaymentMethod 3 (Bank Transfer): RequiresPrepayment = true -> Paid/NotPaid
            // - PaymentMethod 4 (PayPal): RequiresPrepayment = true -> Paid/NotPaid
            modelBuilder.Entity<Order>().HasData(
                new Order {
                    Id = 1,
                    CustomerId = 1,
                    PaymentMethodId = 1, // Credit Card
                    DeliveryMethodId = 1, // Standard Delivery
                    OrderStatusId = 3, // Completed
                    OrderDate = baseDate.AddDays(1),
                    TotalAmount = 999.99m,
                    ShippingAddress = "123 Main St, City, State",
                    PaymentStatus = PaymentStatus.Paid
                },
                new Order {
                    Id = 2,
                    CustomerId = 2,
                    PaymentMethodId = 2, // Cash on Delivery
                    DeliveryMethodId = 2, // Express Delivery
                    OrderStatusId = 2, // Confirmed
                    OrderDate = baseDate.AddDays(2),
                    TotalAmount = 715.98m,
                    ShippingAddress = "456 Oak Ave, City, State",
                    PaymentStatus = PaymentStatus.NotRequired
                },
                new Order {
                    Id = 3,
                    CustomerId = 1,
                    PaymentMethodId = 3, // Bank Transfer
                    DeliveryMethodId = 1, // Standard Delivery
                    OrderStatusId = 1, // New
                    OrderDate = baseDate.AddDays(3),
                    TotalAmount = 47.97m,
                    ShippingAddress = "123 Main St, City, State",
                    PaymentStatus = PaymentStatus.NotPaid
                },
                new Order {
                    Id = 4,
                    CustomerId = 2,
                    PaymentMethodId = 4, // PayPal
                    DeliveryMethodId = 2, // Express Delivery
                    OrderStatusId = 2, // Confirmed
                    OrderDate = baseDate.AddDays(4),
                    TotalAmount = 1715.97m,
                    ShippingAddress = "456 Oak Ave, City, State",
                    PaymentStatus = PaymentStatus.Paid
                },
                new Order {
                    Id = 5,
                    CustomerId = 1,
                    PaymentMethodId = 1, // Credit Card
                    DeliveryMethodId = 1, // Standard Delivery
                    OrderStatusId = 4, // Cancelled
                    OrderDate = baseDate.AddDays(5),
                    TotalAmount = 31.98m,
                    ShippingAddress = "123 Main St, City, State",
                    PaymentStatus = PaymentStatus.NotPaid
                },
                new Order {
                    Id = 6,
                    CustomerId = 2,
                    PaymentMethodId = 2, // Cash on Delivery
                    DeliveryMethodId = 2, // Express Delivery
                    OrderStatusId = 3, // Completed
                    OrderDate = baseDate.AddDays(6),
                    TotalAmount = 999.99m,
                    ShippingAddress = "456 Oak Ave, City, State",
                    PaymentStatus = PaymentStatus.NotRequired
                },
                new Order {
                    Id = 7,
                    CustomerId = 1,
                    PaymentMethodId = 3, // Bank Transfer
                    DeliveryMethodId = 1, // Standard Delivery
                    OrderStatusId = 4, // Cancelled
                    OrderDate = baseDate.AddDays(7),
                    TotalAmount = 699.99m,
                    ShippingAddress = "123 Main St, City, State",
                    PaymentStatus = PaymentStatus.Paid
                },
                new Order {
                    Id = 8,
                    CustomerId = 2,
                    PaymentMethodId = 4, // PayPal
                    DeliveryMethodId = 2, // Express Delivery
                    OrderStatusId = 1, // New
                    OrderDate = baseDate.AddDays(8),
                    TotalAmount = 15.99m,
                    ShippingAddress = "456 Oak Ave, City, State",
                    PaymentStatus = PaymentStatus.NotPaid
                },
                new Order {
                    Id = 9,
                    CustomerId = 1,
                    PaymentMethodId = 1, // Credit Card
                    DeliveryMethodId = 1, // Standard Delivery
                    OrderStatusId = 2, // Confirmed
                    OrderDate = baseDate.AddDays(9),
                    TotalAmount = 1699.98m,
                    ShippingAddress = "123 Main St, City, State",
                    PaymentStatus = PaymentStatus.Paid
                },
                new Order {
                    Id = 10,
                    CustomerId = 2,
                    PaymentMethodId = 2, // Cash on Delivery
                    DeliveryMethodId = 2, // Express Delivery
                    OrderStatusId = 1, // New
                    OrderDate = baseDate.AddDays(10),
                    TotalAmount = 1015.98m,
                    ShippingAddress = "456 Oak Ave, City, State",
                    PaymentStatus = PaymentStatus.NotRequired
                },
                new Order {
                    Id = 11,
                    CustomerId = 1,
                    PaymentMethodId = 3, // Bank Transfer
                    DeliveryMethodId = 1, // Standard Delivery
                    OrderStatusId = 2, // Confirmed
                    OrderDate = baseDate.AddDays(11),
                    TotalAmount = 63.96m,
                    ShippingAddress = "123 Main St, City, State",
                    PaymentStatus = PaymentStatus.NotPaid
                },
                new Order {
                    Id = 12,
                    CustomerId = 2,
                    PaymentMethodId = 4, // PayPal
                    DeliveryMethodId = 2, // Express Delivery
                    OrderStatusId = 3, // Completed
                    OrderDate = baseDate.AddDays(12),
                    TotalAmount = 731.97m,
                    ShippingAddress = "456 Oak Ave, City, State",
                    PaymentStatus = PaymentStatus.Paid
                },
                new Order {
                    Id = 13,
                    CustomerId = 1,
                    PaymentMethodId = 2, // Cash on Delivery
                    DeliveryMethodId = 1, // Standard Delivery
                    OrderStatusId = 4, // Cancelled
                    OrderDate = baseDate.AddDays(13),
                    TotalAmount = 999.99m,
                    ShippingAddress = "123 Main St, City, State",
                    PaymentStatus = PaymentStatus.NotRequired
                },
                new Order {
                    Id = 14,
                    CustomerId = 2,
                    PaymentMethodId = 1, // Credit Card
                    DeliveryMethodId = 2, // Express Delivery
                    OrderStatusId = 2, // Confirmed
                    OrderDate = baseDate.AddDays(14),
                    TotalAmount = 47.97m,
                    ShippingAddress = "456 Oak Ave, City, State",
                    PaymentStatus = PaymentStatus.Paid
                },
                new Order {
                    Id = 15,
                    CustomerId = 1,
                    PaymentMethodId = 4, // PayPal
                    DeliveryMethodId = 1, // Standard Delivery
                    OrderStatusId = 1, // New
                    OrderDate = baseDate.AddDays(15),
                    TotalAmount = 699.99m,
                    ShippingAddress = "123 Main St, City, State",
                    PaymentStatus = PaymentStatus.NotPaid
                },
                new Order {
                    Id = 16,
                    CustomerId = 2,
                    PaymentMethodId = 3, // Bank Transfer
                    DeliveryMethodId = 2, // Express Delivery
                    OrderStatusId = 4, // Cancelled
                    OrderDate = baseDate.AddDays(16),
                    TotalAmount = 1715.97m,
                    ShippingAddress = "456 Oak Ave, City, State",
                    PaymentStatus = PaymentStatus.Paid
                },
                new Order {
                    Id = 17,
                    CustomerId = 1,
                    PaymentMethodId = 1, // Credit Card
                    DeliveryMethodId = 1, // Standard Delivery
                    OrderStatusId = 1, // New
                    OrderDate = baseDate.AddDays(17),
                    TotalAmount = 79.95m,
                    ShippingAddress = "123 Main St, City, State",
                    PaymentStatus = PaymentStatus.NotPaid
                },
                new Order {
                    Id = 18,
                    CustomerId = 2,
                    PaymentMethodId = 2, // Cash on Delivery
                    DeliveryMethodId = 2, // Express Delivery
                    OrderStatusId = 3, // Completed
                    OrderDate = baseDate.AddDays(18),
                    TotalAmount = 1031.97m,
                    ShippingAddress = "456 Oak Ave, City, State",
                    PaymentStatus = PaymentStatus.NotRequired
                },
                new Order {
                    Id = 19,
                    CustomerId = 1,
                    PaymentMethodId = 4, // PayPal
                    DeliveryMethodId = 1, // Standard Delivery
                    OrderStatusId = 2, // Confirmed
                    OrderDate = baseDate.AddDays(19),
                    TotalAmount = 15.99m,
                    ShippingAddress = "123 Main St, City, State",
                    PaymentStatus = PaymentStatus.Paid
                },
                new Order {
                    Id = 20,
                    CustomerId = 2,
                    PaymentMethodId = 3, // Bank Transfer
                    DeliveryMethodId = 2, // Express Delivery
                    OrderStatusId = 2, // Confirmed
                    OrderDate = baseDate.AddDays(20),
                    TotalAmount = 1399.98m,
                    ShippingAddress = "456 Oak Ave, City, State",
                    PaymentStatus = PaymentStatus.NotPaid
                },
                // Recent orders from last 3 days using fixed dates
                new Order {
                    Id = 21,
                    CustomerId = 1,
                    PaymentMethodId = 1, // Credit Card
                    DeliveryMethodId = 1, // Standard Delivery
                    OrderStatusId = 1, // New
                    OrderDate = currentDate.AddDays(-3).AddHours(9), // 3 days ago at 9:00 AM
                    TotalAmount = 699.99m,
                    ShippingAddress = "123 Main St, City, State",
                    PaymentStatus = PaymentStatus.Paid
                },
                new Order {
                    Id = 22,
                    CustomerId = 2,
                    PaymentMethodId = 4, // PayPal
                    DeliveryMethodId = 2, // Express Delivery
                    OrderStatusId = 1, // New
                    OrderDate = currentDate.AddDays(-2).AddHours(14), // 2 days ago at 2:00 PM
                    TotalAmount = 31.98m,
                    ShippingAddress = "456 Oak Ave, City, State",
                    PaymentStatus = PaymentStatus.NotPaid
                },
                new Order {
                    Id = 23,
                    CustomerId = 1,
                    PaymentMethodId = 2, // Cash on Delivery
                    DeliveryMethodId = 1, // Standard Delivery
                    OrderStatusId = 2, // Confirmed
                    OrderDate = currentDate.AddDays(-2).AddHours(16), // 2 days ago at 4:00 PM
                    TotalAmount = 999.99m,
                    ShippingAddress = "123 Main St, City, State",
                    PaymentStatus = PaymentStatus.NotRequired
                },
                new Order {
                    Id = 24,
                    CustomerId = 2,
                    PaymentMethodId = 3, // Bank Transfer
                    DeliveryMethodId = 2, // Express Delivery
                    OrderStatusId = 1, // New
                    OrderDate = currentDate.AddDays(-1).AddHours(10), // 1 day ago at 10:00 AM
                    TotalAmount = 15.99m,
                    ShippingAddress = "456 Oak Ave, City, State",
                    PaymentStatus = PaymentStatus.Paid
                },
                new Order {
                    Id = 25,
                    CustomerId = 1,
                    PaymentMethodId = 4, // PayPal
                    DeliveryMethodId = 1, // Standard Delivery
                    OrderStatusId = 1, // New
                    OrderDate = currentDate.AddHours(-12), // Today at 12 hours ago (previous evening)
                    TotalAmount = 1715.97m,
                    ShippingAddress = "123 Main St, City, State",
                    PaymentStatus = PaymentStatus.NotPaid
                },
                new Order {
                    Id = 26,
                    CustomerId = 2,
                    PaymentMethodId = 1, // Credit Card
                    DeliveryMethodId = 2, // Express Delivery
                    OrderStatusId = 2, // Confirmed
                    OrderDate = currentDate.AddHours(-6), // Today at 6 hours ago (this morning)
                    TotalAmount = 79.95m,
                    ShippingAddress = "456 Oak Ave, City, State",
                    PaymentStatus = PaymentStatus.Paid
                }
            );

            // Seed OrderItems - Sample items for some orders
            modelBuilder.Entity<OrderItem>().HasData(
                // Order 1: Laptop
                new OrderItem {
                    Id = 1,
                    OrderId = 1,
                    ProductId = 1, // Laptop
                    Quantity = 1,
                    UnitPrice = 999.99m
                },
                // Order 2: Smartphone + Coffee Mug
                new OrderItem {
                    Id = 2,
                    OrderId = 2,
                    ProductId = 2, // Smartphone
                    Quantity = 1,
                    UnitPrice = 699.99m
                },
                new OrderItem {
                    Id = 3,
                    OrderId = 2,
                    ProductId = 3, // Coffee Mug
                    Quantity = 1,
                    UnitPrice = 15.99m
                },
                // Order 3: 3 Coffee Mugs
                new OrderItem {
                    Id = 4,
                    OrderId = 3,
                    ProductId = 3, // Coffee Mug
                    Quantity = 3,
                    UnitPrice = 15.99m
                },
                // Order 4: Laptop + Smartphone + Coffee Mug
                new OrderItem {
                    Id = 5,
                    OrderId = 4,
                    ProductId = 1, // Laptop
                    Quantity = 1,
                    UnitPrice = 999.99m
                },
                new OrderItem {
                    Id = 6,
                    OrderId = 4,
                    ProductId = 2, // Smartphone
                    Quantity = 1,
                    UnitPrice = 699.99m
                },
                new OrderItem {
                    Id = 7,
                    OrderId = 4,
                    ProductId = 3, // Coffee Mug
                    Quantity = 1,
                    UnitPrice = 15.99m
                },
                // Order 6: Laptop
                new OrderItem {
                    Id = 8,
                    OrderId = 6,
                    ProductId = 1, // Laptop
                    Quantity = 1,
                    UnitPrice = 999.99m
                },
                // Order 9: 2 Laptops
                new OrderItem {
                    Id = 9,
                    OrderId = 9,
                    ProductId = 1, // Laptop
                    Quantity = 2,
                    UnitPrice = 999.99m
                },
                // Order 10: Laptop + Coffee Mug
                new OrderItem {
                    Id = 10,
                    OrderId = 10,
                    ProductId = 1, // Laptop
                    Quantity = 1,
                    UnitPrice = 999.99m
                },
                new OrderItem {
                    Id = 11,
                    OrderId = 10,
                    ProductId = 3, // Coffee Mug
                    Quantity = 1,
                    UnitPrice = 15.99m
                },
                // Order 12: Smartphone + 2 Coffee Mugs
                new OrderItem {
                    Id = 12,
                    OrderId = 12,
                    ProductId = 2, // Smartphone
                    Quantity = 1,
                    UnitPrice = 699.99m
                },
                new OrderItem {
                    Id = 13,
                    OrderId = 12,
                    ProductId = 3, // Coffee Mug
                    Quantity = 2,
                    UnitPrice = 15.99m
                },
                // Order 20: 2 Smartphones
                new OrderItem {
                    Id = 14,
                    OrderId = 20,
                    ProductId = 2, // Smartphone
                    Quantity = 2,
                    UnitPrice = 699.99m
                },
                // Recent orders OrderItems
                // Order 21: Smartphone
                new OrderItem {
                    Id = 15,
                    OrderId = 21,
                    ProductId = 2, // Smartphone
                    Quantity = 1,
                    UnitPrice = 699.99m
                },
                // Order 22: 2 Coffee Mugs
                new OrderItem {
                    Id = 16,
                    OrderId = 22,
                    ProductId = 3, // Coffee Mug
                    Quantity = 2,
                    UnitPrice = 15.99m
                },
                // Order 23: Laptop
                new OrderItem {
                    Id = 17,
                    OrderId = 23,
                    ProductId = 1, // Laptop
                    Quantity = 1,
                    UnitPrice = 999.99m
                },
                // Order 24: Coffee Mug
                new OrderItem {
                    Id = 18,
                    OrderId = 24,
                    ProductId = 3, // Coffee Mug
                    Quantity = 1,
                    UnitPrice = 15.99m
                },
                // Order 25: Laptop + Smartphone + Coffee Mug
                new OrderItem {
                    Id = 19,
                    OrderId = 25,
                    ProductId = 1, // Laptop
                    Quantity = 1,
                    UnitPrice = 999.99m
                },
                new OrderItem {
                    Id = 20,
                    OrderId = 25,
                    ProductId = 2, // Smartphone
                    Quantity = 1,
                    UnitPrice = 699.99m
                },
                new OrderItem {
                    Id = 21,
                    OrderId = 25,
                    ProductId = 3, // Coffee Mug
                    Quantity = 1,
                    UnitPrice = 15.99m
                },
                // Order 26: 5 Coffee Mugs
                new OrderItem {
                    Id = 22,
                    OrderId = 26,
                    ProductId = 3, // Coffee Mug
                    Quantity = 5,
                    UnitPrice = 15.99m
                }
            );
        }
    }
}
