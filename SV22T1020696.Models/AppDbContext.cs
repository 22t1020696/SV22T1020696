using Microsoft.EntityFrameworkCore;
using SV22T1020696.Models.Catalog;
using SV22T1020696.Models.Partner;
using SV22T1020696.Models.Sales;
using SV22T1020696.Models.HR;

namespace SV22T1020696.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<ProductAttribute> ProductAttributes { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Shipper> Shippers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Employee> Employees { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ProductAttribute>(entity =>
            {
                entity.HasKey(e => e.ProductAttributeID);
            });

            modelBuilder.Entity<OrderDetail>(entity =>
            {
                entity.HasKey(od => od.OrderDetailID);
            });

            modelBuilder.Entity<Employee>(entity =>
            {
                entity.HasKey(e => e.EmployeeID);

                // Map FirstName và LastName từ DB
                entity.Property(e => e.FirstName).HasColumnName("FirstName");
                entity.Property(e => e.LastName).HasColumnName("LastName");

                // FullName chỉ dùng trong code, không map vào DB
                entity.Ignore(e => e.FullName);
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}