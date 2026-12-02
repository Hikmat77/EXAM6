using Application.DTOs.Auth;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAPI.Services;

namespace WebAPI.Controllers;

[ApiController]
[Route("auth")]
public class AuthController(AppDbContext db, TokenService tokenService) : ControllerBase
{
    private readonly PasswordHasher<AppUser> _hasher = new();

    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<IActionResult> Register(AuthRequest request)
    {
        var username = request.Username.Trim();
        await using var transaction = await db.Database.BeginTransactionAsync(
            System.Data.IsolationLevel.Serializable);
        if (await db.AppUsers.AnyAsync(user => user.Username == username))
            return Conflict(new { message = "User already exists." });

        var isFirstUser = !await db.AppUsers.AnyAsync();
        var user = new AppUser { Username = username, Role = isFirstUser ? "Admin" : "User" };
        user.PasswordHash = _hasher.HashPassword(user, request.Password);
        db.AppUsers.Add(user);
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        return StatusCode(StatusCodes.Status201Created, new
        {
            message = "Registered successfully.",
            role = user.Role
        });
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login(AuthRequest request)
    {
        var username = request.Username.Trim();
        var user = await db.AppUsers.FirstOrDefaultAsync(candidate => candidate.Username == username);
        if (user is null ||
            _hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password) ==
            PasswordVerificationResult.Failed)
            return Unauthorized(new { message = "Wrong username or password." });

        return Ok(new AuthResponse { Token = tokenService.CreateToken(user) });
    }

    [Authorize]
    [HttpPost("logout")]
    public IActionResult Logout() =>
        Ok(new { message = "Logged out. Delete the token on the client." });
}
