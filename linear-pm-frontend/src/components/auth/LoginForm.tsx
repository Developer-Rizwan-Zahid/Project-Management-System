'use client';

import { useRouter } from 'next/navigation';
import { useForm } from 'react-hook-form';
import { z } from 'zod';
import { zodResolver } from '@hookform/resolvers/zod';
import { useMutation } from '@tanstack/react-query';
import { authService } from '@/services/auth';
import { Input } from '@/components/forms/Input';
import { Button } from '@/components/common/Button';
import { useAppDispatch } from '@/store/hooks';
import { setCredentials, setUser } from '@/store/slices/authSlice';
import { toast } from 'sonner';

const schema = z.object({
  email: z.string().email('Valid email required'),
  password: z.string().min(6, 'Minimum 6 characters'),
});

type FormValues = z.infer<typeof schema>;

export const LoginForm = () => {
  const router = useRouter();
  const dispatch = useAppDispatch();
  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm<FormValues>({
    resolver: zodResolver(schema),
  });

  const mutation = useMutation({
    mutationFn: authService.login,
    onSuccess: async (payload) => {
      dispatch(
        setCredentials({
          accessToken: payload.token,
          refreshToken: payload.refreshToken,
        })
      );
      try {
        const me = await authService.me();
        dispatch(setUser(me));
      } catch {
        // ignore profile load errors
      }
      toast.success(`Welcome back, ${payload.name}`);
      router.replace('/dashboard');
    },
    onError: (error: Error) => {
      toast.error(error.message);
    },
  });

  const onSubmit = (values: FormValues) => {
    mutation.mutate(values);
  };

  return (
    <form onSubmit={handleSubmit(onSubmit)} className="space-y-5">
      <Input label="Email" type="email" placeholder="you@work.com" {...register('email')} error={errors.email?.message} />
      <Input label="Password" type="password" placeholder="••••••••" {...register('password')} error={errors.password?.message} />
      <Button type="submit" className="w-full" loading={mutation.isPending}>
        Sign in
      </Button>
    </form>
  );
};







