'use client';

import { useRouter } from 'next/navigation';
import { useForm } from 'react-hook-form';
import { z } from 'zod';
import { zodResolver } from '@hookform/resolvers/zod';
import { useMutation } from '@tanstack/react-query';
import { authService } from '@/services/auth';
import { Input } from '@/components/forms/Input';
import { Button } from '@/components/common/Button';
import { toast } from 'sonner';

const schema = z
  .object({
    name: z.string().min(2, 'Name is required'),
    email: z.string().email('Valid email required'),
    password: z.string().min(6, 'Minimum 6 characters'),
    confirm: z.string(),
  })
  .refine((data) => data.password === data.confirm, {
    path: ['confirm'],
    message: 'Passwords do not match',
  });

type FormValues = z.infer<typeof schema>;

export const RegisterForm = () => {
  const router = useRouter();
  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm<FormValues>({
    resolver: zodResolver(schema),
  });

  const mutation = useMutation({
    mutationFn: authService.register,
    onSuccess: () => {
      toast.success('Account created. Please sign in.');
      router.push('/login');
    },
    onError: (error: Error) => toast.error(error.message),
  });

  const onSubmit = (values: FormValues) => {
    mutation.mutate({
      name: values.name,
      email: values.email,
      password: values.password,
    });
  };

  return (
    <form onSubmit={handleSubmit(onSubmit)} className="space-y-5">
      <Input label="Full name" placeholder="Alex Rivera" {...register('name')} error={errors.name?.message} />
      <Input label="Email" type="email" placeholder="you@work.com" {...register('email')} error={errors.email?.message} />
      <Input label="Password" type="password" placeholder="••••••••" {...register('password')} error={errors.password?.message} />
      <Input label="Confirm password" type="password" placeholder="••••••••" {...register('confirm')} error={errors.confirm?.message} />
      <Button type="submit" className="w-full" loading={mutation.isPending}>
        Create account
      </Button>
    </form>
  );
};







