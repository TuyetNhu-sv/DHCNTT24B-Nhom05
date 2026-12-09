import { http } from '../../../lib/http';
import type {
  CurrentSessionResponse,
  EnterTableSessionResponse,
  PublicMenuResponse,
} from '../types';

/** Query keys are centralized so mutations in later slices invalidate the right entries. */
export const tableSessionKeys = {
  all: ['table-session'] as const,
  enter: (tableCode: string) => [...tableSessionKeys.all, 'enter', tableCode] as const,
  current: (token: string) => [...tableSessionKeys.all, 'current', token] as const,
  menu: ['public-menu'] as const,
};

export async function enterTableSession(tableCode: string): Promise<EnterTableSessionResponse> {
  const { data } = await http.post<EnterTableSessionResponse>(
    `/api/v1/public/tables/${encodeURIComponent(tableCode)}/enter`,
  );

  return data;
}

export async function getCurrentSession(token: string): Promise<CurrentSessionResponse> {
  const { data } = await http.get<CurrentSessionResponse>('/api/v1/public/sessions/current', {
    headers: { 'X-Table-Session-Token': token },
  });

  return data;
}

export async function getPublicMenu(): Promise<PublicMenuResponse> {
  const { data } = await http.get<PublicMenuResponse>('/api/v1/public/menu');

  return data;
}
