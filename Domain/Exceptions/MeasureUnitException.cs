namespace Domain.Exceptions
{
    public class MeasureUnitException : Exception
    {
        public MeasureUnitException(string message) : base(message)
        {
        }

        public MeasureUnitException(string message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}
