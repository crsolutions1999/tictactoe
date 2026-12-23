export default function Game({ game, userId, act }) {
  const isUser2 = userId === game.user2Id; // only user2 can accept and start
  const myTurn = game.turnUserId === userId;

  function message() {
    if (game.status === "pending") return isUser2 ? "You have been challenged." : `Waiting for ${game.user2Name} to accept.`;
    if (game.status === "accepted") return isUser2 ? "Ready when you are." : `Waiting for ${game.user2Name} to start.`;
    if (game.status === "in_progress") return myTurn ? "Your turn." : "Waiting for the other player.";
    if (game.winnerId === null) return "It’s a draw.";
    return game.winnerId === userId ? "You won!" : "You lost.";
  }

  return (
    <section>
      <p>{game.user2Name} is <b className="x">x</b>, {game.user1Name} is <b className="o">o</b></p>
      <p role="status"><strong>{message()}</strong></p>

      {isUser2 && game.status === "pending" && <button onClick={() => act(`games/${game.id}/accept`)}>Accept</button>}
      {isUser2 && game.status === "accepted" && <button onClick={() => act(`games/${game.id}/start`)}>Start game</button>}

      <div className="board">
        {game.board.map((mark, i) => (
          <button
            key={i}
            className={mark}
            aria-label={`Square ${i + 1}: ${mark || "empty"}`}
            disabled={!myTurn || mark !== ""}
            onClick={() => act(`games/${game.id}/moves`, { position: i })}
          >
            {mark}
          </button>
        ))}
      </div>
    </section>
  );
}
