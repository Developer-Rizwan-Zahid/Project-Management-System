import { http } from '@/lib/http';
import type { User } from '@/types';

export type UpdateUserPayload = {
  name?: string;
  bio?: string;
};

export const userService = {
  get: (id: number) => http<User>(`/users/${id}`),
  update: (id: number, payload: UpdateUserPayload) =>
    http<User>(`/users/${id}`, {
      method: 'PUT',
      body: JSON.stringify(payload),
    }),
};







