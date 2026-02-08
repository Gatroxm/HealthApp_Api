namespace HealthApp.Application.Auth.Login;

public record LoginUserCommand(
    string Email,
    string Password
);
