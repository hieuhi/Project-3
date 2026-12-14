export const API_BASE_URL =
  import.meta.env.VITE_API_BASE_URL ||
  "https://heritagetrail-edcrd3cqeqbfgaff.indiasouthcentral-01.azurewebsites.net";

export function resolveImageUrl(url: string | null | undefined): string {
  if (!url) return 'https://placehold.co/600x400?text=No+Image';
  if (url.startsWith('http://') || url.startsWith('https://')) return url;
  return `${API_BASE_URL}${url}`;
}

export async function apiRequest(endpoint: string, options: RequestInit = {}) {
  const token = localStorage.getItem("eproject_token");
  
  const headers: Record<string, string> = {
    ...(options.headers as Record<string, string> || {}),
  };

  if (!(options.body instanceof FormData)) {
    headers["Content-Type"] = "application/json";
  }

  if (token) {
    headers["Authorization"] = `Bearer ${token}`;
  }

  const response = await fetch(`${API_BASE_URL}${endpoint}`, {
    ...options,
    headers,
  });

  const contentType = response.headers.get("content-type") || "";
  let data: any = null;

  if (contentType.includes("application/json")) {
    data = await response.json();
  } else if (response.status !== 204) {
    data = await response.text();
  }

  if (!response.ok) {
    throw new Error(data?.message || data?.title || `API error (${response.status})`);
  }

  return data;
}