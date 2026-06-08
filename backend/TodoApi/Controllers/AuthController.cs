using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoApi.Helpers;
using TodoApi.Models.Auth;
using TodoApi.Services;
using TodoApi.Validators;

namespace TodoApi.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>
    /// Registers a new user
    /// </summary>
    /// <param name="request">The register request</param>
    /// <returns>The registered user</returns>
    [AllowAnonymous]
    [HttpPost("register")]
    [ValidateRequest<RegisterRequest>]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResult), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var result = await _authService.RegisterAsync(request.Email, request.Password);

        if (!result.Succeeded)
            return BadRequest(new ErrorResult(result.Error!));

        return StatusCode(StatusCodes.Status201Created, result.Response);
    }

    /// <summary>
    /// Logs in a user
    /// </summary>
    /// <param name="request">The login request</param>
    /// <returns>The logged in user</returns>
    [AllowAnonymous]
    [HttpPost("login")]
    [ValidateRequest<LoginRequest>]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResult), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var response = await _authService.LoginAsync(request.Email, request.Password);

        if (response is null)
            return BadRequest(new ErrorResult("Email or password is incorrect."));

        return Ok(response);
    }

    /// <summary>
    /// Gets the current authenticated user
    /// </summary>
    /// <returns>The current user's public id and email</returns>
    [Authorize]
    [HttpGet("user")]
    [ProducesResponseType(typeof(UserResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResult), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CurrentUser()
    {
        var user = await _authService.GetUserAsync(User.GetUserId());

        if (user is null)
            return NotFound(new ErrorResult("User not found."));

        return Ok(user);
    }
}
