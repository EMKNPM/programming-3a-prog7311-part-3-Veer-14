using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using GLMS_App.Models;

namespace GLMS_App.Data
{
    public class GLMS_AppContext : DbContext
    {
        public GLMS_AppContext(DbContextOptions<GLMS_AppContext> options)
            : base(options)
        {
        }

        public DbSet<GLMS_App.Models.Client> Client { get; set; } = default!;
        public DbSet<GLMS_App.Models.Contract> Contract { get; set; } = default!;
        public DbSet<GLMS_App.Models.ServiceRequest> ServiceRequest { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ServiceRequest>(entity =>
            {
                entity.Property(e => e.Cost)
                      .HasPrecision(18, 2);

                entity.Property(e => e.CostZAR)
                      .HasPrecision(18, 2);
            });
        }
    }
}