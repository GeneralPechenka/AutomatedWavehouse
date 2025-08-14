using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.EF.Configurations
{
    public class ReceiptDocumentConfiguration : IEntityTypeConfiguration<ReceiptDocumentEntity>
    {
        public void Configure(EntityTypeBuilder<ReceiptDocumentEntity> builder)
        {
            builder.ToTable("ReceiptDocuments");
            builder.HasKey(d => d.Id);
            builder.HasAlternateKey(d => d.Number);
            builder.Property(d=>d.Date)
                .HasDefaultValue(
                    DateOnly.FromDateTime(DateTime.Now));

            builder.HasMany(d => d.ReceiptResources)
                .WithOne(rr => rr.ReceiptDocument)
                .HasForeignKey(rr => rr.DocumentId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
