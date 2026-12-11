using ComputerServiceNetwork.dataModel;
using Microsoft.EntityFrameworkCore;

namespace ComputerServiceNetwork.DAL
{
    public class ServiceNetworkDbContext : DbContext
    {
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Client> Clients { get; set; } = null!;
        public DbSet<Technician> Technicians { get; set; } = null!;
        public DbSet<Device> Devices { get; set; } = null!;
        public DbSet<Order> Orders { get; set; } = null!;
        public DbSet<ServiceCenter> ServiceCenters { get; set; } = null!;
        public DbSet<SparePart> SpareParts { get; set; } = null!;

        public ServiceNetworkDbContext()
        {
        }

        public ServiceNetworkDbContext(DbContextOptions<ServiceNetworkDbContext> options)
            : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    @"Server=(localdb)\mssqllocaldb;Database=ComputerServiceNetworkDb;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Order>()
                .Property(o => o.LaborCost)
                .HasPrecision(18, 2);

            modelBuilder.Entity<SparePart>()
                .Property(p => p.Price)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.Client)
                .WithMany(c => c.OrdersHistory)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.Technician)
                .WithMany(t => t.AssignedOrders)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}