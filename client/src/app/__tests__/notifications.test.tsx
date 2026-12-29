import { describe, it, expect, vi, beforeEach, afterEach } from 'vitest';
import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { MemoryRouter } from 'react-router';
import { NotificationBell } from '../components';

describe('NotificationBell', () => {
  const originalFetch = globalThis.fetch;

  beforeEach(() => {
    vi.restoreAllMocks();
  });

  afterEach(() => {
    globalThis.fetch = originalFetch;
  });

  it('hides the badge when unread count is 0', async () => {
    globalThis.fetch = vi.fn().mockResolvedValue(
      new Response(JSON.stringify({ count: 0 }), {
        status: 200,
        headers: { 'content-type': 'application/json' },
      })
    ) as typeof fetch;

    render(
      <MemoryRouter>
        <NotificationBell />
      </MemoryRouter>
    );

    await waitFor(() => {
      expect(globalThis.fetch).toHaveBeenCalled();
    });
    expect(screen.queryByTestId('notification-badge')).toBeNull();
  });

  it('shows badge count, opens dropdown, and marks all as read', async () => {
    const user = userEvent.setup();
    globalThis.fetch = vi.fn().mockImplementation((url: string, opts?: RequestInit) => {
      if (url.includes('/api/notifications/unread-count')) {
        return Promise.resolve(
          new Response(JSON.stringify({ count: 3 }), {
            status: 200,
            headers: { 'content-type': 'application/json' },
          })
        );
      }
      if (url.includes('/api/notifications/my')) {
        return Promise.resolve(
          new Response(
            JSON.stringify({
              unreadCount: 2,
              items: [
                {
                  id: 1,
                  type: 'QueryReply',
                  title: 'Reply to your inquiry: Heritage Site Information',
                  message: 'Open from 8am to 5pm.',
                  linkUrl: '/profile',
                  isRead: false,
                  createdAtUtc: '2026-12-29T01:00:00Z',
                },
                {
                  id: 2,
                  type: 'EventRegistration',
                  title: 'Event Registration Confirmed: Calligraphy Night',
                  message: 'You are registered for Calligraphy Night.',
                  linkUrl: '/events/calligraphy-night',
                  isRead: false,
                  createdAtUtc: '2026-12-29T01:05:00Z',
                },
              ],
            }),
            { status: 200, headers: { 'content-type': 'application/json' } }
          )
        );
      }
      if (url.includes('/api/notifications/read-all') && opts?.method === 'PUT') {
        return Promise.resolve(
          new Response(JSON.stringify({ message: 'All notifications marked as read.' }), {
            status: 200,
            headers: { 'content-type': 'application/json' },
          })
        );
      }
      return Promise.reject(new Error(`Unexpected URL: ${url}`));
    }) as typeof fetch;

    render(
      <MemoryRouter>
        <NotificationBell />
      </MemoryRouter>
    );

    const badge = await screen.findByTestId('notification-badge');
    expect(badge).toHaveTextContent('3');

    await user.click(screen.getByRole('button', { name: 'Notifications' }));
    expect(await screen.findByText(/Reply to your inquiry/i)).toBeInTheDocument();
    expect(screen.getByText(/Event Registration Confirmed/i)).toBeInTheDocument();

    await user.click(screen.getByRole('button', { name: /Mark all read/i }));
    await waitFor(() => {
      expect(screen.queryByTestId('notification-badge')).toBeNull();
    });
  });

  it('caps badge display at 99+ when unread count exceeds 99', async () => {
    globalThis.fetch = vi.fn().mockResolvedValue(
      new Response(JSON.stringify({ count: 142 }), {
        status: 200,
        headers: { 'content-type': 'application/json' },
      })
    ) as typeof fetch;

    render(
      <MemoryRouter>
        <NotificationBell />
      </MemoryRouter>
    );

    const badge = await screen.findByTestId('notification-badge');
    expect(badge).toHaveTextContent('99+');
  });
});
