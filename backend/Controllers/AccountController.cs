// Handles register and login.
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MySqlConnector;
using TicTacToe.Data;
using TicTacToe.Models;
using TicTacToe.Services;

namespace TicTacToe.Controllers;

// Register creates a new user. Login checks an existing one.
// Both reply with a token, which the browser sends on later requests.
// "Database db" is supplied automatically (dependency injection).
[ApiController]        // this class answers web requests
[Route("api")]         // every address here starts with /api
public class AccountController(Database db) : ControllerBase
{
    // Hashes passwords, so the real password is never stored
    static readonly PasswordHasher<string> Hasher = new();

    [HttpPost("register")]   // POST /api/register
    public async Task<IActionResult> Register(Credentials input)
    {
        // "??" means: use "" if nothing was sent
        var username = (input.Username ?? "").Trim();
        var password = input.Password ?? "";

        if (username.Length < 3 || username.Length > 30)
            return BadRequest(new { error = "Username needs 3 to 30 characters." });
        if (password.Length < 4)
            return BadRequest(new { error = "Password needs at least 4 characters." });

        // Store only a one-way hash of the password, and make a login token.
        var passwordHash = Hasher.HashPassword(username, password);
        var token = Auth.NewToken();

        try
        {
            var userId = await db.CreateUser(username, passwordHash, token);
            return Ok(new { userId, username, token });
        }
        // MySQL refuses a username that already exists
        catch (MySqlException e) when (e.ErrorCode == MySqlErrorCode.DuplicateKeyEntry)
        {
            return BadRequest(new { error = "That username is taken." });
        }
    }

    [HttpPost("login")]      // POST /api/login
    public async Task<IActionResult> Login(Credentials input)
    {
        // Look up the user. The same error is used for a wrong name or password,
        // so the reply does not reveal which one was wrong.
        var user = await db.FindUser((input.Username ?? "").Trim());
        if (user == null)
            return BadRequest(new { error = "Wrong username or password." });

        // Hashes the typed password and compares it with the stored hash
        var check = Hasher.VerifyHashedPassword(user.Username, user.PasswordHash, input.Password ?? "");
        if (check == PasswordVerificationResult.Failed)
            return BadRequest(new { error = "Wrong username or password." });

        // A new token for this session
        var token = Auth.NewToken();
        // Saving a new token replaces the old one, so earlier logins stop working.
        await db.SaveToken(user.Id, token);
        return Ok(new { userId = user.Id, username = user.Username, token });
    }
}
