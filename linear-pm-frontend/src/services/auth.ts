import { http } from '@/lib/http';
import type { AuthResponse, User } from '@/types';

export type LoginPayload = {
  email: string;
  password: string;
};

export type RegisterPayload = {
  name: string;
  email: string;
  password: string;
};

export const authService = {
  login: (payload: LoginPayload) =>
    http<AuthResponse>('/auth/login', {
      method: 'POST',
      body: JSON.stringify(payload),
      requiresAuth: false,
    }),
  register: (payload: RegisterPayload) =>
    http<AuthResponse>('/auth/register', {
      method: 'POST',
      body: JSON.stringify(payload),
      requiresAuth: false,
    }),
  me: () => http<User>('/auth/me'),
  refresh: (refreshToken: string) =>
    http<AuthResponse>('/auth/refresh-token', {
      method: 'POST',
      body: JSON.stringify({ refreshToken }),
      requiresAuth: false,
    }),
  logout: (refreshToken: string) =>
    http<{ message: string }>('/auth/logout', {
      method: 'POST',
      body: JSON.stringify({ refreshToken }),
    }),
};


