namespace TicTacToe.Models;

// One row of the moves table
// The list of moves is enough to redraw the whole board.
public class Move
{
    public int UserId { get; set; }          // who moved
    public string Mark { get; set; } = "";   // "x" or "o"
    public int Position { get; set; }        // square 0 to 8
}
