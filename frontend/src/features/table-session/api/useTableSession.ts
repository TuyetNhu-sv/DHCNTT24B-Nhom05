import { useQuery } from '@tanstack/react-query';
import {
  tableSessionKeys,
  enterTableSession,
  getCurrentSession,
  getPublicMenu,
} from './tableSessionApi';

/**
 * Entering a table is a POST, but the backend is get-or-open: calling it again joins the same
 * open session. Keeping it as a query lets TanStack Query dedupe concurrent scans and exposes
 * the standard loading/error states, while the caller decides when entering is allowed.
 */
export function useEnterTableSession(tableCode: string, enabled = true) {
  return useQuery({
    queryKey: tableSessionKeys.enter(tableCode),
    queryFn: () => enterTableSession(tableCode),
    enabled: enabled && tableCode.trim().length > 0,
    retry: false,
    refetchOnWindowFocus: false,
    staleTime: 60_000,
  });
}

export function usePublicMenu(enabled: boolean) {
  return useQuery({
    queryKey: tableSessionKeys.menu,
    queryFn: getPublicMenu,
    enabled,
    staleTime: 30_000,
  });
}

export function useCurrentSession(token: string | null) {
  return useQuery({
    queryKey: tableSessionKeys.current(token ?? 'anonymous'),
    queryFn: () => getCurrentSession(token ?? ''),
    enabled: Boolean(token),
    retry: false,
    refetchOnWindowFocus: false,
  });
}
