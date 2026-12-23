import { Pressable, Text, View } from "react-native";
import { Button, s } from "./ui";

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
    <View style={{ gap: 12 }}>
      <Text style={s.text}>
        {game.user2Name} is <Text style={s.x}>x</Text>, {game.user1Name} is <Text style={s.o}>o</Text>
      </Text>
      <Text style={s.heading}>{message()}</Text>
      {isUser2 && game.status === "pending" && <Button title="Accept" onPress={() => act(`games/${game.id}/accept`)} />}
      {isUser2 && game.status === "accepted" && <Button title="Start game" onPress={() => act(`games/${game.id}/start`)} />}
      <View style={s.board}>
        {game.board.map((mark, i) => (
          <Pressable key={i} style={s.cell} disabled={!myTurn || mark !== ""}
            accessibilityLabel={`Square ${i + 1}: ${mark || "empty"}`}
            onPress={() => act(`games/${game.id}/moves`, { position: i })}>
            <Text style={[s.mark, mark === "x" ? s.x : s.o]}>{mark}</Text>
          </Pressable>
        ))}
      </View>
    </View>
  );
}
