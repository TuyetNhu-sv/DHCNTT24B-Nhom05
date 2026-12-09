import { NavLink, Outlet } from 'react-router-dom';
import { cn } from '../../lib/cn';

const navigation = [{ to: '/', label: 'Tổng quan', end: true }];

export function AppLayout() {
  return (
    <div className="flex min-h-dvh flex-col">
      <header className="border-line bg-surface border-b">
        <div className="mx-auto flex w-full max-w-6xl flex-col gap-3 px-4 py-4 sm:flex-row sm:items-center sm:justify-between sm:px-6">
          <NavLink to="/" className="flex items-center gap-3 no-underline">
            <span
              aria-hidden="true"
              className="bg-brand-700 grid size-10 place-items-center rounded-full font-semibold text-white"
            >
              CH
            </span>
            <span>
              <span className="text-ink block text-base font-semibold">CafeHub</span>
              <span className="text-ink-muted block text-xs">Gọi món bằng QR tại bàn</span>
            </span>
          </NavLink>

          <nav aria-label="Điều hướng chính">
            <ul className="flex items-center gap-1">
              {navigation.map((item) => (
                <li key={item.to}>
                  <NavLink
                    to={item.to}
                    end={item.end}
                    className={({ isActive }) =>
                      cn(
                        'inline-flex h-9 items-center rounded-lg px-3 text-sm font-medium no-underline transition-colors',
                        isActive
                          ? 'bg-brand-50 text-brand-800'
                          : 'text-ink-muted hover:bg-surface-muted hover:text-ink',
                      )
                    }
                  >
                    {item.label}
                  </NavLink>
                </li>
              ))}
            </ul>
          </nav>
        </div>
      </header>

      <main className="mx-auto w-full max-w-6xl flex-1 px-4 py-8 sm:px-6 sm:py-12">
        <Outlet />
      </main>

      <footer className="border-line text-ink-muted border-t px-4 py-6 text-center text-xs sm:px-6">
        CafeHub · US-01 quét QR mở phiên bàn và xem thực đơn
      </footer>
    </div>
  );
}
