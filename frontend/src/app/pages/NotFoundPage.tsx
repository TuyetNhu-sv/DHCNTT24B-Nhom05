import { Link } from 'react-router-dom';

export function NotFoundPage() {
  return (
    <section className="mx-auto max-w-xl space-y-4 py-16 text-center">
      <p className="text-brand-700 text-sm font-semibold tracking-wide uppercase">404</p>
      <h1 className="text-ink text-3xl font-semibold">Không tìm thấy trang</h1>
      <p className="text-ink-muted">
        Đường dẫn không tồn tại hoặc đã được thay đổi. Hãy quay lại trang tổng quan.
      </p>
      <Link
        to="/"
        className="bg-brand-700 hover:bg-brand-800 inline-flex h-11 items-center justify-center rounded-lg px-5 text-sm font-medium text-white no-underline transition-colors"
      >
        Về trang tổng quan
      </Link>
    </section>
  );
}
