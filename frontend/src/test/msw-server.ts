import { http, HttpResponse } from 'msw';
import { setupServer } from 'msw/node';

/**
 * MSW server for unit/component tests (§23). Individual tests register handlers with
 * <c>server.use(...)</c>; unhandled requests fail loudly instead of silently hitting the network.
 */
export const server = setupServer();

export const apiBaseUrl = 'http://localhost:3000';

export function apiUrl(path: string): string {
  return `${apiBaseUrl}${path}`;
}

export { http, HttpResponse };
