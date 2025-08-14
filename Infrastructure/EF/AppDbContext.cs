using Domain.Entities;
using Infrastructure.EF.Configurations;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.EF
{
    public class AppDbContext : DbContext
    {

        public DbSet<MeasureUnitEntity> MeasureUnits { get; set; }
        public DbSet<ResourceEntity> Resources { get; set; }
        public DbSet<ReceiptResourceEntity> ReceiptResources { get; set; }
        public DbSet<ReceiptDocumentEntity> ReceiptDocuments { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            Database.EnsureCreated();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new MeasureUnitConfiguration());
            modelBuilder.ApplyConfiguration(new ResourceConfiguration());
            modelBuilder.ApplyConfiguration(new ReceiptResourceConfiguration());
            modelBuilder.ApplyConfiguration(new ReceiptDocumentConfiguration());
        }
    }
}
