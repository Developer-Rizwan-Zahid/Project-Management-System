import { http } from '@/lib/http';
import type { TimeEntry, TimerStatus } from '@/types';

export const timeTrackingService = {
  status: (taskId: number) => http<TimerStatus>(`/tasks/${taskId}/timer`),
  start: (taskId: number) =>
    http<TimerStatus>(`/tasks/${taskId}/timer/start`, { method: 'POST' }),
  pause: (taskId: number) =>
    http<TimerStatus>(`/tasks/${taskId}/timer/pause`, { method: 'POST' }),
  stop: (taskId: number) =>
    http<TimerStatus>(`/tasks/${taskId}/timer/stop`, { method: 'POST' }),
  heartbeat: (taskId: number) =>
    http<{ message: string }>(`/tasks/${taskId}/timer/heartbeat`, {
      method: 'POST',
    }),
  entries: (taskId: number, userId?: number) =>
    http<TimeEntry[]>(
      `/tasks/${taskId}/time-entries${
        userId ? `?userId=${userId}` : ''
      }`
    ),
};







