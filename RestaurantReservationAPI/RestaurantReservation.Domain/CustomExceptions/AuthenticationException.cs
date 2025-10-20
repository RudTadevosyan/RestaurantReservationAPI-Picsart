namespace RestaurantReservation.Domain.CustomExceptions;

public class AuthenticationException : Exception
{
    public AuthenticationException(string message) : base(message)
    {
        
    }
}