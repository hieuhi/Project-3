import { describe, it, expect, vi } from 'vitest';
import { render, screen } from '@testing-library/react';
import Sidebar from '../components/Sidebar';

describe('Sidebar pending queries badge', () => {
  it('hides the badge when pendingQueryCount is 0', () => {
    const { container } = render(
      <Sidebar currentPage="dashboard" onNavigate={vi.fn()} isOpen={false} pendingQueryCount={0} />
    );
    expect(container.querySelector('.sidebar-badge')).toBeNull();
  });

  it('shows exact pending query count when positive', () => {
    render(
      <Sidebar currentPage="dashboard" onNavigate={vi.fn()} isOpen={false} pendingQueryCount={4} />
    );
    const badge = screen.getByLabelText('4 pending queries');
    expect(badge).toBeInTheDocument();
    expect(badge).toHaveTextContent('4');
  });

  it('caps badge display at 99+ when count exceeds 99', () => {
    render(
      <Sidebar currentPage="queries" onNavigate={vi.fn()} isOpen={false} pendingQueryCount={125} />
    );
    const badge = screen.getByLabelText('125 pending queries');
    expect(badge).toBeInTheDocument();
    expect(badge).toHaveTextContent('99+');
  });
});
