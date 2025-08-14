namespace Domain.Exceptions
{
    public class ReceiptResourceException : Exception
    {
        public ReceiptResourceException(string message) : base(message)
        {
        }

        public ReceiptResourceException(string message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}
