namespace TicTacToe.Models;

// Data the browser SENDS to the server
// ASP.NET Core turns the incoming JSON into these records.
// "string?" means the value may be missing.
public record Credentials(string? Username, string? Password);  // register and login
public record ChallengeInput(string? Opponent);                // who to challenge
public record MoveInput(int Position);                         // which square
