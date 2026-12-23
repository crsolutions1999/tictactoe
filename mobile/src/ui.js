import { Pressable, StyleSheet, Text } from "react-native";

export function Button({ title, onPress, plain }) {
  return (
    <Pressable accessibilityRole="button" onPress={onPress} style={[s.button, plain && s.plain]}>
      <Text style={[s.buttonText, plain && s.plainText]}>{title}</Text>
    </Pressable>
  );
}

export const s = StyleSheet.create({
  screen: { flex: 1, backgroundColor: "#fbfdff" },
  content: { padding: 20, gap: 12 },
  title: { fontSize: 30, fontWeight: "700", color: "#1d2a4d" },
  heading: { fontSize: 20, fontWeight: "600", color: "#1d2a4d" },
  text: { fontSize: 16, color: "#1d2a4d" },
  error: { fontSize: 16, color: "#c93636" },
  input: { borderWidth: 1, borderColor: "#999", borderRadius: 8, padding: 12, fontSize: 16, color: "#1d2a4d" },
  row: { flexDirection: "row", justifyContent: "space-between", alignItems: "center", gap: 10 },
  button: { backgroundColor: "#2453c9", borderRadius: 8, padding: 12, alignItems: "center" },
  buttonText: { color: "#fff", fontSize: 16, fontWeight: "600" },
  plain: { backgroundColor: "transparent", borderWidth: 1, borderColor: "#2453c9" },
  plainText: { color: "#2453c9" },
  board: { flexDirection: "row", flexWrap: "wrap", width: "100%", maxWidth: 360, alignSelf: "center" },
  cell: { width: "33.33%", aspectRatio: 1, borderWidth: 1, borderColor: "#999", alignItems: "center", justifyContent: "center" },
  mark: { fontSize: 56, fontWeight: "700" },
  x: { color: "#c93636" },
  o: { color: "#2453c9" },
  item: { flexDirection: "row", justifyContent: "space-between", padding: 14, borderWidth: 1, borderColor: "#ddd", borderRadius: 8 },
  on: { borderColor: "#2453c9", borderWidth: 2 },
});
