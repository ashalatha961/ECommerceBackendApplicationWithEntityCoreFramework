using ECommerceAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerceAPI.Data
{
    //DbContext class for the E-Commerce application, managing entity configurations and data seeding.
    //It includes DbSet properties for each entity and seeds initial data for
    //Membership Tiers, Customers, Addresses, Categories, Products, Orders, Order Items, and Tracking Details.
    public class ECommerceDBContext : DbContext
    {
        // The base(options) call passes the options to the base DbContext class constructor.
        public ECommerceDBContext(DbContextOptions<ECommerceDBContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Seed Membership Tiers
            modelBuilder.Entity<MembershipTier>().HasData(
                new MembershipTier { Id = 1, TierName = "Gold", DiscountPercentage = 20.0m },
                new MembershipTier { Id = 2, TierName = "Silver", DiscountPercentage = 15.0m },
                new MembershipTier { Id = 3, TierName = "Bronze", DiscountPercentage = 10.0m },
                new MembershipTier { Id = 4, TierName = "Standard", DiscountPercentage = 0.0m }
            );

            // Seed Customer Data
            modelBuilder.Entity<Customer>().HasData(
                new Customer
                {
                    Id = 1,
                    FirstName = "Asha",
                    LastName = "Katnaganti",
                    Email = "ashakatnaganti@example.com",
                    PhoneNumber = "9999999999",
                    DateOfBirth = new DateTime(1990, 5, 20),
                    IsActive = true,
                    MembershipTierId = 1 // Gold Member
                },
                new Customer
                {
                    Id = 2,
                    FirstName = "Asha2",
                    LastName = "Katnaganti2",
                    Email = "ashakatnaganti2@example.com",
                    PhoneNumber = "8888888888",
                    DateOfBirth = new DateTime(1995, 8, 02),
                    IsActive = true,
                    MembershipTierId = 2 // Silver Member
                },
                new Customer
                {
                    Id = 3,
                    FirstName = "Asha3",
                    LastName = "Katnaganti3",
                    Email = "ashakatnaganti3@example.com",
                    PhoneNumber = "7777777777",
                    DateOfBirth = new DateTime(1992, 9, 28),
                    IsActive = true,
                    MembershipTierId = 3 // Bronze Member
                },
                new Customer
                {
                    Id = 4,
                    FirstName = "Asha4",
                    LastName = "Katnaganti4",
                    Email = "ashakatnaganti4@example.com",
                    PhoneNumber = "6666666666",
                    DateOfBirth = new DateTime(1993, 7, 28),
                    IsActive = true,
                    MembershipTierId = 4 // Standard Member
                }
            );

            // Seed Address Data
            modelBuilder.Entity<Address>().HasData(
                new Address { Id = 1, Street = "7601 Knox Ave", City = "Minneapolis", ZipCode = "55435", CustomerId = 1 },
                new Address { Id = 2, Street = "7621 Main St", City = "Richfield", ZipCode = "55423", CustomerId = 2 },
                new Address { Id = 3, Street = "7300 Gallagher Dr", City = "Edina", ZipCode = "55435", CustomerId = 3 },
                new Address { Id = 4, Street = "7621 Hennepen Ave", City = "Edinborough", ZipCode = "55423", CustomerId = 4 }
            );

            // Seed Category Data
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Electronics", Description = "Electronic Products Description" },
                new Category { Id = 2, Name = "Accessories", Description = "Accessories Products Description" }
            );

            // Seed Product Data
            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Laptop", Price = 1500m, Description = "High-performance laptop", SKU = "LPT-100", StockQuantity = 50, CategoryId = 1, DiscountPercentage = 10 },
                new Product { Id = 2, Name = "Headset", Price = 500m, Description = "Wireless Headset", SKU = "HSE-200", StockQuantity = 200, CategoryId = 1, DiscountPercentage = 5 },
                new Product { Id = 3, Name = "Keyboard", Price = 50m, Description = "Mechanical keyboard", SKU = "KBD-300", StockQuantity = 150, CategoryId = 1, DiscountPercentage = 15 },
                new Product { Id = 4, Name = "Mobile", Price = 1300m, Description = "iPhone 17 pro", SKU = "MOB-123", StockQuantity = 100, CategoryId = 1, DiscountPercentage = 0 },
                new Product { Id = 5, Name = "Tablet", Price = 900m, Description = "Samsung Tab Active5", SKU = "TAB-123", StockQuantity = 300, CategoryId = 1, DiscountPercentage = 0 },
                new Product { Id = 6, Name = "Air Condition", Price = 6999m, Description = "LG air conditioner", SKU = "AIR-123", StockQuantity = 400, CategoryId = 2, DiscountPercentage = 0 }
            );

            // Seed Order Data
            modelBuilder.Entity<Order>().HasData(
                new Order
                {
                    Id = 1,
                    OrderDate = new DateTime(2025, 08, 02),
                    CustomerId = 1,
                    ShippingAddressId = 1,
                    Status = "Processing",
                    Amount = 1399.99m,  // Total amount before applying membership discount
                    OrderDiscount = 199.19m, // Membership discount based on Gold membership (15%)
                    DeliveryCharge = 0m, // Delivery charge waived
                    TotalAmount = 1200.80m // Final total after all discounts
                },
                new Order
                {
                    Id = 2,
                    OrderDate = new DateTime(2025, 09, 20),
                    CustomerId = 1,
                    ShippingAddressId = 1,
                    Status = "Processing",
                    Amount = 1900m, // Total amount before discounts and charges
                    OrderDiscount = 199m, // 15% Gold membership discount
                    DeliveryCharge = 50.0m, // Delivery charge applied
                    TotalAmount = 1900m - 199m + 50.0m, // Total after discount and delivery charge
                }
            );

            // Seed OrderItem Data
            modelBuilder.Entity<OrderItem>().HasData(
                new OrderItem
                {
                    Id = 1,
                    OrderId = 1,
                    ProductId = 1,
                    Quantity = 1,
                    ProductPrice = 1500m, //Actual Product Price
                    Discount = 150m, // Product-level discount for Laptop (10%)
                    TotalPrice = 1350m // Price after product discount
                },
                new OrderItem
                {
                    Id = 2,
                    OrderId = 1,
                    ProductId = 2,
                    Quantity = 2,
                    ProductPrice = 500m, //Actual Product Price
                    Discount = 50m, // Product-level discount for 2 headsets (5% each, total 50)
                    TotalPrice = 450m // Price after product discount
                },
                new OrderItem
                {
                    Id = 3,
                    OrderId = 2,
                    ProductId = 2,
                    Quantity = 10,
                    ProductPrice = 50m, //Actual Product Price
                    Discount = 25m, // Product-level discount (5% each, total 25 )
                    TotalPrice = (50m * 10) - 25m // Total price after discount
                }
            );

            // Seed ShippingDetail Data
            modelBuilder.Entity<TrackingDetail>().HasData(
                new TrackingDetail { Id = 1, OrderId = 1, Carrier = "FedEx", EstimatedDeliveryDate = new DateTime(2025, 08, 15), TrackingNumber = "123456789" },
                new TrackingDetail { Id = 2, OrderId = 2, Carrier = "ups", EstimatedDeliveryDate = new DateTime(1988, 09, 25), TrackingNumber = "987654321" }
            );
        }

        //These properties represent collections of entities that EF Core tracks.DbSet properties for each of your entity classes.
        //They correspond to tables in the database, and each entity type (like Student and Branch) maps to a DbSet.
        public DbSet<MembershipTier> MembershipTiers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Address> Addresses { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<TrackingDetail> TrackingDetails { get; set; }
    }
}

//The database context file represents the connection to the database and defines the DbSets for each model,
//such as Customers, Products, and Orders. This file configures relationships, including seeding initial data for
//Membership Tier, Customer, Address, Category, Product, Order, and Tracking Detail.
//The OnModelCreating method sets up initial data.