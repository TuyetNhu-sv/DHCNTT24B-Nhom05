import axios, { type InternalAxiosRequestConfig } from 'axios';
import { toApiError } from './api-error';
import { env } from './env';

/**
 * Single axios instance for the whole app (§18). Requests never carry an access token in a
 * JS-readable store: the staff session is expected to use an HttpOnly cookie. The refresh
 * call is intentionally isolated so its own 401 cannot recurse through this interceptor.
 */
export const http = axios.create({
  baseURL: env.VITE_API_BASE_URL,
  timeout: 15_000,
  withCredentials: true,
  headers: { Accept: 'application/json' },
});

const refreshClient = axios.create({
  baseURL: env.VITE_API_BASE_URL,
  timeout: 15_000,
  withCredentials: true,
});

let refreshInFlight: Promise<void> | null = null;

function refreshSession(): Promise<void> {
  refreshInFlight ??= refreshClient
    .post('/api/v1/auth/refresh')
    .then(() => undefined)
    .finally(() => {
      refreshInFlight = null;
    });

  return refreshInFlight;
}

http.interceptors.request.use((config) => {
  config.headers.set('Accept-Language', navigator.language);
  config.headers.set('X-Correlation-Id', crypto.randomUUID());
  return config;
});

interface RetryableRequestConfig extends InternalAxiosRequestConfig {
  _retry?: boolean;
}

http.interceptors.response.use(
  (response) => response,
  async (error: unknown) => {
    if (!axios.isAxiosError(error)) {
      return Promise.reject(toApiError(error));
    }

    const config = error.config as RetryableRequestConfig | undefined;
    const isRefreshCall = config?.url?.includes('/auth/refresh') ?? false;

    if (error.response?.status === 401 && config && !config._retry && !isRefreshCall) {
      config._retry = true;

      try {
        await refreshSession();
        return await http(config);
      } catch {
        // Refresh failed: fall through so the caller receives the original 401 as an ApiError.
      }
    }

    return Promise.reject(toApiError(error));
  },
);
