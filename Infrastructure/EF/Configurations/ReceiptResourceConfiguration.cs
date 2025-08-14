using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.EF.Configurations
{
    public class ReceiptResourceConfiguration : IEntityTypeConfiguration<ReceiptResourceEntity>
    {
        public void Configure(EntityTypeBuilder<ReceiptResourceEntity> builder)
        {
            builder.ToTable("ReceiptResources");
            builder.HasKey(rr=>rr.Id);
            builder.ToTable(t => t.HasCheckConstraint("CK_ReceiptResource_Amount", "\"Amount\" >= 0"));

            builder.HasOne(rr => rr.MeasureUnit)
                .WithMany(u => u.ReceiptResources)
                .HasForeignKey(rr => rr.MeasureUnitId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(rr => rr.Resource)
                .WithMany(r => r.ReceiptResources)
                .HasForeignKey(rr => rr.ResourceId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(rr => rr.ReceiptDocument)
                .WithMany(d => d.ReceiptResources)
                .HasForeignKey(rr => rr.DocumentId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
