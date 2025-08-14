namespace Domain.DTO
{
    public class ReceiptResourceEditDto
    {
        public Guid? Id { get; set; }  // Null для новых ресурсов
        public int Amount { get; set; }
        public Guid MeasureUnitId { get; set; }
        public Guid ResourceId { get; set; }
    }
}
