import axios from 'axios';

/** RFC 9457 payload returned by the API (plus the CafeHub extensions). */
export interface ProblemDetails {
  type?: string;
  title?: string;
  status?: number;
  detail?: string;
  instance?: string;
  code?: string;
  traceId?: string;
  errors?: Record<string, string[]>;
}

/** Normalized failure so components never branch on axios internals (§18). */
export class ApiError extends Error {
  readonly status: number;
  readonly code: string;
  readonly fieldErrors: Record<string, string[]>;
  readonly traceId?: string;

  constructor(
    status: number,
    code: string,
    message: string,
    fieldErrors: Record<string, string[]> = {},
    traceId?: string,
  ) {
    super(message);
    this.name = 'ApiError';
    this.status = status;
    this.code = code;
    this.fieldErrors = fieldErrors;
    this.traceId = traceId;
  }
}

export function toApiError(error: unknown): ApiError {
  if (error instanceof ApiError) {
    return error;
  }

  if (axios.isAxiosError<ProblemDetails>(error)) {
    const problem = error.response?.data;
    const status = error.response?.status ?? 0;
    const code = problem?.code ?? (status > 0 ? `http.${status}` : 'network.error');
    const message =
      problem?.detail ??
      problem?.title ??
      (status > 0 ? error.message : 'Không kết nối được máy chủ.');

    return new ApiError(status, code, message, problem?.errors ?? {}, problem?.traceId);
  }

  if (error instanceof Error) {
    return new ApiError(0, 'client.error', error.message);
  }

  return new ApiError(0, 'client.unknown', 'Đã xảy ra lỗi không xác định.');
}
