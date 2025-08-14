using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.EF.Configurations
{
    public class MeasureUnitConfiguration : IEntityTypeConfiguration<Domain.Entities.MeasureUnitEntity>
    {
        public void Configure(EntityTypeBuilder<MeasureUnitEntity> builder)
        {
            builder.ToTable("MeasureUnits");
            builder.HasKey(u => u.Id);
            builder.HasAlternateKey(u=>u.Name);

            builder.Property(u => u.State)
                   .IsRequired()
                   .HasDefaultValue(StateEnum.Active);

            builder.HasMany(u => u.Resources)
                .WithOne(r => r.MeasureUnit)
                .HasForeignKey(r => r.MeasureUnitId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);
           builder.HasMany(u => u.ReceiptResources)
                .WithOne(r => r.MeasureUnit)
                .HasForeignKey(r => r.MeasureUnitId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
