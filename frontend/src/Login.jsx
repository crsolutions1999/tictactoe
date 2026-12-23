import { useState } from "react";
import { api } from "./api.js";

export default function Login({ onLogin }) {
  const [username, setUsername] = useState("");
  const [password, setPassword] = useState("");
  const [error, setError] = useState("");

  async function send(path) {
    setError("");
    try {
      onLogin(await api(path, { body: { username, password } }));
    } catch (e) {
      setError(e.message);
    }
  }

  return (
    <form onSubmit={(e) => { e.preventDefault(); send("login"); }}>
      <label>Username
        <input value={username} onChange={(e) => setUsername(e.target.value)} autoComplete="username" />
      </label>
      <label>Password
        <input type="password" value={password} onChange={(e) => setPassword(e.target.value)} autoComplete="current-password" />
      </label>
      <div className="row">
        <button>Log in</button>
        <button type="button" className="plain" onClick={() => send("register")}>Create account</button>
      </div>
      <p className="error" role="alert">{error}</p>
    </form>
  );
}
