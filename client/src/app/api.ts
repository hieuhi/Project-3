import DOMPurify from 'dompurify';

export const API_BASE_URL =
  import.meta.env.VITE_API_BASE_URL ||
  "https://heritagetrail-edcrd3cqeqbfgaff.indiasouthcentral-01.azurewebsites.net";

export function resolveImageUrl(url: string | null | undefined): string {
  if (!url) return 'https://placehold.co/600x400?text=No+Image';
  if (url.startsWith('http://') || url.startsWith('https://')) return url;
  return `${API_BASE_URL}${url}`;
}

export function sanitizeHtml(html: string | null | undefined): string {
  if (!html) return '';
  return DOMPurify.sanitize(html, {
    USE_PROFILES: { html: true },
    FORBID_TAGS: ['script', 'iframe', 'object', 'embed', 'style', 'form', 'base'],
  });
}

export function getSafeMapEmbedUrl(
  mapEmbedUrl: string | null | undefined,
  fallbackAddress?: string | null
): string {
  const raw = (mapEmbedUrl || '').trim();
  if (raw) {
    const iframeMatch = raw.match(/src=["']([^"']+)["']/i);
    const candidate = iframeMatch ? iframeMatch[1].trim() : raw;
    try {
      const parsed = new URL(candidate);
      const allowedHost =
        parsed.hostname === 'www.google.com' || parsed.hostname === 'maps.google.com';
      if (parsed.protocol === 'https:' && allowedHost && parsed.pathname.startsWith('/maps')) {
        return parsed.toString();
      }
    } catch {
      // Invalid URL falls back to safe query embed below
    }
  }
  return `https://maps.google.com/maps?q=${encodeURIComponent(
    fallbackAddress || 'Hanoi, Vietnam'
  )}&output=embed`;
}

let refreshPromise: Promise<boolean> | null = null;

async function tryRefreshSession(): Promise<boolean> {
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

export async function apiRequest(endpoint: string, options: RequestInit = {}, _retried = false): Promise<any> {
  const headers: Record<string, string> = {
    "X-Requested-With": "HeritageTrail",
    ...(options.headers as Record<string, string> || {}),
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
