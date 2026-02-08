namespace HealthApp.Application.Auth.Login;

public class LoginUserHandler
{
    private readonly IUserRepository _userRepository;

    public LoginUserHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<LoginUserResult> Handle(LoginUserCommand command)
    {
        var user = await _userRepository.GetByEmailAsync(command.Email);

        if (user is null)
            throw new Exception("Credenciales inválidas");

        var validPassword = BCrypt.Net.BCrypt.Verify(
            command.Password,
            user.PasswordHash
        );

        if (!validPassword)
            throw new Exception("Credenciales inválidas");

        return new LoginUserResult(
            user.Id,
            user.Email,
            user.Role.ToString()
        );
    }
}
