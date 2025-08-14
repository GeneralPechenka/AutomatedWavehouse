namespace Domain.Exceptions
{
    public class ReceiptDocumentException : Exception
    {
        public ReceiptDocumentException(string message) : base(message)
        {
        }

        public ReceiptDocumentException(string message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}
