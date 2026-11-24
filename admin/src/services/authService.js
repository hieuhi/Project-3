import { apiRequest } from "./api";

const TOKEN_KEY = "eproject_admin_token";

export function login(username, password) {
  return apiRequest("/api/Auth/login", {
    method: "POST",
    body: JSON.stringify({
      username,
      password,
    }),
  });
}

export function saveToken(token) {
  localStorage.setItem(TOKEN_KEY, token);
}

export function getToken() {
  return localStorage.getItem(TOKEN_KEY);
}

export function clearToken() {
  localStorage.removeItem(TOKEN_KEY);
}

function decodeToken(token) {
  try {
    const parts = token.split(".");

    if (parts.length !== 3) {
      return null;
    }

    const base64 = parts[1]
      .replace(/-/g, "+")
      .replace(/_/g, "/");

    const padded = base64.padEnd(
      Math.ceil(base64.length / 4) * 4,
      "="
    );

    return JSON.parse(atob(padded));
  } catch {
    return null;
  }
}

export function getAuthUser() {
  const token = getToken();

  if (!token) {
    return null;
  }

  const payload = decodeToken(token);

  if (!payload) {
    clearToken();
    return null;
  }

  if (
    payload.exp &&
    payload.exp * 1000 <= Date.now()
  ) {
    clearToken();
    return null;
  }

  const roleClaim =
    payload.role ??
    payload.roles ??
    payload[
      "http://schemas.microsoft.com/ws/2008/06/identity/claims/role"
    ];

  const role = Array.isArray(roleClaim)
    ? roleClaim[0]
    : roleClaim;

  return {
    token,
    userId:
      payload[
        "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"
      ] ?? payload.sub,
    username:
      payload[
        "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name"
      ] ??
      payload.unique_name ??
      payload.name,
    email:
      payload[
        "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress"
      ] ?? payload.email,
    role: role ?? null,
  };
}

export function logout() {
  clearToken();
}