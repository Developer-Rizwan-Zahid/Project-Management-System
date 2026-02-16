import { authStorage } from './auth-storage';

const API_BASE_URL = process.env.NEXT_PUBLIC_API_URL ?? 'http://localhost:5050';

type HttpOptions = RequestInit & {
  requiresAuth?: boolean;
  skipJson?: boolean;
};

type ApiError = {
  message: string;
  status: number;
};

export class HttpException extends Error implements ApiError {
  status: number;
  constructor(message: string, status: number) {
    super(message);
    this.status = status;
  }
}

/**
 * Build headers for API request
 */
const buildHeaders = (init?: HeadersInit, requiresAuth?: boolean): HeadersInit => {
  const headers = new Headers(init);

  if (!headers.has('Content-Type')) {
    headers.set('Content-Type', 'application/json');
  }

  if (requiresAuth) {
    const token = authStorage.getAccessToken();
    if (token) {
      headers.set('Authorization', `Bearer ${token}`);
    }
  }

  return headers;
};

/**
 * Refresh token request (FIXED)
 */
const tryRefreshToken = async (): Promise<boolean> => {
  const refreshToken = authStorage.getRefreshToken();
  if (!refreshToken) return false;

  try {
    const response = await fetch(`${API_BASE_URL}/auth/refresh-token`, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
      },
      body: JSON.stringify(refreshToken), // backend expects plain string
    });

    if (!response.ok) {
      authStorage.clear();
      return false;
    }

    const data = await response.json();

    // backend returns: { token, refreshToken, ... }
    authStorage.set({
      accessToken: data.token,
      refreshToken: data.refreshToken,
    });

    return true;
  } catch {
    authStorage.clear();
    return false;
  }
};

/**
 * Main HTTP request function
 */
export async function http<T>(path: string, options: HttpOptions = {}): Promise<T> {
  const { requiresAuth = true, skipJson = false, ...rest } = options;

  try {
    const controller = new AbortController();
    const timeoutId = setTimeout(() => controller.abort(), 30000);

    const response = await fetch(`${API_BASE_URL}${path}`, {
      ...rest,
      signal: controller.signal,
      headers: buildHeaders(rest.headers, requiresAuth),
    });

    clearTimeout(timeoutId);

    // Handle 401 Unauthorized
    if (response.status === 401 && requiresAuth) {
      const refreshed = await tryRefreshToken();

      if (refreshed) {
        // retry once
        const retryResponse = await fetch(`${API_BASE_URL}${path}`, {
          ...rest,
          headers: buildHeaders(rest.headers, requiresAuth),
        });

        if (!retryResponse.ok) {
          const payload = await retryResponse.json().catch(() => null);
          throw new HttpException(
            payload?.message ?? retryResponse.statusText ?? 'Unauthorized',
            retryResponse.status
          );
        }

        if (skipJson || retryResponse.status === 204) return undefined as T;
        return (await retryResponse.json()) as T;
      } else {
        throw new HttpException('Session expired. Please log in again.', 401);
      }
    }

    // Handle other errors
    if (!response.ok) {
      const payload = await response.json().catch(() => null);
      throw new HttpException(
        payload?.message ?? response.statusText ?? 'Something went wrong',
        response.status
      );
    }

    if (skipJson || response.status === 204) return undefined as T;
    return (await response.json()) as T;

  } catch (error: any) {
    if (error?.name === 'AbortError') {
      throw new HttpException('Request timeout. Please check your connection.', 0);
    }

    if (error instanceof TypeError && error.message.includes('Failed to fetch')) {
      throw new HttpException(`Cannot connect to backend at ${API_BASE_URL}`, 0);
    }

    if (error instanceof HttpException) throw error;

    throw new HttpException(error?.message ?? 'Unexpected error', 500);
  }
}
