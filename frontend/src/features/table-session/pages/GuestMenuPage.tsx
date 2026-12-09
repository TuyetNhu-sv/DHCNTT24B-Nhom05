import { useQueryClient } from '@tanstack/react-query';
import { useEffect, useState, type ReactNode } from 'react';
import { Link, useParams } from 'react-router-dom';
import { ApiError } from '../../../lib/api-error';
import { tableSessionKeys } from '../api/tableSessionApi';
import { useCurrentSession, useEnterTableSession, usePublicMenu } from '../api/useTableSession';
import { MenuBrowser } from '../components/MenuBrowser';
import { clearTableSession, readTableSession, saveTableSession } from '../lib/session-storage';

/**
 * Guest entry point for the printed QR code (US-01). Opens or joins the table session, keeps the
 * opaque token for the tab, then renders the public menu. Ordering arrives in US-02.
 */
export function GuestMenuPage() {
  const { tableCode = '' } = useParams();

  return <GuestMenuPageContent key={tableCode.trim().toUpperCase()} tableCode={tableCode} />;
}

function GuestMenuPageContent({ tableCode }: { tableCode: string }) {
  const queryClient = useQueryClient();
  const [storedSession, setStoredSession] = useState(() => readTableSession(tableCode));

  const enterQuery = useEnterTableSession(tableCode, storedSession === null);
  const sessionToken = storedSession?.sessionToken ?? enterQuery.data?.sessionToken ?? null;
  const currentQuery = useCurrentSession(sessionToken);
  const menuQuery = usePublicMenu(sessionToken !== null);

  useEffect(() => {
    if (enterQuery.data) {
      saveTableSession(tableCode, enterQuery.data);
    }
  }, [enterQuery.data, tableCode]);

  const restartSession = () => {
    clearTableSession(tableCode);
    queryClient.removeQueries({ queryKey: tableSessionKeys.enter(tableCode) });
    setStoredSession(null);
  };

  const tableName =
    currentQuery.data?.tableName ?? storedSession?.tableName ?? enterQuery.data?.tableName ?? '';

  if (enterQuery.isError) {
    return <EnterErrorScreen error={enterQuery.error} onRetry={() => void enterQuery.refetch()} />;
  }

  if (currentQuery.error instanceof ApiError && currentQuery.error.status === 410) {
    return <SessionEndedScreen tableName={tableName} onRestart={restartSession} />;
  }

  if (currentQuery.error instanceof ApiError && currentQuery.error.status === 404) {
    return <SessionExpiredScreen onRestart={restartSession} />;
  }

  if (!sessionToken) {
    return <MenuSkeleton />;
  }

  return (
    <div className="bg-surface-muted min-h-dvh">
      <header className="bg-brand-800 sticky top-0 z-10 text-white shadow-sm">
        <div className="mx-auto flex w-full max-w-xl items-center justify-between gap-3 px-4 py-3">
          <div className="flex items-center gap-2.5">
            <span
              aria-hidden="true"
              className="grid size-9 place-items-center rounded-full bg-white/15 text-sm font-semibold"
            >
              CH
            </span>
            <span>
              <span className="block text-sm font-semibold">CafeHub</span>
              <span className="block text-xs text-white/70">{tableName || 'Bàn của bạn'}</span>
            </span>
          </div>
          {currentQuery.data ? (
            <span className="rounded-full bg-white/15 px-3 py-1 text-xs font-medium">
              Phiên #{currentQuery.data.sessionId.slice(-4).toUpperCase()}
            </span>
          ) : null}
        </div>
      </header>

      <main className="mx-auto w-full max-w-xl space-y-5 px-4 py-5 pb-12">
        <section
          aria-labelledby="table-heading"
          className="border-line bg-surface rounded-card border p-4"
        >
          <div className="flex items-start justify-between gap-3">
            <div>
              <p className="text-brand-700 text-xs font-semibold tracking-wide uppercase">
                Quét QR tại bàn
              </p>
              <h1 id="table-heading" className="text-ink mt-1 text-2xl font-semibold">
                {tableName || 'Thực đơn'}
              </h1>
            </div>
            <span className="bg-brand-50 text-brand-800 shrink-0 rounded-full px-3 py-1 text-xs font-medium">
              {currentQuery.data?.status === 'Open' ? 'Đang mở' : 'Đang kết nối…'}
            </span>
          </div>
          {currentQuery.data ? (
            <p className="text-ink-muted mt-2 text-sm">
              Mở lúc {formatTime(currentQuery.data.openedAtUtc)} · Tự đóng sau{' '}
              {formatTime(currentQuery.data.expiresAtUtc)} nếu không hoạt động
            </p>
          ) : (
            <p className="text-ink-muted mt-2 text-sm">Đang kết nối tới phiên bàn…</p>
          )}
        </section>

        {menuQuery.isError ? (
          <ErrorCard
            title="Không tải được thực đơn"
            detail={getErrorMessage(menuQuery.error, 'Vui lòng thử lại sau ít phút.')}
            actionLabel="Thử lại"
            onAction={() => void menuQuery.refetch()}
          />
        ) : null}

        {menuQuery.isPending ? <MenuListSkeleton /> : null}

        {menuQuery.data ? <MenuBrowser menu={menuQuery.data} /> : null}

        <p className="text-ink-muted text-center text-xs leading-5">
          Giá đã gồm VAT. Bước đặt món sẽ có ở phiên bản tiếp theo — hiện tại quý khách xem thực đơn
          và gọi nhân viên tại quầy.
        </p>
      </main>
    </div>
  );
}

