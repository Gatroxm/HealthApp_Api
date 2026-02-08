namespace HealthApp.Application.Auth.Login;

public record LoginUserResult(
    Guid UserId,
    string Email,
    string Role
);
