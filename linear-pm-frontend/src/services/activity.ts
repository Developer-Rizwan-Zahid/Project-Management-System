import { http } from '@/lib/http';
import type { ActivityLog } from '@/types';

export const activityService = {
  forProject: (projectId: number) =>
    http<ActivityLog[]>(`/projects/${projectId}/activity`),
  forTask: (taskId: number) =>
    http<ActivityLog[]>(`/tasks/${taskId}/activity`),
};







