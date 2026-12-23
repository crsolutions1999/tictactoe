import { useEffect, useState } from "react";
import { ScrollView, Text } from "react-native";
import { SafeAreaProvider, SafeAreaView } from "react-native-safe-area-context";
import AsyncStorage from "@react-native-async-storage/async-storage";
import Login from "./src/Login";
import Lobby from "./src/Lobby";
import { s } from "./src/ui";

export default function App() {
  const [user, setUser] = useState(null);

  // Restore the saved login when the app opens
  useEffect(() => {
    AsyncStorage.getItem("user").then((v) => v && setUser(JSON.parse(v)));
  }, []);

  function login(u) {
    AsyncStorage.setItem("user", JSON.stringify(u));
    setUser(u);
  }
  function logout() {
    AsyncStorage.removeItem("user");
    setUser(null);
  }

  return (
    <SafeAreaProvider>
      <SafeAreaView style={s.screen}>
        <ScrollView contentContainerStyle={s.content} keyboardShouldPersistTaps="handled">
          <Text style={s.title}>Tic Tac Toe</Text>
          {user ? <Lobby user={user} onLogout={logout} /> : <Login onLogin={login} />}
        </ScrollView>
      </SafeAreaView>
    </SafeAreaProvider>
  );
}
