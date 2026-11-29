import { API_BASE_URL } from "../config/env";
import { getToken } from "./authService";

export async function apiRequest(endpoint, options = {}) {
  const token = getToken();

  const headers = {
    ...(options.headers || {}),
  };

  if (!(options.body instanceof FormData)) {
    headers["Content-Type"] = "application/json";
  }

  if (token) {
    headers.Authorization = `Bearer ${token}`;
  }

  const response = await fetch(`${API_BASE_URL}${endpoint}`, {
    ...options,
    headers,
  });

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
      if (typeof data === 'object' && (data.message || data.title)) {
        errorMessage = data.message || data.title;
      } else if (typeof data === 'string' && data.trim() !== '') {
        errorMessage = `Lỗi Server (${response.status}): ${data.substring(0, 100)}`;
      }
    } else if (response.status === 401) {
      errorMessage = "Phiên đăng nhập hết hạn. Vui lòng đăng nhập lại.";
    } else if (response.status === 413) {
      errorMessage = "File quá lớn (vượt quá giới hạn 6MB của Server).";
    }

    const error = new Error(errorMessage);
    error.status = response.status;
    error.data = data;
    throw error;
  }

  return data;
}
// Helper: Nếu URL là external (http/https) thì dùng nguyên, nếu là relative thì ghép với API base
export function resolveImageUrl(url) {
  if (!url) return 'https://placehold.co/600x400?text=No+Image';
  if (url.startsWith('http://') || url.startsWith('https://')) return url;
  return `${API_BASE_URL}${url}`;
}