
using AracBakim.Entities.Entity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AracBakim.DataAccess.Context
{
    public class AracBakimDbContext: DbContext

    {
        public AracBakimDbContext(DbContextOptions<AracBakimDbContext> options) : base(options)
        {
        }
        public DbSet<Vehicle> Vehicles { get; set; }
        public DbSet<MaintenanceTracking> MaintenanceTrackings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Vehicle>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.DoorNo).IsRequired().HasMaxLength(10);
                entity.Property(e => e.LineId).IsRequired().HasMaxLength(20);
                entity.Property(e => e.NumberPlate).IsRequired().HasMaxLength(15); 
                entity.HasIndex(e => e.DoorNo).IsUnique();
                entity.HasIndex(e => e.NumberPlate).IsUnique();
            });

            
            modelBuilder.Entity<MaintenanceTracking>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Description).IsRequired().HasMaxLength(500);
                entity.Property(e => e.Cost).HasColumnType("decimal(18,2)");
                entity.Property(e => e.DateTime).IsRequired();
                
              
                entity.HasOne(e => e.Vehicle)
                      .WithMany(e => e.MaintenanceRecords)
                      .HasForeignKey(e => e.VehicleId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

        }

        
        
    }
}
