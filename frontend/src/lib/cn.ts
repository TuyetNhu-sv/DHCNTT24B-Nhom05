import { clsx, type ClassValue } from 'clsx';
import { twMerge } from 'tailwind-merge';

/** Merge conditional Tailwind classes without duplicate utilities (§21). */
export function cn(...inputs: ClassValue[]): string {
  return twMerge(clsx(inputs));
}
