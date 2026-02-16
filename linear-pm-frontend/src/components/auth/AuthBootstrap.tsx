'use client';

import { useEffect } from 'react';
import { useAppDispatch, useAppSelector } from '@/store/hooks';
import { authStorage } from '@/lib/auth-storage';
import { hydrate, markHydrated } from '@/store/slices/authSlice';

const STORAGE_KEY = 'linear-pm/auth';

export const AuthBootstrap = () => {
  const dispatch = useAppDispatch();
  const auth = useAppSelector((state) => state.auth);

  useEffect(() => {
    if (typeof window === 'undefined') return;
    const stored = window.localStorage.getItem(STORAGE_KEY);
    if (stored) {
      try {
        const parsed = JSON.parse(stored);
        dispatch(
          hydrate({
            accessToken: parsed.accessToken,
            refreshToken: parsed.refreshToken,
            user: parsed.user,
          })
        );
        authStorage.set({
          accessToken: parsed.accessToken,
          refreshToken: parsed.refreshToken,
        });
        return;
      } catch {
        window.localStorage.removeItem(STORAGE_KEY);
      }
    }
    dispatch(markHydrated());
  }, [dispatch]);

  useEffect(() => {
    if (!auth.hydrated || typeof window === 'undefined') return;

    if (auth.accessToken) {
      window.localStorage.setItem(
        STORAGE_KEY,
        JSON.stringify({
          accessToken: auth.accessToken,
          refreshToken: auth.refreshToken,
          user: auth.user,
        })
      );
    } else {
      window.localStorage.removeItem(STORAGE_KEY);
    }

    authStorage.set({
      accessToken: auth.accessToken,
      refreshToken: auth.refreshToken,
    });
  }, [
    auth.accessToken,
    auth.refreshToken,
    auth.user,
    auth.hydrated,
  ]);

  return null;
};