function formatTime(value: string): string {
  const date = new Date(value);
  if (Number.isNaN(date.getTime())) {
    return '—';
  }

  return new Intl.DateTimeFormat('vi-VN', { hour: '2-digit', minute: '2-digit' }).format(date);
}

function getErrorMessage(error: unknown, fallback: string): string {
  return error instanceof ApiError && error.message ? error.message : fallback;
}

function MenuSkeleton() {
  return (
    <div className="bg-surface-muted min-h-dvh">
      <header className="bg-brand-800 h-16" />
      <main className="mx-auto w-full max-w-xl px-4 py-5" role="status" aria-live="polite">
        <span className="sr-only">Đang mở phiên bàn và tải thực đơn…</span>
        <div className="border-line bg-surface rounded-card h-28 border" />
        <div className="mt-5 space-y-3">
          <div className="bg-surface h-11 animate-pulse rounded-full" />
          <MenuListSkeleton />
        </div>
      </main>
    </div>
  );
}

function MenuListSkeleton() {
  return (
    <div aria-hidden="true" className="space-y-3">
      {[0, 1, 2].map((index) => (
        <div
          key={index}
          className="border-line bg-surface rounded-card flex animate-pulse gap-3 border p-3"
        >
          <div className="bg-surface-muted size-24 shrink-0 rounded-xl sm:size-28" />
          <div className="flex-1 space-y-2 py-1">
            <div className="bg-surface-muted h-4 w-2/3 rounded" />
            <div className="bg-surface-muted h-3 w-full rounded" />
            <div className="bg-surface-muted h-3 w-1/2 rounded" />
          </div>
        </div>
      ))}
    </div>
  );
}

