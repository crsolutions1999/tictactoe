namespace TicTacToe.Models;

// Data the server SENDS to the browser: everything needed to draw one game
// A record is a compact type for holding data. It is sent as JSON.
public record GameState(
    int Id,
    int User1Id, string User1Name,
    int User2Id, string User2Name,
    string Status,
    int? WinnerId,
    int? TurnUserId,      // whose turn it is
    string[] Board);      // nine squares: "", "x" or "o"
