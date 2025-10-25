# RestaurantReservation MINI API
This project is a microservices-based restaurant reservation system with two services:
**UserServiceAPI** handles user management, authentication, role assignment, and JWT token generation. 
**RestaurantReservationAPI** (MainService) handles business logic like managing tables and bookings, relying on JWT tokens from UserServiceAPI for authentication. Users log in through UserServiceAPI to get a token, then pass it to MainService, which validates it and enforces role-based access.

Services communicate via HTTP using IHttpClientFactory, have separate databases, and MainService includes global exception handling to standardize error responses. The architecture separates concerns, centralizes authentication, and allows each service to scale and evolve independently.

## Prerequisites
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [PostgreSQL](https://www.postgresql.org/download/) (version 13 or higher)
- [dotnet-ef] tool

### Configure appsettings.json for both solutions
```bash
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },

  "ConnectionStrings": {
    "ReservationDbConnection": "Host=localhost;Port=5432;Database=ReservationDb;Username=postgres;Password=YOURPASSWORDOFDATABASE"
  },

  "Jwt": {
    "Key": "YourSuperSecretKeyHere123456789000_JWT",
    "Issuer": "UserServiceAPI",
    "Audience": "RestaurantReservationAPI"
  },
  
  "UserService": {
    "BaseUrl": "http://localhost:????"
  },

  "AllowedHosts": "*"
}

```