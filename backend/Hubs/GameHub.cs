// The websocket. Each player joins a group, so we can send them messages.
using Microsoft.AspNetCore.SignalR;
using TicTacToe.Data;
using TicTacToe.Services;

namespace TicTacToe.Hubs;

// SignalR keeps a connection open so the server can push updates,
// and players do not need to refresh the page.
public class GameHub(Database db) : Hub
{
    // Each user has a group, for example "user-5"
    public static string GroupName(int userId) => $"user-{userId}";

    // Runs when a browser connects
    public override async Task OnConnectedAsync()
    {
        var userId = await Auth.CurrentUserId(Context.GetHttpContext()!.Request, db);

        if (userId == null)
        {
            Context.Abort();   // not logged in
            return;
        }

        // All of this user's tabs join the same group
        await Groups.AddToGroupAsync(Context.ConnectionId, GroupName(userId.Value));
    }
}
