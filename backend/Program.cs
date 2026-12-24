// ============================================================
// PROJECT: Online two-player Tic Tac Toe (backend only)
// Built with ASP.NET Core, SignalR (live updates), Dapper and MySQL.
//
// How a game works:
//   1. Each player registers or logs in and gets a token.
//   2. user1 challenges user2        status: pending
//   3. user2 accepts                 status: accepted
//   4. user2 starts the game         status: in_progress
//   5. Players take turns; user2 ("x") moves first, user1 is "o".
//   6. A win or a full board         status: finished
//
// Folders:
//   Controllers/  web addresses the browser calls
//   Data/         all database (SQL) code
//   Hubs/         live connection that pushes updates to players
//   Models/       shapes of the data
//   Services/     login tokens and game rules
//
// Flow of a move:
//   browser -> GamesController -> Database (checks and saves)
//   -> GameHub groups -> both players' screens update
// ============================================================

// The starting point of the backend.
using Dapper;
using TicTacToe.Data;
using TicTacToe.Hubs;

// Set up the services the app needs. .NET hands them to any class that asks.
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();          // finds every class in Controllers/
builder.Services.AddSignalR();              // live updates (websocket)
builder.Services.AddSingleton<Database>();  // one shared Database object

// CORS: lets a page on another local port (the frontend) call this API directly.
builder.Services.AddCors(options => options.AddDefaultPolicy(policy => policy
    .SetIsOriginAllowed(origin => new Uri(origin).IsLoopback
        || origin == "https://crsolutions1999.github.io")
    .AllowAnyHeader()
    .AllowAnyMethod()
    .AllowCredentials()));

// Build the app, then configure how it handles requests.
var app = builder.Build();

// Lets the column "user1_id" fill the property "User1Id"
DefaultTypeMap.MatchNamesWithUnderscores = true;

app.UseCors();                             // must come before the addresses below
app.MapControllers();                       // turns on the API addresses
app.MapHub<GameHub>("/hub");                // websocket address

// Start the web server and keep listening.
app.Run();
