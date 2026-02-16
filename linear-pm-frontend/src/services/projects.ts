// projects.ts
import { http } from '@/lib/http';
import type { Project } from '@/types';

export type CreateProjectPayload = {
  name: string;
  description?: string;
  teamId: number;
  leadId: number;
};

export type UpdateProjectPayload = {
  name?: string;
  description?: string;
  teamId?: number;
};

export const projectService = {
  list: (status?: string) => {
    const query = status ? `?status=${status}` : '';
    return http<Project[]>(`/projects/filter${query}`);
  },
  create: (payload: CreateProjectPayload) =>
    http<Project>('/projects', { method: 'POST', body: JSON.stringify(payload) }),
  detail: (projectId: number) => http<Project>(`/projects/${projectId}`),
  update: (projectId: number, payload: UpdateProjectPayload) =>
    http<Project>(`/projects/${projectId}`, { method: 'PATCH', body: JSON.stringify(payload) }),
  delete: (projectId: number) =>
    http<{ message: string }>(`/projects/${projectId}`, { method: 'DELETE' }),
  archive: (projectId: number) =>
    http<{ message: string }>(`/projects/${projectId}/archive`, { method: 'PATCH' }),
  restore: (projectId: number) =>
    http<{ message: string }>(`/projects/${projectId}/restore`, { method: 'PATCH' }),
};
