using HairSaloon.API.Constants;
using HairSaloon.Application.Users.Commands.CreateUser;

namespace HairSaloon.API.Controllers;

// Indicate that this controller is an API controller
[ApiController]
// Define the route for the controller
[Route("api/[controller]")]
public class AccountController : ControllerBase
{
    // Mediator for handling commands and queries
    private readonly IMediator _mediator;

    // Configuration for accessing app settings
    private readonly IConfiguration _configuration;

    // Accessor for HttpContext to manage user information
    private readonly IHttpContextAccessor _contextAccessor;

    // Constructor to inject dependencies
    public AccountController(IMediator mediator, IConfiguration configuration, IHttpContextAccessor contextAccessor)
    {
        _mediator = mediator;
        _configuration = configuration;
        _contextAccessor = contextAccessor;
    }

    // Endpoint for user signup
    [HttpPost("signup")]
    public async Task<ActionResult<UserDto>> SignUp(CreateUserCommand command)
    {
        // Send the command to the mediator for processing
        var user = await _mediator.Send(command);
        // Return the result as an OK response
        return Ok(user);
    }

    // Endpoint for user login
    [HttpPost("login")]
    public async Task<ActionResult<string>> Login([FromBody] GetUserByLoginQuery query)
    {
        // Send the query to the mediator to get user information
        var user = await _mediator.Send(query);

        // Handle invalid login attempt
        if (user == null)
            return Unauthorized("Invalid Email or Password");

        // Generate a token for the authenticated user
        var token = GenerateToken(user);

        // Set the token as a cookie with specific options
        Response.Cookies.Append("Access-Token", token, new CookieOptions
        {
            HttpOnly = true,
            SameSite = SameSiteMode.None,
            Expires = DateTime.UtcNow.AddHours(5),
            IsEssential = true,
            Secure = true
        });

        // Return user information as an OK response
        return Ok(new CurrentUserDto(user.Id.ToString(), user.Name, user.EmailAddress, user.PhoneNumber));
    }

    // Endpoint for user logout
    [HttpPost("logout")]
    [Authorize]
    public ActionResult Logout()
    {
        // Delete the token cookie with specific options
        Response.Cookies.Delete("Access-Token", new CookieOptions
        {
            HttpOnly = true,
            SameSite = SameSiteMode.None,
            Expires = DateTime.UtcNow.AddMinutes(60),
            IsEssential = true,
            Secure = true
        });

        // Return an OK response
        return Ok();
    }

    // Endpoint for getting information about the current user
    [HttpGet("get-current-user")]
    [Authorize]
    public ActionResult<CurrentUserDto> GetCurrentUser()
    {
        // Retrieve user information from the HttpContext
        var userId = _contextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
        var name = _contextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.Name);
        var email = _contextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.Email);
        var phoneNumber = _contextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.MobilePhone);

        // Return the user information as an OK response
        return Ok(new CurrentUserDto(userId, name, email, phoneNumber));
    }

    // Helper method to generate a JWT token for the authenticated user
    private string GenerateToken(UserDto user)
    {
        // Define the claims for the user
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Name.ToString()),
            new Claim(ClaimTypes.Email, user.EmailAddress.ToString()),
            new Claim(ClaimTypes.MobilePhone, user.PhoneNumber.ToString())
        };

        // Set up the token descriptor with necessary information
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Audience = _configuration["JwtConfiguration:ValidAudience"],
            Issuer = _configuration["JwtConfiguration:ValidIssuer"],
            IssuedAt = DateTime.UtcNow,
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddMinutes(60),
            NotBefore = DateTime.UtcNow,
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JwtConfiguration:SecretKey"])),
                SecurityAlgorithms.HmacSha256Signature)
        };

        // Create a JWT token and return it as a string
        var tokenHandler = new JwtSecurityTokenHandler();
        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }
}
