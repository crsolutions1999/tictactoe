import { useState } from "react";
import Login from "./Login.jsx";
import Lobby from "./Lobby.jsx";

export default function App() {
  // sessionStorage is per tab, so two tabs can be two different players
  const [user, setUser] = useState(() => JSON.parse(sessionStorage.getItem("user")));

  function login(u) {
    sessionStorage.setItem("user", JSON.stringify(u));
    setUser(u);
  }

  function logout() {
    sessionStorage.removeItem("user");
    setUser(null);
  }

  return (
    <main>
      <h1>Tic Tac Toe</h1>
      {user ? <Lobby user={user} onLogout={logout} /> : <Login onLogin={login} />}
    </main>
  );
}
