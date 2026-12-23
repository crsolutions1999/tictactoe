import { useEffect, useState } from "react";
import { HubConnectionBuilder } from "@microsoft/signalr";
import { api, SERVER } from "./api";
import { Pressable, Text, TextInput, View } from "react-native";
import { Button, s } from "./ui";
import Game from "./Game";

export default function Lobby({ user, onLogout }) {
  const [games, setGames] = useState([]);
  const [selectedId, setSelectedId] = useState(null);
  const [opponent, setOpponent] = useState("");
  const [error, setError] = useState("");

  // Add a new game, or replace the old copy of it (newest first)
  function upsert(game) {
    setGames((list) => [game, ...list.filter((g) => g.id !== game.id)].sort((a, b) => b.id - a.id));
  }

  function fail(e) {
    if (e.status === 401) onLogout();
    else setError(e.message);
  }

  useEffect(() => {
    const load = () => api("games", { token: user.token }).then((list) => list.forEach(upsert)).catch(fail);

    const hub = new HubConnectionBuilder()
      .withUrl(`${SERVER}/hub`, { accessTokenFactory: () => user.token })
      .withAutomaticReconnect()
      .build();
    hub.on("gameUpdated", upsert);
    hub.onreconnected(load); // catch up on anything missed

    const started = hub.start().then(load).catch(() => {
      load();
      setError("Live updates are off. Reopen the app to reconnect.");
    });

    return () => { started.finally(() => hub.stop()); };
  }, [user.token]);

  // Run an action; the server replies with the updated game
  async function act(path, body) {
    setError("");
    try {
      const game = await api(path, { token: user.token, method: "POST", body });
      upsert(game);
      setSelectedId(game.id);
      return true;
    } catch (e) {
      fail(e);
      return false;
    }
  }

  async function challenge() {
    if (await act("games", { opponent })) setOpponent("");
  }

  const selected = games.find((g) => g.id === selectedId);
  const other = (g) => (g.user1Id === user.userId ? g.user2Name : g.user1Name);

  return (
    <>
      <View style={s.row}>
        <Text style={s.text}>Playing as {user.username}</Text>
        <Button title="Log out" plain onPress={onLogout} />
      </View>
      <TextInput style={s.input} placeholder="Opponent’s username" placeholderTextColor="#777" value={opponent}
        onChangeText={setOpponent} autoCapitalize="none" autoCorrect={false} />
      <Button title="Challenge" onPress={challenge} />
      {!!error && <Text style={s.error}>{error}</Text>}

      {selected && <Game game={selected} userId={user.userId} act={act} />}

      <Text style={s.heading}>Your games</Text>
      {games.length === 0 && <Text style={s.text}>No games yet. Challenge someone above.</Text>}
      {games.map((g) => (
        <Pressable key={g.id} style={[s.item, g.id === selectedId && s.on]} onPress={() => setSelectedId(g.id)}>
          <Text style={s.text}>Game {g.id} with {other(g)}</Text>
          <Text style={s.text}>{g.status.replace("_", " ")}</Text>
        </Pressable>
      ))}
    </>
  );
}
