import { Link } from 'react-router-dom';

const demoTables = ['B01', 'B02', 'B03', 'B04', 'B05', 'B06'] as const;

const doneItems = [
  {
    title: 'Mở hoặc tham gia phiên bàn',
    detail:
      'Mỗi mã QR gọi enter một lần; người thứ hai quét cùng bàn được đưa vào phiên đang mở thay vì tạo phiên mới.',
  },
  {
    title: 'Token phiên bất đối xứng',
    detail:
      'API trả token mờ, chỉ lưu hash trong DB. Token gửi lại qua header X-Table-Session-Token cho các lần gọi sau.',
  },
  {
    title: 'Thực đơn công khai',
    detail:
      'Menu theo danh mục kèm Size/Topping/Đường-Đá, có tìm kiếm, lọc, trạng thái tạm hết và ảnh món.',
  },
  {
    title: 'Trạng thái phiên',
    detail:
      'Phiên tự đóng sau 45 phút không hoạt động; phiên đã đóng trả 410 và hiển thị màn kết thúc tĩnh.',
  },
] as const;

export function HomePage() {
  return (
    <div className="space-y-10">
      <section className="max-w-3xl space-y-4">
        <p className="text-brand-700 text-sm font-semibold tracking-wide uppercase">
          US-01 đã chạy
        </p>
        <h1 className="text-ink text-3xl font-semibold tracking-tight sm:text-4xl">
          Quét QR tại bàn, mở phiên và xem thực đơn
        </h1>
        <p className="text-ink-muted text-base leading-7">
          Khách quét mã QR in trên bàn, trình duyệt mở <code>/t/&lt;tableCode&gt;</code>, hệ thống
          tự mở hoặc tham gia phiên bàn rồi hiển thị thực đơn — không cần đăng nhập. Đây là lát dọc
          M1 của kế hoạch CafeHub.
        </p>
        <div className="flex flex-wrap gap-3">
          <Link
            to="/t/B05"
            className="bg-brand-700 hover:bg-brand-800 inline-flex h-11 items-center justify-center rounded-lg px-5 text-sm font-medium text-white no-underline transition-colors"
          >
            Mở thử Bàn 05
          </Link>
          <Link
            to="/t/B01"
            className="border-line bg-surface text-ink hover:bg-surface-muted inline-flex h-11 items-center justify-center rounded-lg border px-5 text-sm font-medium no-underline transition-colors"
          >
            Quét thử Bàn 01
          </Link>
        </div>
      </section>

      <section aria-labelledby="da-lam" className="space-y-4">
        <h2 id="da-lam" className="text-ink text-lg font-semibold">
          Phạm vi US-01
        </h2>
        <ul className="grid gap-4 sm:grid-cols-2">
          {doneItems.map((item) => (
            <li
              key={item.title}
              className="rounded-card border-line bg-surface border p-5 shadow-sm"
            >
              <h3 className="text-ink font-semibold">{item.title}</h3>
              <p className="text-ink-muted mt-2 text-sm leading-6">{item.detail}</p>
            </li>
          ))}
        </ul>
      </section>

      <section aria-labelledby="ban-demo" className="space-y-4">
        <h2 id="ban-demo" className="text-ink text-lg font-semibold">
          Bàn demo (seed 10 bàn)
        </h2>
        <p className="text-ink-muted text-sm leading-6">
          Mỗi nút mô phỏng một mã QR tĩnh. Mở hai tab cùng một bàn để thấy yêu cầu thứ hai tham gia
          chung phiên.
        </p>
        <ul className="flex flex-wrap gap-2">
          {demoTables.map((code) => (
            <li key={code}>
              <Link
                to={`/t/${code}`}
                className="border-line bg-surface text-ink hover:bg-surface-muted inline-flex h-10 items-center rounded-full border px-4 text-sm font-medium no-underline transition-colors"
              >
                {code}
              </Link>
            </li>
          ))}
        </ul>
      </section>

      <section className="rounded-card border-line bg-surface-muted border p-5 sm:p-6">
        <h2 className="text-ink text-lg font-semibold">Ngoài phạm vi lát này</h2>
        <p className="text-ink-muted mt-2 max-w-3xl text-sm leading-6">
          Chọn món kèm tuỳ chọn, giỏ hàng, gửi đơn (US-02/US-03), gọi nhân viên realtime (US-04),
          thanh toán và đóng phiên (US-05), bảng bếp (US-06), sơ đồ bàn (US-07). Thực đơn hiện là dữ
          liệu seed tạm thời thay cho CRUD quản trị.
        </p>
      </section>
    </div>
  );
}
