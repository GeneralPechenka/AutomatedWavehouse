namespace Domain.Entities
{
    public class ReceiptResourceEntity
    {
        public Guid Id { get; set; }
        public int Amount { get; set; }
        public Guid MeasureUnitId { get; set; }
        public Guid ResourceId { get; set; }
        public Guid DocumentId { get; set; }

        public ReceiptResourceEntity(int amount, Guid measureUnitId, Guid resourceId, Guid documentId)
        {
            Amount = amount;
            MeasureUnitId = measureUnitId;
            ResourceId = resourceId;
            DocumentId = documentId;
        }
        public virtual MeasureUnitEntity MeasureUnit { get; set; }
        public virtual ResourceEntity Resource { get; set; }
        public virtual ReceiptDocumentEntity ReceiptDocument { get; set; }
    }
}
