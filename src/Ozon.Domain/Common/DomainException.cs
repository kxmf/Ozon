namespace Ozon.Domain.Common;

public abstract class DomainException : Exception
{
    protected DomainException(string message, Exception? innerException = null) : base(message, innerException)
    {
    }
}
