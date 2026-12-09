import type { AxiosError } from 'axios';
import { describe, expect, it } from 'vitest';
import { ApiError, toApiError, type ProblemDetails } from './api-error';

describe('toApiError', () => {
  it('maps a ProblemDetails response to a typed ApiError', () => {
    const problem: ProblemDetails = {
      code: 'table.not_found',
      detail: 'Không tìm thấy bàn.',
      traceId: 'trace-123',
      errors: { tableCode: ['Mã bàn không hợp lệ.'] },
    };

    const axiosError = {
      isAxiosError: true,
      message: 'Request failed with status code 404',
      response: { status: 404, data: problem },
    } as unknown as AxiosError<ProblemDetails>;

    const error = toApiError(axiosError);

    expect(error).toBeInstanceOf(ApiError);
    expect(error.status).toBe(404);
    expect(error.code).toBe('table.not_found');
    expect(error.message).toBe('Không tìm thấy bàn.');
    expect(error.fieldErrors).toEqual({ tableCode: ['Mã bàn không hợp lệ.'] });
    expect(error.traceId).toBe('trace-123');
  });

  it('falls back to a network error when no response exists', () => {
    const axiosError = {
      isAxiosError: true,
      message: 'Network Error',
    } as unknown as AxiosError<ProblemDetails>;

    const error = toApiError(axiosError);

    expect(error.status).toBe(0);
    expect(error.code).toBe('network.error');
  });

  it('keeps an existing ApiError untouched', () => {
    const original = new ApiError(409, 'order.locked_in_preparation', 'Đơn đã vào pha chế.');

    expect(toApiError(original)).toBe(original);
  });
});
