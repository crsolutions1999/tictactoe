import { useEffect, useState } from "react";
import { HubConnectionBuilder } from "@microsoft/signalr";
import { api, SERVER } from "./api.js";
import Game from "./Game.jsx";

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

    load(); // show games even if the websocket is slow or broken

    const started = hub.start().then(load).catch((e) => {
      console.error("WebSocket failed:", e);
      setError("Live updates are off. Refresh the page to reconnect.");
    });

    return () => {
      started.finally(() => hub.stop());
    };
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

  async function challenge(e) {
    e.preventDefault();
    if (await act("games", { opponent })) setOpponent("");
  }

  const selected = games.find((g) => g.id === selectedId);
  const other = (g) => (g.user1Id === user.userId ? g.user2Name : g.user1Name);

  return (
    <>
      <p className="row between">
        <span>Playing as <strong>{user.username}</strong></span>
        <button className="plain" onClick={onLogout}>Log out</button>
      </p>

      <form className="row" onSubmit={challenge}>
        <input aria-label="Opponent’s username" placeholder="Opponent’s username" value={opponent} onChange={(e) => setOpponent(e.target.value)} />
        <button>Challenge</button>
      </form>
      <p className="error" role="alert">{error}</p>

      {selected && <Game game={selected} userId={user.userId} act={act} />}

      <h2>Your games</h2>
      {games.length === 0 && <p>No games yet. Challenge someone above.</p>}
      <ul>
        {games.map((g) => (
          <li key={g.id}>
            <button className={g.id === selectedId ? "item on" : "item"} onClick={() => setSelectedId(g.id)}>
              <span>Game {g.id} with {other(g)}</span>
              <span>{g.status.replace("_", " ")}</span>
            </button>
          </li>
        ))}
      </ul>
    </>
  );
}
