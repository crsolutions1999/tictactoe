namespace TicTacToe.Models;

// One row of the games table, plus both players' names
// Used inside the server. "status" controls what can happen next.
public class Game
{
    public int Id { get; set; }
    public int User1Id { get; set; }          // created the game, plays "o"
    public int User2Id { get; set; }          // was challenged, plays "x"
    public string User1Name { get; set; } = "";
    public string User2Name { get; set; } = "";
    public string Status { get; set; } = "";  // pending, accepted, in_progress, finished
    public int? WinnerId { get; set; }        // empty while playing, or for a draw
}
