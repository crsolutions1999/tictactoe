// Handles everything a player can do with a game.
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using TicTacToe.Data;
using TicTacToe.Hubs;
using TicTacToe.Models;
using TicTacToe.Services;

namespace TicTacToe.Controllers;

// Every action first finds out who is asking. No valid token gives 401.
// After any change, both players receive the updated game.
[ApiController]
[Route("api/games")]   // every address here starts with /api/games
public class GamesController(Database db, IHubContext<GameHub> hub) : ControllerBase
{
    // .NET passes in "db" and "hub" automatically (dependency injection)

    [HttpGet]                       // GET /api/games : my games
    public async Task<IActionResult> MyGames()
    {
        var me = await Auth.CurrentUserId(Request, db);
        if (me == null) return Unauthorized();

        // Load the full details of each of my games, newest first.
        var games = new List<GameState>();
        foreach (var gameId in await db.FindGameIds(me.Value))
        {
            games.Add(await db.GetGame(gameId));
        }
        return Ok(games);
    }

    [HttpPost]                      // POST /api/games : step 1, user1 challenges user2
    public async Task<IActionResult> Challenge(ChallengeInput input)
    {
        var me = await Auth.CurrentUserId(Request, db);
        if (me == null) return Unauthorized();

        // The opponent must exist and must not be yourself.
        var opponent = await db.FindUser((input.Opponent ?? "").Trim());
        if (opponent == null) return BadRequest(new { error = "No user with that name." });
        if (opponent.Id == me.Value) return BadRequest(new { error = "You cannot challenge yourself." });

        var gameId = await db.CreateGame(me.Value, opponent.Id);
        return await TellBothPlayers(gameId);
    }

    [HttpPost("{id:int}/accept")]   // step 2, user2 accepts
    public Task<IActionResult> Accept(int id)
    {
        return ChangeStatus(id, "pending", "accepted");
    }

    [HttpPost("{id:int}/start")]    // step 3, user2 starts
    public Task<IActionResult> Start(int id)
    {
        return ChangeStatus(id, "accepted", "in_progress");
    }

    [HttpPost("{id:int}/moves")]    // step 4, players take turns
    public async Task<IActionResult> MakeMove(int id, MoveInput input)
    {
        var me = await Auth.CurrentUserId(Request, db);
        if (me == null) return Unauthorized();

        // error is null when the move was saved
        var error = await db.PlayMove(id, me.Value, input.Position);
        if (error != null) return BadRequest(new { error });

        return await TellBothPlayers(id);
    }

    // "private" methods are helpers, not web addresses
    // Shared by Accept and Start: moves a game from one status to the next.
    private async Task<IActionResult> ChangeStatus(int gameId, string from, string to)
    {
        var me = await Auth.CurrentUserId(Request, db);
        if (me == null) return Unauthorized();

        var changed = await db.ChangeStatus(gameId, me.Value, from, to);
        if (!changed) return BadRequest(new { error = "You cannot do that for this game." });

        return await TellBothPlayers(gameId);
    }

    // Send the latest board to both screens over the websocket
    private async Task<IActionResult> TellBothPlayers(int gameId)
    {
        var game = await db.GetGame(gameId);

        await hub.Clients
            .Groups(GameHub.GroupName(game.User1Id), GameHub.GroupName(game.User2Id))
            .SendAsync("gameUpdated", game);

        return Ok(game);
    }
}
