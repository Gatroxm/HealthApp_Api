namespace HealthApp.Application.Auth.Register;

public class RegisterUserHandler
{
    private readonly IUserRepository _userRepository;

    public RegisterUserHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<RegisterUserResult> Handle(RegisterUserCommand command)
    {
        if (await _userRepository.ExistsByEmailAsync(command.Email))
            throw new Exception("El usuario ya existe");

        var passwordHash = BCrypt.Net.BCrypt.HashPassword(command.Password);

        var user = new User(
            command.Email,
            passwordHash,
            UserRole.User
        );

        await _userRepository.AddAsync(user);

        return new RegisterUserResult(user.Id, user.Email);
    }
}
