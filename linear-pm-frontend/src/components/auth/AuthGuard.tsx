'use client';

import { ReactNode, useEffect } from 'react';
import { useRouter } from 'next/navigation';
import { useQuery } from '@tanstack/react-query';
import { authService } from '@/services/auth';
import { useAppDispatch, useAppSelector } from '@/store/hooks';
import { clearAuth, setUser } from '@/store/slices/authSlice';
import { LoadingScreen } from '@/components/common/LoadingScreen';

type Props = {
  children: ReactNode;
};

export const AuthGuard = ({ children }: Props) => {
  const router = useRouter();
  const dispatch = useAppDispatch();
  const { accessToken, user, hydrated } = useAppSelector(
    (state) => state.auth
  );

  const { isFetching } = useQuery({
    queryKey: ['me'],
    queryFn: authService.me,
    enabled: Boolean(accessToken) && !user,
    retry: false,
    onSuccess: (profile) => dispatch(setUser(profile)),
    onError: () => {
      dispatch(clearAuth());
      router.replace('/login');
    },
  });

  useEffect(() => {
    if (hydrated && !accessToken) {
      router.replace('/login');
    }
  }, [accessToken, hydrated, router]);

  if (!hydrated || !accessToken || isFetching) {
    return <LoadingScreen message="Preparing your workspace..." />;
  }

  return <>{children}</>;
};







