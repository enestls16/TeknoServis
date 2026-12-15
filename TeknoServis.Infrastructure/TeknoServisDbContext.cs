
using Microsoft.EntityFrameworkCore;
using TeknoServis.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;


namespace TeknoServis.Infrastructure.Data
{
    public class TeknoServisDbContext : IdentityDbContext<ApplicationUser>
    {
        public TeknoServisDbContext(DbContextOptions<TeknoServisDbContext> options)
            : base(options)
        {
        }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Device> Devices { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<ServiceRequest> ServiceRequests { get; set; }
        public DbSet<ServiceTransaction> ServiceTransactions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Customer>()
    .HasOne(c => c.ApplicationUser)
    .WithOne()
    .HasForeignKey<Customer>(c => c.ApplicationUserId)
    .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Device>()
      .HasOne(d => d.Customer)
      .WithMany(c => c.Devices)
      .HasForeignKey(d => d.CustomerId)
      .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ServiceRequest>()
    .HasOne(sr => sr.Customer)
    .WithMany(c => c.ServiceRequests)
    .HasForeignKey(sr => sr.CustomerId)
    .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ServiceRequest>()
                .HasOne(sr => sr.Device)
                .WithMany()
                .HasForeignKey(sr => sr.DeviceId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ServiceTransaction>()
                .HasOne(st => st.ServiceRequest)
                .WithMany()
                .HasForeignKey(st => st.ServiceRequestId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Service>()
    .Property(s => s.Price)
    .HasPrecision(18, 2);

            modelBuilder.Entity<ServiceRequest>()
                .Property(s => s.TotalPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<ServiceTransaction>()
                .Property(s => s.Price)
                .HasPrecision(18, 2);

            modelBuilder.Entity<ServiceRequest>()
    .Property(sr => sr.TrackingNumber)
    .HasMaxLength(30)
    .IsRequired();

            modelBuilder.Entity<ServiceRequest>()
                .HasIndex(sr => sr.TrackingNumber)
                .IsUnique();
        }


    }
}
