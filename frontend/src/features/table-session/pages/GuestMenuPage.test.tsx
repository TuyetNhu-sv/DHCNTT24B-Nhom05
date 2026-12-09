import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { render, screen, waitFor } from '@testing-library/react';
import { MemoryRouter, Route, Routes } from 'react-router-dom';
import { afterEach, describe, expect, it } from 'vitest';
import { apiUrl, http, HttpResponse, server } from '../../../test/msw-server';
import { GuestMenuPage } from './GuestMenuPage';

function renderGuestPage(tableCode = 'B05') {
  const client = new QueryClient({
    defaultOptions: { queries: { retry: false }, mutations: { retry: false } },
  });

  return render(
    <QueryClientProvider client={client}>
      <MemoryRouter initialEntries={[`/t/${tableCode}`]}>
        <Routes>
          <Route path="/t/:tableCode" element={<GuestMenuPage />} />
        </Routes>
      </MemoryRouter>
    </QueryClientProvider>,
  );
}

describe('GuestMenuPage', () => {
  afterEach(() => {
    sessionStorage.clear();
  });

  it('enters the table session and renders the public menu', async () => {
    server.use(
      http.post(apiUrl('/api/v1/public/tables/:tableCode/enter'), ({ params }) =>
        HttpResponse.json({
          sessionId: '11111111-1111-1111-1111-111111111111',
          sessionToken: 'test-token',
          expiresAtUtc: '2026-12-08T10:00:00Z',
          isNewSession: true,
          tableCode: String(params.tableCode),
          tableName: 'Bàn 05',
        }),
      ),
      http.get(apiUrl('/api/v1/public/sessions/current'), () =>
        HttpResponse.json({
          sessionId: '11111111-1111-1111-1111-111111111111',
          tableCode: 'B05',
          tableName: 'Bàn 05',
          status: 'Open',
          openedAtUtc: '2026-12-08T09:00:00Z',
          expiresAtUtc: '2026-12-08T09:45:00Z',
          closedAtUtc: null,
          orders: [],
          subtotalAmount: 0,
          discountAmount: 0,
          payableAmount: 0,
          appliedVoucherCode: null,
        }),
      ),
      http.get(apiUrl('/api/v1/public/menu'), () =>
        HttpResponse.json({
          categories: [
            {
              id: 'cat-1',
              name: 'Cà phê',
              sortOrder: 1,
              items: [
                {
                  id: 'item-1',
                  name: 'Cà phê Muối Huế',
                  description: 'Phin Robusta + kem muối béo mặn',
                  basePrice: 39000,
                  imageUrl: '/images/ca-phe-muoi.jpg',
                  isAvailable: true,
                  optionGroups: [],
                },
                {
                  id: 'item-2',
                  name: 'Croissant Bơ Pháp',
                  description: 'Nướng bơ Pháp thơm giòn',
                  basePrice: 34000,
                  imageUrl: '/images/croissant.jpg',
                  isAvailable: false,
                  optionGroups: [],
                },
              ],
            },
          ],
        }),
      ),
    );

    renderGuestPage('B05');

    expect(await screen.findByRole('heading', { name: 'Bàn 05' })).toBeInTheDocument();
    expect(await screen.findByText('Cà phê Muối Huế')).toBeInTheDocument();
    expect(screen.getByText('Tạm hết')).toBeInTheDocument();
    expect(screen.getByText('39.000đ')).toBeInTheDocument();

    await waitFor(() => {
      expect(sessionStorage.getItem('cafehub.table-session.B05')).toContain('test-token');
    });
  });

  it('shows session ended screen when the session is closed', async () => {
    server.use(
      http.post(apiUrl('/api/v1/public/tables/:tableCode/enter'), () =>
        HttpResponse.json({
          sessionId: '11111111-1111-1111-1111-111111111111',
          sessionToken: 'closed-token',
          expiresAtUtc: '2026-12-08T10:00:00Z',
          isNewSession: false,
          tableCode: 'B05',
          tableName: 'Bàn 05',
        }),
      ),
      http.get(apiUrl('/api/v1/public/sessions/current'), () =>
        HttpResponse.json(
          { code: 'session.closed', detail: 'This table session has ended.' },
          { status: 410 },
        ),
      ),
      http.get(apiUrl('/api/v1/public/menu'), () => HttpResponse.json({ categories: [] })),
    );

    renderGuestPage('B05');

    expect(
      await screen.findByRole('heading', { name: 'Phiên bàn đã kết thúc' }),
    ).toBeInTheDocument();
    expect(screen.getByRole('button', { name: 'Mở phiên mới' })).toBeInTheDocument();
  });

  it('shows an error when the table code is unknown', async () => {
    server.use(
      http.post(apiUrl('/api/v1/public/tables/:tableCode/enter'), () =>
        HttpResponse.json(
          { code: 'table.not_found', detail: 'Không tìm thấy bàn.' },
          { status: 404 },
        ),
      ),
    );

    renderGuestPage('ZZZ');

    expect(await screen.findByRole('heading', { name: 'Không tìm thấy bàn' })).toBeInTheDocument();
  });
});
