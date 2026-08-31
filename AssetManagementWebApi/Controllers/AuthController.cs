using AssetManagementWebApi.Dto;
using AssetManagementWebApi.Services.AuthService;
using Microsoft.AspNetCore.Mvc;


/// <summary>
/// Handles HTTP requests related to user authentication.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>
    /// Registers a new user.
    /// </summary>
    /// <param name="dto">
    /// The registration details of the user.
    /// </param>
    /// <returns> A 201 Created response when the user is successfully registered. </returns>
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
         await _authService.RegisterAsync(dto);
         return StatusCode(StatusCodes.Status201Created, "User registered successfully.");
    }

    /// <summary>
    /// Authenticates a user and generates a JWT token.
    /// </summary>
    /// <param name="dto">
    /// The login credentials of the user.
    /// </param>
    /// <returns> A JWT token when the credentials are valid. </returns>
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var token = await _authService.LoginAsync(dto);
        return Ok(new
        {
            token = token
        });
    }
}