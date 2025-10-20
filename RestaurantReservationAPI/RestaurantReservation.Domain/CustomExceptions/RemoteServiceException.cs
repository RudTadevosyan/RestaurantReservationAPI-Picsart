namespace RestaurantReservation.Domain.CustomExceptions;

public class RemoteServiceException : Exception
{
    public int StatusCode { get; }
    public string? ErrorMessage { get; }

    public RemoteServiceException(int statusCode, string? errorMessage = null) : base(errorMessage)
    {
        StatusCode = statusCode;
        ErrorMessage = errorMessage;
    }
}