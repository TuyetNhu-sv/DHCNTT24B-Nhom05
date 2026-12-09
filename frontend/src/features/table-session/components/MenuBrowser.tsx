import { useMemo, useState } from 'react';
import { cn } from '../../../lib/cn';
import type { MenuItem, PublicMenuResponse } from '../types';

interface MenuBrowserProps {
  menu: PublicMenuResponse;
}

const priceFormatter = new Intl.NumberFormat('vi-VN', { maximumFractionDigits: 0 });

function formatPrice(amount: number): string {
  return `${priceFormatter.format(amount)}đ`;
}

/** Diacritic-insensitive search so "ca phe muoi" also finds "Cà phê Muối". */
function normalize(value: string): string {
  return value
    .normalize('NFD')
    .replace(/\p{Diacritic}/gu, '')
    .toLocaleLowerCase('vi');
}

function matchesQuery(item: MenuItem, query: string): boolean {
  if (query.length === 0) {
    return true;
  }

  return normalize(item.name).includes(query) || normalize(item.description ?? '').includes(query);
}

export function MenuBrowser({ menu }: MenuBrowserProps) {
  const [query, setQuery] = useState('');
  const [categoryId, setCategoryId] = useState<string>('all');

  const categories = useMemo(
    () => menu.categories.filter((category) => category.items.length > 0),
    [menu.categories],
  );

  const visibleItems = useMemo(() => {
    const normalizedQuery = normalize(query.trim());

    return menu.categories
      .filter((category) => categoryId === 'all' || category.id === categoryId)
      .flatMap((category) => category.items)
      .filter((item) => matchesQuery(item, normalizedQuery));
  }, [categoryId, menu.categories, query]);

  const hasFilter = query.trim().length > 0 || categoryId !== 'all';

  return (
    <div className="space-y-4">
      <div className="space-y-3">
        <label htmlFor="menu-search" className="sr-only">
          Tìm món
        </label>
        <div className="relative">
          <span
            aria-hidden="true"
            className="text-ink-muted pointer-events-none absolute inset-y-0 left-3 flex items-center"
          >
            <svg
              viewBox="0 0 24 24"
              fill="none"
              stroke="currentColor"
              strokeWidth="2"
              className="size-5"
            >
              <circle cx="11" cy="11" r="8" />
              <path d="m21 21-4.3-4.3" />
            </svg>
          </span>
          <input
            id="menu-search"
            type="search"
            value={query}
            onChange={(event) => setQuery(event.target.value)}
            placeholder="Tìm món (Ô Long, Cà phê muối…)"
            className="border-line bg-surface text-ink placeholder:text-ink-muted focus-visible:outline-brand-600 h-11 w-full rounded-full border pr-4 pl-10 text-sm focus-visible:outline-2 focus-visible:outline-offset-2"
          />
        </div>

        <div
          role="group"
          aria-label="Lọc theo danh mục"
          className="-mx-1 flex gap-2 overflow-x-auto px-1 pb-1"
        >
          <CategoryChip
            active={categoryId === 'all'}
            label="Tất cả"
            onClick={() => setCategoryId('all')}
          />
          {categories.map((category) => (
            <CategoryChip
              key={category.id}
              active={categoryId === category.id}
              label={category.name}
              onClick={() => setCategoryId(category.id)}
            />
          ))}
        </div>
      </div>

      {visibleItems.length === 0 ? (
        <div className="border-line bg-surface rounded-card border p-6 text-center">
          <p className="text-ink font-medium">Không tìm thấy món phù hợp</p>
          <p className="text-ink-muted mt-1 text-sm">
            Thử từ khoá khác hoặc xem lại toàn bộ thực đơn.
          </p>
          {hasFilter ? (
            <button
              type="button"
              onClick={() => {
                setQuery('');
                setCategoryId('all');
              }}
              className="text-brand-700 hover:text-brand-800 mt-3 text-sm font-medium underline underline-offset-4"
            >
              Xoá bộ lọc
            </button>
          ) : null}
        </div>
      ) : (
        <ul className="space-y-3">
          {visibleItems.map((item) => (
            <MenuItemCard key={item.id} item={item} />
          ))}
        </ul>
      )}
    </div>
  );
}

function CategoryChip({
  active,
  label,
  onClick,
}: {
  active: boolean;
  label: string;
  onClick: () => void;
}) {
  return (
    <button
      type="button"
      aria-pressed={active}
      onClick={onClick}
      className={cn(
        'h-9 shrink-0 rounded-full border px-4 text-sm font-medium transition-colors',
        active
          ? 'bg-brand-700 border-brand-700 text-white'
          : 'border-line bg-surface text-ink-muted hover:text-ink',
      )}
    >
      {label}
    </button>
  );
}

function MenuItemCard({ item }: { item: MenuItem }) {
  const optionSummary = item.optionGroups
    .slice()
    .sort((left, right) => left.type.localeCompare(right.type))
    .map((group) => group.name)
    .join(' · ');

  return (
    <li>
      <article
        aria-disabled={!item.isAvailable}
        className={cn(
          'border-line bg-surface rounded-card flex gap-3 border p-3',
          !item.isAvailable && 'opacity-80',
        )}
      >
        <div className="bg-surface-muted relative aspect-square w-24 shrink-0 overflow-hidden rounded-xl sm:w-28">
          {item.imageUrl ? (
            <img
              src={item.imageUrl}
              alt={item.name}
              loading="lazy"
              decoding="async"
              className={cn('size-full object-cover', !item.isAvailable && 'grayscale')}
            />
          ) : (
            <div
              aria-hidden="true"
              className="text-ink-muted grid size-full place-items-center text-xs"
            >
              Chưa có ảnh
            </div>
          )}
        </div>

        <div className="flex min-w-0 flex-1 flex-col">
          <div className="flex items-start justify-between gap-2">
            <h3 className="text-ink text-sm leading-snug font-semibold">{item.name}</h3>
            {!item.isAvailable ? (
              <span className="bg-surface-muted text-ink-muted shrink-0 rounded-full px-2 py-0.5 text-xs font-medium whitespace-nowrap">
                Tạm hết
              </span>
            ) : null}
          </div>

          {item.description ? (
            <p className="text-ink-muted mt-1 line-clamp-2 text-xs leading-5">{item.description}</p>
          ) : null}

          {optionSummary ? (
            <p className="text-ink-muted mt-1 truncate text-xs">{optionSummary}</p>
          ) : null}

          <div className="mt-auto flex items-end justify-between gap-2 pt-2">
            <span className="text-brand-700 text-sm font-semibold">
              {formatPrice(item.basePrice)}
            </span>
          </div>
        </div>
      </article>
    </li>
  );
}
