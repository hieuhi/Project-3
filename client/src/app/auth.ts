import { apiRequest } from './api';

export function saveToken(token: string) { localStorage.setItem('eproject_token', token); }
export function getToken() { return localStorage.getItem('eproject_token'); }
export function logout() { localStorage.removeItem('eproject_token'); }
export function isAuthenticated() { return Boolean(getToken()); }

export function getCurrentUser() {
  const token = getToken();
  if (!token) return null;
  try {
    const payload = JSON.parse(atob(token.split('.')[1]));
    return {
      userId: payload["http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"],
      username: payload["http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name"],
      email: payload["http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress"],
      role: payload["http://schemas.microsoft.com/ws/2008/06/identity/claims/role"]
    };
  } catch { return null; }
}

export async function login(username: string, password: string) {
  const res = await apiRequest("/api/Auth/login", {
    method: "POST",
    body: JSON.stringify({ username, password }),
  });
  if (res.token) saveToken(res.token);
  return res;
}

// Cập nhật hàm register để nhận thêm dateOfBirth
export async function register(username: string, email: string, password: string, fullName: string, dateOfBirth?: string) {
  return apiRequest("/api/Auth/register", {
    method: "POST",
    body: JSON.stringify({ username, email, password, fullName, dateOfBirth }),
  });
}

// Hàm mới: Lấy thông tin cá nhân đầy đủ
export async function getMyProfile() {
  return apiRequest("/api/User/profile");
}

// Hàm mới: Cập nhật thông tin cá nhân
export async function updateMyProfile(data: any) {
  return apiRequest("/api/User/profile", {
    method: "PUT",
    body: JSON.stringify(data),
  });
}
