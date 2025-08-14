namespace Domain.Entities
{
    public class ReceiptDocumentEntity
    {
        public Guid Id { get; set; }
        public string Number { get; set; }
        public DateOnly Date {  get; set; }

        public ReceiptDocumentEntity( string number, DateOnly date)
        {
            Number = number;
            Date = date;
        }
        public virtual List<ReceiptResourceEntity>? ReceiptResources { get; set; }
    }
}
