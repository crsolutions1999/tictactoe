// All the SQL is in this file.
using Dapper;
using MySqlConnector;
using TicTacToe.Models;
using TicTacToe.Services;

namespace TicTacToe.Data;

// Tables used:
//   users: id, username, password_hash, token
//   games: id, user1_id, user2_id, status, winner_id
//   moves: game_id, user_id, move ("x" or "o"), position (0 to 8)
// Dapper runs the SQL and turns result rows into C# objects.
public class Database(IConfiguration config)   // config reads appsettings.json
{
    // Each method opens a connection; "await using" closes it afterwards
    private async Task<MySqlConnection> Open()
    {
        var connection = new MySqlConnection(config.GetConnectionString("Default"));
        await connection.OpenAsync();
        return connection;
    }

    // ---------- Users ----------
    // Adds a user and returns the new id.
    public async Task<int> CreateUser(string username, string passwordHash, string token)
    {
        await using var db = await Open();
        // "@name" values are passed separately, which prevents SQL injection
        return await db.ExecuteScalarAsync<int>(
            @"INSERT INTO users (username, password_hash, token) VALUES (@username, @passwordHash, @token);
              SELECT LAST_INSERT_ID();",
            new { username, passwordHash, token });
    }

    // Used for login and challenges. Null means no such user.
    public async Task<User?> FindUser(string username)
    {
        await using var db = await Open();
        return await db.QuerySingleOrDefaultAsync<User>(
            "SELECT id, username, password_hash FROM users WHERE username = @username",
            new { username });
    }

    // Turns a login token into a user id.
    public async Task<int?> FindUserId(string token)
    {
        await using var db = await Open();
        return await db.QuerySingleOrDefaultAsync<int?>(
            "SELECT id FROM users WHERE token = @token", new { token });
    }

    // Remembers the user's latest login token.
    public async Task SaveToken(int userId, string token)
    {
        await using var db = await Open();
        await db.ExecuteAsync("UPDATE users SET token = @token WHERE id = @userId", new { userId, token });
    }

    // ---------- Games ----------
    // Adds a game. The database supplies the starting status.
    public async Task<int> CreateGame(int user1Id, int user2Id)
    {
        await using var db = await Open();
        return await db.ExecuteScalarAsync<int>(
            @"INSERT INTO games (user1_id, user2_id) VALUES (@user1Id, @user2Id);
              SELECT LAST_INSERT_ID();",
            new { user1Id, user2Id });
    }

    // All games where the user is either player, newest first.
    public async Task<IEnumerable<int>> FindGameIds(int userId)
    {
        await using var db = await Open();
        return await db.QueryAsync<int>(
            "SELECT id FROM games WHERE user1_id = @userId OR user2_id = @userId ORDER BY id DESC",
            new { userId });
    }

    // Only user2 may accept or start. Returns false if nothing changed.
    public async Task<bool> ChangeStatus(int gameId, int user2Id, string from, string to)
    {
        await using var db = await Open();
        var rowsChanged = await db.ExecuteAsync(
            "UPDATE games SET status = @to WHERE id = @gameId AND user2_id = @user2Id AND status = @from",
            new { gameId, user2Id, from, to });
        return rowsChanged == 1;
    }

    // Read one game and build what the screen needs
    public async Task<GameState> GetGame(int gameId)
    {
        await using var db = await Open();

        var game = await db.QuerySingleAsync<Game>(
            @"SELECT games.*, u1.username AS User1Name, u2.username AS User2Name
              FROM games
              JOIN users u1 ON u1.id = games.user1_id
              JOIN users u2 ON u2.id = games.user2_id
              WHERE games.id = @gameId",
            new { gameId });

        // The board is not stored. It is rebuilt from the saved moves.
        var moves = (await db.QueryAsync<Move>(
            "SELECT user_id, move AS Mark, position FROM moves WHERE game_id = @gameId",
            new { gameId })).ToList();

        // Nine empty squares, then place each mark
        var board = new string[] { "", "", "", "", "", "", "", "", "" };
        foreach (var move in moves)
        {
            board[move.Position] = move.Mark;
        }

        // There is only a "turn" while the game is being played.
        int? turnUserId = null;
        if (game.Status == "in_progress")
            turnUserId = GameRules.WhoseTurn(game, moves.Count);

        return new GameState(game.Id, game.User1Id, game.User1Name, game.User2Id, game.User2Name,
                             game.Status, game.WinnerId, turnUserId, board);
    }

    // Returns an error message, or null if the move was saved
    public async Task<string?> PlayMove(int gameId, int userId, int position)
    {
        await using var db = await Open();

        // A transaction saves everything together. Leaving early cancels it.
        await using var transaction = await db.BeginTransactionAsync();

        // FOR UPDATE makes a second move wait until this one is finished
        var game = await db.QuerySingleOrDefaultAsync<Game>(
            "SELECT * FROM games WHERE id = @gameId FOR UPDATE", new { gameId }, transaction);

        var moves = (await db.QueryAsync<Move>(
            "SELECT user_id, move AS Mark, position FROM moves WHERE game_id = @gameId",
            new { gameId }, transaction)).ToList();

        // Check the move is allowed
        if (game == null) return "Game not found.";
        if (userId != game.User1Id && userId != game.User2Id) return "This is not your game.";
        if (game.Status != "in_progress") return "The game is not in progress.";
        if (userId != GameRules.WhoseTurn(game, moves.Count)) return "It is not your turn.";
        if (position < 0 || position > 8) return "Position must be 0 to 8.";
        if (moves.Any(m => m.Position == position)) return "That square is taken.";

        // Save it
        var mark = GameRules.MarkFor(game, userId);
        await db.ExecuteAsync(
            "INSERT INTO moves (game_id, user_id, move, position) VALUES (@gameId, @userId, @mark, @position)",
            new { gameId, userId, mark, position }, transaction);

        // Did that move end the game?
        var mySquares = moves.Where(m => m.UserId == userId).Select(m => m.Position).ToList();
        mySquares.Add(position);

        if (GameRules.HasWon(mySquares))
        {
            await db.ExecuteAsync(
                "UPDATE games SET status = 'finished', winner_id = @userId WHERE id = @gameId",
                new { gameId, userId }, transaction);
        }
        else if (moves.Count + 1 == 9)   // board full: draw
        {
            await db.ExecuteAsync(
                "UPDATE games SET status = 'finished' WHERE id = @gameId", new { gameId }, transaction);
        }

        await transaction.CommitAsync();
        return null;
    }
}
