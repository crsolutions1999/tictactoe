import Constants from "expo-constants";

// The phone can't use "localhost" (that's the phone itself). Expo already knows
// your computer's IP, so reuse it. To set it by hand: "http://192.168.1.10:5217"
export const SERVER = "http://192.168.29.127:5217";

export async function api(path, { token, body, method = body ? "POST" : "GET" } = {}) {
  const headers = {};
  if (token) headers.Authorization = `Bearer ${token}`;
  if (body) headers["Content-Type"] = "application/json";

  let res;
  try {
    res = await fetch(`${SERVER}/api/${path}`, { method, headers, body: body && JSON.stringify(body) });
  } catch {
    throw new Error("Could not reach the server. Is the backend running?");
  }
  const data = await res.json().catch(() => ({}));
  if (!res.ok) {
    const error = new Error(data.error || "The server had a problem. Check the backend terminal.");
    error.status = res.status;
    throw error;
  }
  return data;
}
