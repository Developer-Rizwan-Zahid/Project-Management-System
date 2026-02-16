'use client';

import { useEffect } from 'react';
import { useForm } from 'react-hook-form';
import { useMutation } from '@tanstack/react-query';
import { PageHeader } from '@/components/common/PageHeader';
import { Input } from '@/components/forms/Input';
import { Textarea } from '@/components/forms/Textarea';
import { Button } from '@/components/common/Button';
import { useAppDispatch, useAppSelector } from '@/store/hooks';
import { userService } from '@/services/users';
import { setUser } from '@/store/slices/authSlice';
import { toast } from 'sonner';

type FormValues = {
  name: string;
  bio: string;
};

export default function SettingsPage() {
  const dispatch = useAppDispatch();
  const user = useAppSelector((state) => state.auth.user);
  const form = useForm<FormValues>({
    defaultValues: {
      name: user?.name ?? '',
      bio: user?.bio ?? '',
    },
  });

  useEffect(() => {
    if (user) {
      form.reset({
        name: user.name ?? '',
        bio: user.bio ?? '',
      });
    }
  }, [user, form]);

  const mutation = useMutation({
    mutationFn: (values: FormValues) => userService.update(user!.id, values),
    onSuccess: (updated) => {
      dispatch(setUser(updated));
      toast.success('Profile updated');
    },
    onError: (error: Error) => toast.error(error.message),
  });

  const onSubmit = form.handleSubmit((values) => {
    if (!user) return;
    mutation.mutate(values);
  });

  return (
    <div className="space-y-6">
      <PageHeader
        title="Settings"
        description="Manage your personal profile and presence."
      />

      <form
        onSubmit={onSubmit}
        className="rounded-3xl border border-slate-800 bg-slate-900/40 p-6 space-y-4"
      >
        <Input label="Full name" {...form.register('name')} />
        <Textarea
          label="Bio"
          rows={4}
          placeholder="Tell your team about yourself"
          {...form.register('bio')}
        />
        <Button type="submit" loading={mutation.isPending}>
          Save changes
        </Button>
      </form>
    </div>
  );
}







