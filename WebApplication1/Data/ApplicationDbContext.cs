using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Pharmacist> Pharmacists { get; set; }
        public DbSet<Medicine> Medicines { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartDetails> CartDetails { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetails> OrderDetails { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<SupportTicket> SupportTickets { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // USER
            modelBuilder.Entity<User>()
                .HasIndex(u => u.email)
                .IsUnique();

            // PHARMACIST
            modelBuilder.Entity<Pharmacist>()
                .HasIndex(p => p.email)
                .IsUnique();

            // CART → USER (One User can have many Carts)
            modelBuilder.Entity<Cart>()
                .HasOne(c => c.User)
                .WithMany()
                .HasForeignKey(c => c.customerId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CartDetails>()
                .HasNoKey();
            // CART DETAILS → CART
            modelBuilder.Entity<CartDetails>()
                .HasOne(cd => cd.Cart)
                .WithMany()
                .HasForeignKey(cd => cd.CartId)
                .OnDelete(DeleteBehavior.Cascade);

            // CART DETAILS → MEDICINE
            modelBuilder.Entity<CartDetails>()
                .HasOne(cd => cd.medicine)
                .WithMany()
                .HasForeignKey(cd => cd.MedicineId)
                .OnDelete(DeleteBehavior.Restrict);

            // ORDER → USER3
            modelBuilder.Entity<Order>()
                .HasOne(o => o.User)
                .WithMany()
                .HasForeignKey(o => o.customerId)
                .OnDelete(DeleteBehavior.Restrict);

            // ORDER → PHARMACIST
            modelBuilder.Entity<Order>()
                .HasOne(o => o.pharmacist)
                .WithMany()
                .HasForeignKey(o => o.phId)
                .OnDelete(DeleteBehavior.Restrict);

            // PAYMENT → USER
            modelBuilder.Entity<Payment>()
                .HasOne(p => p.User)
                .WithMany()
                .HasForeignKey(p => p.customerId)
                .OnDelete(DeleteBehavior.Cascade);

            // SUPPORT TICKET → USER
            modelBuilder.Entity<SupportTicket>()
                .HasOne(st => st.User)
                .WithMany()
                .HasForeignKey(st => st.customerId)
                .OnDelete(DeleteBehavior.Cascade);

            // SUPPORT TICKET → PHARMACIST (Optional)
            modelBuilder.Entity<SupportTicket>()
                .HasOne(st => st.pharmacist)
                .WithMany()
                .HasForeignKey(st => st.phId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<OrderDetails>().HasNoKey();

        }
    }
}