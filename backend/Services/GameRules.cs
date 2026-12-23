// The rules of tic tac toe. No database or web code here.
using TicTacToe.Models;

namespace TicTacToe.Services;

// Keeping the rules separate makes them easy to read and test.
public static class GameRules
{
    // Squares are numbered:
    //   0 1 2
    //   3 4 5
    //   6 7 8
    static readonly int[][] WinningLines =
    [
        [0, 1, 2], [3, 4, 5], [6, 7, 8],   // rows
        [0, 3, 6], [1, 4, 7], [2, 5, 8],   // columns
        [0, 4, 8], [2, 4, 6]               // diagonals
    ];

    // user2 goes first, then they take turns
    public static int WhoseTurn(Game game, int movesPlayed)
    {
        if (movesPlayed % 2 == 0) return game.User2Id;
        return game.User1Id;
    }

    // user2 is "x", user1 is "o"
    public static string MarkFor(Game game, int userId)
    {
        if (userId == game.User2Id) return "x";
        return "o";
    }

    // Does this player own all three squares of any line?
    public static bool HasWon(List<int> mySquares)
    {
        foreach (var line in WinningLines)
        {
            if (mySquares.Contains(line[0]) && mySquares.Contains(line[1]) && mySquares.Contains(line[2]))
                return true;
        }
        return false;
    }
}
