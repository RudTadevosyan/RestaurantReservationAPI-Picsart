using Microsoft.EntityFrameworkCore;
using RestaurantReservation.Domain.Entities;

namespace RestaurantReservation.Infrastructure
{
    public class ReservationDbContext : DbContext 
    {
        public ReservationDbContext(DbContextOptions<ReservationDbContext> options) : base(options)
        {
        }

        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<Table> Table {  get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            
            modelBuilder.Entity<Table>()
                .HasKey(t => t.TableId);

            modelBuilder.Entity<Table>()
                .HasIndex(t => t.TableNumber)
                .IsUnique();

            modelBuilder.Entity<Reservation>(entity =>
            {
                entity.HasKey(r => r.ReservationId);

                entity.HasOne(r => r.Table)
                    .WithMany()
                    .HasForeignKey(r => r.TableId);

                entity.HasIndex(r => new { r.UserId, r.TableId, r.ReservationDate })
                    .IsUnique()
                    .HasFilter("\"Status\" = '1'"); //Must be confirmed
                    
                entity.Property(r => r.Status)
                    .HasMaxLength(20)
                    .IsRequired();

                entity.Property(r => r.CreatedAt)
                    .HasDefaultValueSql("timezone('utc', now())");
            });
            }
    }
}
