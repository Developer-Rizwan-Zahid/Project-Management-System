import { http } from '@/lib/http';
import type { Notification } from '@/types';

export const notificationService = {
  list: (unreadOnly?: boolean) =>
    http<Notification[]>(`/notifications${unreadOnly ? '?unreadOnly=true' : ''}`),
  markRead: (id: number) =>
    http<{ message: string }>(`/notifications/${id}/read`, {
      method: 'PATCH',
    }),
  remove: (id: number) =>
    http<{ message: string }>(`/notifications/${id}`, {
      method: 'DELETE',
    }),
};







