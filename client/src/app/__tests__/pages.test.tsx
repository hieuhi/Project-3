import { describe, it, expect, vi, beforeEach, afterEach } from 'vitest';
import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { MemoryRouter } from 'react-router';
import { ContactPage, RegisterPage } from '../pages';
import { LanguageProvider } from '../LanguageContext';

function renderWithProviders(ui: React.ReactElement) {
  return render(
    <LanguageProvider>
      <MemoryRouter>{ui}</MemoryRouter>
    </LanguageProvider>
  );
}

describe('Client pages', () => {
  const originalFetch = globalThis.fetch;

  beforeEach(() => {
    vi.restoreAllMocks();
  });

  afterEach(() => {
    globalThis.fetch = originalFetch;
  });

  it('ContactPage renders 5 whitelisted topics, live character counter, and safe map iframe', async () => {
    globalThis.fetch = vi.fn().mockResolvedValue(
      new Response(
        JSON.stringify({
          address: '1 Heritage Way, Hanoi',
          email: 'contact@heritagetrail.local',
          phone: '+84 24 1234 5678',
          description: 'Cultural heritage portal',
          mapEmbedUrl: 'https://evil.example/embed',
        }),
        { status: 200, headers: { 'content-type': 'application/json' } }
      )
    ) as typeof fetch;

    const user = userEvent.setup();
    renderWithProviders(<ContactPage />);

    expect(await screen.findByText('Send a Question')).toBeInTheDocument();
    expect(screen.getByText('0/500')).toBeInTheDocument();

    const iframe = await screen.findByTitle('Location Map');
    expect(iframe.getAttribute('src')).toMatch(
      /^https:\/\/maps\.google\.com\/maps\?q=.*&output=embed$/
    );

    const options = screen.getAllByRole('option').map((o) => o.textContent);
    expect(options).toContain('Heritage Site Information');
    expect(options).toContain('Historical & Architectural Details');
    expect(options).toContain('Upcoming Events & Programmes');
    expect(options).toContain('Event Registration & Eligibility');
    expect(options).toContain('Visiting & Accessibility');

    const textarea = screen.getByRole('textbox');
    await user.type(textarea, 'Hello Heritage!');
    expect(screen.getByText('15/500')).toBeInTheDocument();

    await waitFor(() => {
      expect(globalThis.fetch).toHaveBeenCalled();
    });
  });

  it('RegisterPage enforces minimum password length and displays password guidance', () => {
    renderWithProviders(<RegisterPage />);

    expect(
      screen.getByText(/At least 8 characters with letters and numbers/i)
    ).toBeInTheDocument();

    const passwordInput = document.querySelector('input[name="password"]');
    expect(passwordInput).not.toBeNull();
    expect(Number(passwordInput?.getAttribute('minlength'))).toBeGreaterThanOrEqual(8);
  });
});
