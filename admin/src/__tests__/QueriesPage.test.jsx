import { describe, it, expect, vi, beforeEach } from 'vitest';
import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';

const mockGetAll = vi.fn();
const mockReply = vi.fn();

vi.mock('../services/queryService', () => ({
  getAll: (...args) => mockGetAll(...args),
  reply: (...args) => mockReply(...args),
}));

import QueriesPage from '../pages/QueriesPage';

const SAMPLE_QUERIES = [
  {
    id: 1,
    username: 'alice',
    email: 'alice@test.local',
    subject: 'Heritage Site Information',
    message: 'What are the opening hours?',
    status: 0,
    createdAt: '2026-12-01T10:00:00Z',
  },
  {
    id: 2,
    username: 'bob',
    email: 'bob@test.local',
    subject: 'Upcoming Events & Programmes',
    message: 'When is the next walk?',
    status: 2,
    createdAt: '2026-12-02T10:00:00Z',
  },
];

describe('QueriesPage', () => {
  beforeEach(() => {
    vi.clearAllMocks();
    mockGetAll.mockResolvedValue(SAMPLE_QUERIES);
  });

  it('renders loaded queries and filters dynamically by search text and topic', async () => {
    const user = userEvent.setup();
    const onQueriesChanged = vi.fn();
    render(<QueriesPage onQueriesChanged={onQueriesChanged} />);

    expect(await screen.findByText('alice')).toBeInTheDocument();
    expect(screen.getByText('bob')).toBeInTheDocument();
    expect(onQueriesChanged).toHaveBeenCalled();

    // Search filters down to bob only
    const searchInput = screen.getByPlaceholderText('Search by topic, sender, email...');
    await user.type(searchInput, 'bob');

    await waitFor(() => {
      expect(screen.queryByText('alice')).not.toBeInTheDocument();
      expect(screen.getByText('bob')).toBeInTheDocument();
    });

    // Clear search and verify topic filter works
    await user.clear(searchInput);
    expect(await screen.findByText('alice')).toBeInTheDocument();

    const topicCombo = screen.getAllByRole('combobox')[0];
    await user.click(topicCombo);
    const option = await screen.findByTitle('Heritage Site Information');
    await user.click(option);

    await waitFor(() => {
      expect(screen.getByText('alice')).toBeInTheDocument();
      expect(screen.queryByText('bob')).not.toBeInTheDocument();
    });
  });
});
