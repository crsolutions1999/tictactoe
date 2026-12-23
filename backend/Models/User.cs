namespace TicTacToe.Models;

// One row of the users table
// The token is not kept here; it is only looked up in the database.
public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = "";
    public string PasswordHash { get; set; } = "";   // never the real password
}
