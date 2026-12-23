import { useState } from "react";
import { Text, TextInput } from "react-native";
import { api } from "./api";
import { Button, s } from "./ui";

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
    <>
      <TextInput style={s.input} placeholder="Username" placeholderTextColor="#777" value={username}
        onChangeText={setUsername} autoCapitalize="none" autoCorrect={false} />
      <TextInput style={s.input} placeholder="Password" placeholderTextColor="#777" value={password}
        onChangeText={setPassword} secureTextEntry />
      <Button title="Log in" onPress={() => send("login")} />
      <Button title="Create account" plain onPress={() => send("register")} />
      {!!error && <Text style={s.error}>{error}</Text>}
    </>
  );
}
