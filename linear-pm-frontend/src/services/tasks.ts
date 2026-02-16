import { http } from '@/lib/http';
import type { Task } from '@/types';

export type CreateTaskPayload = {
  title: string;
  description?: string;
  projectId: number;
  assigneeId?: number;
  priority?: string;
  deadline?: string;
};

export type UpdateTaskPayload = {
  title?: string;
  description?: string;
  priority?: string;
  deadline?: string;
};

export const taskService = {
  create: (payload: CreateTaskPayload) =>
    http<Task>('/tasks', {
      method: 'POST',
      body: JSON.stringify(payload),
    }),
  byProject: (projectId: number) =>
    http<Task[]>(`/tasks/project/${projectId}`),
  detail: (taskId: number) => http<Task>(`/tasks/${taskId}`),
  update: (taskId: number, payload: UpdateTaskPayload) =>
    http<Task>(`/tasks/${taskId}`, {
      method: 'PATCH',
      body: JSON.stringify(payload),
    }),
  changeStatus: (taskId: number, status: string) =>
    http<Task>(`/tasks/${taskId}/status`, {
      method: 'PATCH',
      body: JSON.stringify({ status }),
    }),
  changeAssignee: (taskId: number, assigneeId?: number) =>
    http<Task>(`/tasks/${taskId}/assignee`, {
      method: 'PATCH',
      body: JSON.stringify({ assigneeId }),
    }),
  moveProject: (taskId: number, projectId: number) =>
    http<Task>(`/tasks/${taskId}/project`, {
      method: 'PATCH',
      body: JSON.stringify({ projectId }),
    }),
  archive: (taskId: number) =>
    http<Task>(`/tasks/${taskId}/archive`, { method: 'PATCH' }),
  restore: (taskId: number) =>
    http<Task>(`/tasks/${taskId}/restore`, { method: 'PATCH' }),
  remove: (taskId: number) =>
    http<{ message: string }>(`/tasks/${taskId}`, { method: 'DELETE' }),
  filter: (params: {
    status?: string;
    priority?: string;
    assignee?: number;
    projectId?: number;
  }) => {
    const query = new URLSearchParams();
    if (params.status) query.set('status', params.status);
    if (params.priority) query.set('priority', params.priority);
    if (params.assignee) query.set('assignee', String(params.assignee));
    if (params.projectId) query.set('projectId', String(params.projectId));
    const suffix = query.toString() ? `?${query.toString()}` : '';
    return http<Task[]>(`/tasks/filter${suffix}`);
  },
};







