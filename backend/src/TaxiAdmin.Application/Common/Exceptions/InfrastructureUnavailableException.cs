namespace TaxiAdmin.Application.Common.Exceptions;

public class InfrastructureUnavailableException : Exception
{
    public InfrastructureUnavailableException(string message) : base(message)
    {
    }
}
