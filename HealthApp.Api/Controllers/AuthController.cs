namespace HealthApp.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly LoginUserHandler _loginHandler;
    private readonly RegisterUserHandler _registerHandler;
    private readonly IConfiguration _configuration;

    public AuthController(
        LoginUserHandler loginHandler,
        RegisterUserHandler registerHandler,
        IConfiguration configuration
    )
    {
        _loginHandler = loginHandler;
        _registerHandler = registerHandler;
        _configuration = configuration;
    }

    // =========================
    // REGISTER
    // =========================
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterUserCommand command)
    {
        var result = await _registerHandler.Handle(command);
        return Ok(result);
    }

    // =========================
    // LOGIN
    // =========================
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginUserCommand command)
    {
        var result = await _loginHandler.Handle(command);

        var token = GenerateJwt(
            result.UserId,
            result.Email,
            result.Role
        );

        return Ok(new
        {
            token,
            result.Email,
            result.Role
        });
    }
    // =========================
    // PETICIONES PROTEGIDAS
    // =========================
    [Authorize]
    [HttpGet("secure")]
    public IActionResult Secure()
    {
        return Ok("JWT válido, estás autenticado 🚀");
    }
    // =========================
    // JWT GENERATOR
    // =========================
    private string GenerateJwt(Guid userId, string email, string role)
    {
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, email),
            new Claim(ClaimTypes.Role, role)
        };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_configuration["Jwt:Secret"]!)
        );

        var creds = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256
        );

        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.UtcNow.AddHours(4),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
