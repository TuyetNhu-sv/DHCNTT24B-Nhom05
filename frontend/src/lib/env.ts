import { z } from 'zod';

/**
 * Client-side environment validation. Only values prefixed with VITE_ exist in the bundle,
 * so nothing here may ever hold a secret (AGENTS.md §22).
 */
const envSchema = z.object({
  VITE_API_BASE_URL: z.string().trim().min(1).default('/'),
});

const parsed = envSchema.safeParse(import.meta.env);

if (!parsed.success) {
  throw new Error(`Invalid frontend environment: ${z.prettifyError(parsed.error)}`);
}

export const env = parsed.data;
