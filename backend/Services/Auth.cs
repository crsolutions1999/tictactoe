// Login tokens.
using System.Security.Cryptography;
using TicTacToe.Data;

namespace TicTacToe.Services;

// "static" means these methods are used without creating an Auth object.
public static class Auth
{
    // A long random text that proves you are logged in
    public static string NewToken() => Convert.ToHexString(RandomNumberGenerator.GetBytes(32));

    // Who sent this request? Returns null if not logged in.
    public static async Task<int?> CurrentUserId(HttpRequest request, Database db)
    {
        // Normal requests send the token in a header
        var token = request.Headers.Authorization.ToString().Replace("Bearer ", "");

        // Websockets send it in the address instead
        if (token == "")
            token = request.Query["access_token"].ToString();

        if (token == "")
            return null;

        return await db.FindUserId(token);
    }
}
