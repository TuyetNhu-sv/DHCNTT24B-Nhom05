import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { describe, expect, it, vi } from 'vitest';
import { Button } from './Button';

describe('Button', () => {
  it('renders its label and handles a click', async () => {
    const onClick = vi.fn();
    const user = userEvent.setup();

    render(<Button onClick={onClick}>Gửi đơn</Button>);

    await user.click(screen.getByRole('button', { name: 'Gửi đơn' }));

    expect(onClick).toHaveBeenCalledTimes(1);
  });

  it('defaults to type button so it cannot submit a form accidentally', () => {
    render(<Button>Mở</Button>);

    expect(screen.getByRole('button', { name: 'Mở' })).toHaveAttribute('type', 'button');
  });
});
