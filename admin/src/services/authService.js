import { apiRequest } from "./api";

export function login(username, password) {
  return apiRequest("/api/Auth/login", {
    method: "POST",
    body: JSON.stringify({
      username,
      password,
    }),
  });
}

export async function fetchAuthUser() {
  try {
    const user = await apiRequest("/api/Auth/me");
    if (!user || user.role !== "Admin") {
      return null;
    }
    return user;
  } catch {
    return null;
  }
}

export async function logout() {
  try {
    await apiRequest("/api/Auth/logout", { method: "POST" });
  } catch {
    // Ignore logout network errors when clearing client state
  }
}

export function getAuditLogs(take = 100) {
  return apiRequest(`/api/Admin/audit-logs?take=${take}`);
}
