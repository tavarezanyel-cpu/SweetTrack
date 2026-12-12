namespace BakeryOrderControl.Domain.Exceptions;

/// <summary>Raised when a business rule of the bakery domain is broken.</summary>
public class DomainException : Exception
{
    public DomainException(string message) : base(message) { }
}
