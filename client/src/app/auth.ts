import { apiRequest } from './api';

export interface AuthUser {
  userId: number;
  username: string;
  email: string;
  role: string;
  emailVerified?: boolean;
}

let cachedUser: AuthUser | null = null;
let authInitialized = false;
let initPromise: Promise<AuthUser | null> | null = null;
const listeners = new Set<(user: AuthUser | null) => void>();

function notify() {
  for (const listener of listeners) {
    listener(cachedUser);
  }
}

export function subscribeAuth(listener: (user: AuthUser | null) => void) {
  listeners.add(listener);
  return () => {
    listeners.delete(listener);
  };
}

export function getCurrentUser(): AuthUser | null {
  return cachedUser;
}

export function isAuthenticated(): boolean {
  return Boolean(cachedUser);
}

export async function initAuth(force = false): Promise<AuthUser | null> {
  if (authInitialized && !force) return cachedUser;
  if (!initPromise || force) {
    initPromise = apiRequest("/api/Auth/me")
      .then((user: AuthUser) => {
        cachedUser = user;
        return user;
      })
      .catch(() => {
        cachedUser = null;
        return null;
      })
      .finally(() => {
        authInitialized = true;
        initPromise = null;
        notify();
      });
  }
  return initPromise;
}

export async function login(username: string, password: string) {
  const res = await apiRequest("/api/Auth/login", {
    method: "POST",
    body: JSON.stringify({ username, password }),
  });
  if (res.user) {
    cachedUser = res.user;
    authInitialized = true;
    notify();
  }
  return res;
}

export async function logout() {
  try {
    await apiRequest("/api/Auth/logout", { method: "POST" });
  } catch {
    // Clear local session regardless of network error
  } finally {
    cachedUser = null;
    authInitialized = true;
    notify();
  }
}

export async function register(username: string, email: string, password: string, fullName: string, dateOfBirth?: string) {
  return apiRequest("/api/Auth/register", {
    method: "POST",
    body: JSON.stringify({ username, email, password, fullName, dateOfBirth }),
  });
}

export async function changePassword(currentPassword: string, newPassword: string) {
  return apiRequest("/api/Auth/change-password", {
    method: "POST",
    body: JSON.stringify({ currentPassword, newPassword }),
  });
}

export async function forgotPassword(email: string) {
  return apiRequest("/api/Auth/forgot-password", {
    method: "POST",
    body: JSON.stringify({ email }),
  });
}

export async function resetPassword(email: string, token: string, newPassword: string) {
  return apiRequest("/api/Auth/reset-password", {
    method: "POST",
    body: JSON.stringify({ email, token, newPassword }),
  });
}

export async function verifyEmail(email: string, token: string) {
  return apiRequest("/api/Auth/verify-email", {
    method: "POST",
    body: JSON.stringify({ email, token }),
  });
}

export async function resendVerification() {
  return apiRequest("/api/Auth/resend-verification", {
    method: "POST",
  });
}

export async function getMyProfile() {
  return apiRequest("/api/User/profile");
}

export async function updateMyProfile(data: any) {
  return apiRequest("/api/User/profile", {
    method: "PUT",
    body: JSON.stringify(data),
  });
}
