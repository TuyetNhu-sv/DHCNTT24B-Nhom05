import { isRouteErrorResponse, Link, useRouteError } from 'react-router-dom';

export function RouteErrorPage() {
  const error = useRouteError();
  const title = isRouteErrorResponse(error)
    ? `${error.status} ${error.statusText}`
    : 'Đã xảy ra lỗi';
  const detail = isRouteErrorResponse(error)
    ? error.data
    : error instanceof Error
      ? error.message
      : 'Lỗi không xác định.';

  return (
    <main className="mx-auto max-w-xl space-y-4 px-4 py-16 text-center">
      <h1 className="text-ink text-3xl font-semibold">{title}</h1>
      <p className="text-ink-muted">{String(detail)}</p>
      <Link to="/" className="text-brand-700 font-medium hover:underline">
        Về trang tổng quan
      </Link>
    </main>
  );
}
