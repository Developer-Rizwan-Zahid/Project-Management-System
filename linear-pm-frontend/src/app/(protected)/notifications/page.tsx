'use client';

import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { notificationService } from '@/services/notifications';
import { PageHeader } from '@/components/common/PageHeader';
import { NotificationList } from '@/components/notifications/NotificationList';
import { LoadingScreen } from '@/components/common/LoadingScreen';
import { DataError } from '@/components/common/DataError';
import { toast } from 'sonner';

export default function NotificationsPage() {
  const queryClient = useQueryClient();
  const notificationsQuery = useQuery({
    queryKey: ['notifications', 'all'],
    queryFn: () => notificationService.list(false),
  });

  const markReadMutation = useMutation({
    mutationFn: notificationService.markRead,
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['notifications'] }),
    onError: (error: Error) => toast.error(error.message),
  });

  const deleteMutation = useMutation({
    mutationFn: notificationService.remove,
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['notifications'] }),
    onError: (error: Error) => toast.error(error.message),
  });

  if (notificationsQuery.isLoading) return <LoadingScreen message="Loading notifications..." />;
  if (notificationsQuery.isError) return <DataError message="Unable to load notifications." />;

  return (
    <div className="space-y-6">
      <PageHeader
        title="Notifications"
        description="Signals from across your workspace."
      />
      <NotificationList
        data={notificationsQuery.data ?? []}
        onMarkRead={(id) => markReadMutation.mutate(id)}
        onDelete={(id) => deleteMutation.mutate(id)}
      />
    </div>
  );
}







