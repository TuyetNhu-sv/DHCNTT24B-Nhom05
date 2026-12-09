import type { EnterTableSessionResponse } from '../types';

const STORAGE_PREFIX = 'cafehub.table-session.';

interface StoredTableSession {
  sessionId: string;
  sessionToken: string;
  expiresAtUtc: string;
  tableName: string;
}

/**
 * Session tokens live in sessionStorage so a reload keeps the guest in the same session.
 * sessionStorage is readable by JavaScript: any XSS on this origin can steal the token.
 * The backend limits the damage (one table session, 45 minute idle expiry), and moving to an
 * HttpOnly cookie is the planned hardening once the staff auth flow lands.
 */
export function saveTableSession(tableCode: string, response: EnterTableSessionResponse): void {
  try {
    const value: StoredTableSession = {
      sessionId: response.sessionId,
      sessionToken: response.sessionToken,
      expiresAtUtc: response.expiresAtUtc,
      tableName: response.tableName,
    };

    sessionStorage.setItem(`${STORAGE_PREFIX}${tableCode}`, JSON.stringify(value));
  } catch {
    // Private browsing or a full quota must not break the guest flow.
  }
}

export function readTableSession(tableCode: string): StoredTableSession | null {
  try {
    const raw = sessionStorage.getItem(`${STORAGE_PREFIX}${tableCode}`);
    if (!raw) {
      return null;
    }

    const parsed: unknown = JSON.parse(raw);
    if (
      typeof parsed === 'object' &&
      parsed !== null &&
      'sessionToken' in parsed &&
      'sessionId' in parsed &&
      'expiresAtUtc' in parsed &&
      'tableName' in parsed
    ) {
      return parsed as StoredTableSession;
    }
  } catch {
    // Ignore malformed or unavailable storage and fall back to a fresh enter call.
  }

  return null;
}

export function clearTableSession(tableCode: string): void {
  try {
    sessionStorage.removeItem(`${STORAGE_PREFIX}${tableCode}`);
  } catch {
    // Nothing to do: storage is optional.
  }
}
