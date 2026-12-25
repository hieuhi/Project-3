import { describe, it, expect, vi, beforeEach } from 'vitest';
import { render, screen, waitFor, within } from '@testing-library/react';
import userEvent from '@testing-library/user-event';

const mockGetMembers = vi.fn();
const mockUpdateMemberStatus = vi.fn();

vi.mock('../services/memberService', () => ({
  getMembers: (...args) => mockGetMembers(...args),
  updateMemberStatus: (...args) => mockUpdateMemberStatus(...args),
}));

import MembersPage from '../pages/MembersPage';

const SAMPLE_MEMBERS = [
  {
    id: 11,
    username: 'alice',
    fullName: 'Alice Tester',
    email: 'alice@test.local',
    phoneNumber: '0912345678',
    occupation: 'Historian',
    isActive: true,
    createdAt: '2026-12-01T10:00:00Z',
  },
  {
    id: 12,
    username: 'bob',
    fullName: 'Bob Locked',
    email: 'bob@test.local',
    phoneNumber: '0987654321',
    occupation: 'Student',
    isActive: false,
    createdAt: '2026-12-02T10:00:00Z',
  },
];

describe('MembersPage', () => {
  beforeEach(() => {
    vi.clearAllMocks();
    mockGetMembers.mockResolvedValue(SAMPLE_MEMBERS);
    mockUpdateMemberStatus.mockResolvedValue({ message: 'Updated' });
  });

  it('displays Active/Locked statuses and confirms Lock action for active member', async () => {
    const user = userEvent.setup();
    render(<MembersPage />);

    expect(await screen.findByText('alice')).toBeInTheDocument();
    expect(screen.getByText('bob')).toBeInTheDocument();
    expect(screen.getByText('Active')).toBeInTheDocument();
    expect(screen.getByText('Locked')).toBeInTheDocument();

    const aliceRow = screen.getByText('alice').closest('tr');
    const lockButton = within(aliceRow).getByRole('button', { name: /Lock/i });
    await user.click(lockButton);

    expect(await screen.findByText('Lock this account?')).toBeInTheDocument();
    await user.click(screen.getByRole('button', { name: /Confirm/i }));

    await waitFor(() => {
      expect(mockUpdateMemberStatus).toHaveBeenCalledWith(11, false);
    });
  });
});
