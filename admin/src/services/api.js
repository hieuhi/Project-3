import { API_BASE_URL } from "../config/env";

let refreshPromise = null;

async function tryRefreshSession() {
  if (!refreshPromise) {
    refreshPromise = fetch(`${API_BASE_URL}/api/Auth/refresh`, {
      method: "POST",
      credentials: "include",
      headers: {
        "Content-Type": "application/json",
        "X-Requested-With": "HeritageTrail",
      },
    })
      .then((res) => res.ok)
      .catch(() => false)
      .finally(() => {
        refreshPromise = null;
      });
  }
  return refreshPromise;
}

const NO_REFRESH_PATHS = ["/api/Auth/login", "/api/Auth/refresh", "/api/Auth/me", "/api/Auth/logout"];

export async function apiRequest(endpoint, options = {}, _retried = false) {
  const headers = {
    "X-Requested-With": "HeritageTrail",
    ...(options.headers || {}),
  };

  if (!(options.body instanceof FormData)) {
    headers["Content-Type"] = "application/json";
  }

  const response = await fetch(`${API_BASE_URL}${endpoint}`, {
    ...options,
    credentials: "include",
    headers,
  });

  if (
    response.status === 401 &&
    !_retried &&
    !NO_REFRESH_PATHS.some((p) => endpoint.toLowerCase().startsWith(p.toLowerCase()))
  ) {
    const refreshed = await tryRefreshSession();
    if (refreshed) {
      return apiRequest(endpoint, options, true);
    }
  }

  const contentType = response.headers.get("content-type") || "";
  let data = null;

  if (contentType.includes("application/json")) {
    data = await response.json();
  } else if (response.status !== 204) {
    data = await response.text();
  }

  if (!response.ok) {
    let errorMessage = "An unexpected API error occurred.";

    if (data) {
      if (typeof data === "object" && (data.message || data.title)) {
        errorMessage = data.message || data.title;
      } else if (typeof data === "string" && data.trim() !== "") {
        errorMessage = `Server Error (${response.status}): ${data.substring(0, 100)}`;
      }
    } else if (response.status === 401) {
      errorMessage = "Session expired. Please log in again.";
    } else if (response.status === 413) {
      errorMessage = "File is too large (exceeds the 6MB server limit).";
    }

    const error = new Error(errorMessage);
    error.status = response.status;
    error.data = data;
    throw error;
  }

  return data;
}

// Helper: Keep external URLs (http/https) as-is; prepend API base for relative URLs
export function resolveImageUrl(url) {
  if (!url) return "https://placehold.co/600x400?text=No+Image";
  if (url.startsWith("http://") || url.startsWith("https://")) return url;
  return `${API_BASE_URL}${url}`;
}
