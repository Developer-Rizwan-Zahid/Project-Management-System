import { http } from '@/lib/http';
import type { Comment } from '@/types';

export type CreateCommentPayload = {
  content: string;
};

export type UpdateCommentPayload = {
  content: string;
};

export const commentService = {
  list: (taskId: number) => http<Comment[]>(`/tasks/${taskId}/comments`),
  create: (taskId: number, payload: CreateCommentPayload) =>
    http<Comment>(`/tasks/${taskId}/comments`, {
      method: 'POST',
      body: JSON.stringify(payload),
    }),
  update: (commentId: number, payload: UpdateCommentPayload) =>
    http<Comment>(`/comments/${commentId}`, {
      method: 'PATCH',
      body: JSON.stringify(payload),
    }),
  remove: (commentId: number) =>
    http<{ message: string }>(`/comments/${commentId}`, {
      method: 'DELETE',
    }),
};







