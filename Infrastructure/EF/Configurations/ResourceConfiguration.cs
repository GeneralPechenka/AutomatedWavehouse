using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.EF.Configurations
{
    public class ResourceConfiguration : IEntityTypeConfiguration<ResourceEntity>
    {
        public void Configure(EntityTypeBuilder<ResourceEntity> builder)
        {
            builder.ToTable("Recources");
            builder.HasKey(r => r.Id);
            builder.Property(r => r.Name).IsRequired();
            builder.Property(r => r.State)
                .HasDefaultValue(Domain.Enums.StateEnum.Active);

            builder.HasOne(r => r.MeasureUnit)
                .WithMany(u => u.Resources)
                .HasForeignKey(r => r.MeasureUnitId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(r => r.ReceiptResources)
                .WithOne(rr => rr.Resource)
                .HasForeignKey(rr => rr.ResourceId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
