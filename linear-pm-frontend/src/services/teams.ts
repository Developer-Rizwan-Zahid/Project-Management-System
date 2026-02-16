import { http } from '@/lib/http';
import type { Team, User } from '@/types';

export type CreateTeamPayload = {
  name: string;
};

export type UpdateTeamPayload = {
  name: string;
};

export type AddMemberPayload = {
  email: string;
};

export const teamService = {
  create: (payload: CreateTeamPayload) =>
    http<Team>('/teams', {
      method: 'POST',
      body: JSON.stringify(payload),
    }),
  myTeams: () => http<Team[]>('/teams/my-teams'),
  detail: (teamId: number) => http<Team>(`/teams/${teamId}`),
  update: (teamId: number, payload: UpdateTeamPayload) =>
    http<Team>(`/teams/${teamId}`, {
      method: 'PATCH',
      body: JSON.stringify(payload),
    }),
  archive: (teamId: number) =>
    http<{ message: string }>(`/teams/${teamId}`, { method: 'DELETE' }),
  members: (teamId: number) => http<User[]>(`/teams/${teamId}/members`),
  addMember: (teamId: number, payload: AddMemberPayload) =>
    http<{ message: string }>(`/teams/${teamId}/members`, {
      method: 'POST',
      body: JSON.stringify(payload),
    }),
  removeMember: (teamId: number, userId: number) =>
    http<{ message: string }>(`/teams/${teamId}/members/${userId}`, {
      method: 'DELETE',
    }),
};