function EnterErrorScreen({ error, onRetry }: { error: unknown; onRetry: () => void }) {
  const notFound = error instanceof ApiError && error.status === 404;

  return (
    <GuestMessageLayout>
      <p className="text-brand-700 text-sm font-semibold tracking-wide uppercase">
        {notFound ? '404' : 'Mất kết nối'}
      </p>
      <h1 className="text-ink text-2xl font-semibold">
        {notFound ? 'Không tìm thấy bàn' : 'Chưa mở được phiên bàn'}
      </h1>
      <p className="text-ink-muted text-sm leading-6">
        {notFound
          ? 'Mã QR không còn hiệu lực hoặc bàn đã được đổi mã. Vui lòng gọi nhân viên để được hỗ trợ.'
          : getErrorMessage(error, 'Không kết nối được máy chủ. Kiểm tra mạng rồi thử lại.')}
      </p>
      <div className="flex flex-wrap justify-center gap-3">
        <button
          type="button"
          onClick={onRetry}
          className="bg-brand-700 hover:bg-brand-800 inline-flex h-11 items-center justify-center rounded-lg px-5 text-sm font-medium text-white transition-colors"
        >
          Thử lại
        </button>
        <Link
          to="/"
          className="border-line bg-surface text-ink hover:bg-surface-muted inline-flex h-11 items-center justify-center rounded-lg border px-5 text-sm font-medium no-underline transition-colors"
        >
          Về trang chủ
        </Link>
      </div>
    </GuestMessageLayout>
  );
}

function SessionEndedScreen({
  tableName,
  onRestart,
}: {
  tableName: string;
  onRestart: () => void;
}) {
  return (
    <GuestMessageLayout>
      <span
        aria-hidden="true"
        className="bg-brand-50 text-brand-800 mx-auto grid size-14 place-items-center rounded-full text-2xl"
      >
        ✓
      </span>
      <h1 className="text-ink text-2xl font-semibold">Phiên bàn đã kết thúc</h1>
      <p className="text-ink-muted text-sm leading-6">
        {tableName ? `Cảm ơn quý khách tại ${tableName}` : 'Cảm ơn quý khách'} đã ghé CafeHub. Nếu
        muốn gọi thêm, vui lòng quét lại mã QR trên bàn để mở phiên mới.
      </p>
      <button
        type="button"
        onClick={onRestart}
        className="bg-brand-700 hover:bg-brand-800 inline-flex h-11 items-center justify-center rounded-lg px-5 text-sm font-medium text-white transition-colors"
      >
        Mở phiên mới
      </button>
    </GuestMessageLayout>
  );
}

function SessionExpiredScreen({ onRestart }: { onRestart: () => void }) {
  return (
    <GuestMessageLayout>
      <p className="text-brand-700 text-sm font-semibold tracking-wide uppercase">
        Phiên không hợp lệ
      </p>
      <h1 className="text-ink text-2xl font-semibold">Cần mở lại phiên bàn</h1>
      <p className="text-ink-muted text-sm leading-6">
        Phiên bàn trên thiết bị này không còn hiệu lực. Mở lại phiên để tiếp tục xem thực đơn — nếu
        bàn đang có khách, bạn sẽ được đưa vào chung phiên hiện tại.
      </p>
      <button
        type="button"
        onClick={onRestart}
        className="bg-brand-700 hover:bg-brand-800 inline-flex h-11 items-center justify-center rounded-lg px-5 text-sm font-medium text-white transition-colors"
      >
        Mở lại phiên
      </button>
    </GuestMessageLayout>
  );
}

function ErrorCard({
  title,
  detail,
  actionLabel,
  onAction,
}: {
  title: string;
  detail: string;
  actionLabel: string;
  onAction: () => void;
}) {
  return (
    <div role="alert" className="border-line bg-surface rounded-card border p-4">
      <p className="text-ink font-medium">{title}</p>
      <p className="text-ink-muted mt-1 text-sm">{detail}</p>
      <button
        type="button"
        onClick={onAction}
        className="text-brand-700 hover:text-brand-800 mt-3 text-sm font-medium underline underline-offset-4"
      >
        {actionLabel}
      </button>
    </div>
  );
}

function GuestMessageLayout({ children }: { children: ReactNode }) {
  return (
    <div className="bg-surface-muted grid min-h-dvh place-items-center px-4 py-12">
      <div className="border-line bg-surface rounded-card w-full max-w-md space-y-4 border p-6 text-center">
        {children}
      </div>
    </div>
  );
}
