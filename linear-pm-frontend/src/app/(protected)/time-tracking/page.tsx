'use client';

import { useState } from 'react';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { taskService } from '@/services/tasks';
import { timeTrackingService } from '@/services/time-tracking';
import { PageHeader } from '@/components/common/PageHeader';
import { LoadingScreen } from '@/components/common/LoadingScreen';
import { DataError } from '@/components/common/DataError';
import { TimerPanel } from '@/components/time/TimerPanel';
import { Button } from '@/components/common/Button';
import { formatDateTime } from '@/lib/utils';
import { toast } from 'sonner';

export default function TimeTrackingPage() {
  const queryClient = useQueryClient();
  const [activeTaskId, setActiveTaskId] = useState<number | null>(null);

  const tasksQuery = useQuery({
    queryKey: ['tasks', 'trackable'],
    // Fetch all accessible tasks; we'll filter out Done locally
    queryFn: () => taskService.filter({}),
  });

  const statusQuery = useQuery({
    queryKey: ['timer', activeTaskId],
    queryFn: () => timeTrackingService.status(activeTaskId!),
    enabled: activeTaskId !== null,
    refetchInterval: activeTaskId ? 5000 : false,
  });

  const startMutation = useMutation({
    mutationFn: timeTrackingService.start,
    onSuccess: (_, taskId) => {
      toast.success('Timer started');
      setActiveTaskId(taskId);
      queryClient.invalidateQueries({ queryKey: ['timer', taskId] });
    },
    onError: (error: Error) => toast.error(error.message),
  });

  const pauseMutation = useMutation({
    mutationFn: timeTrackingService.pause,
    onSuccess: () => {
      toast.message('Timer paused');
      queryClient.invalidateQueries({ queryKey: ['timer', activeTaskId] });
    },
    onError: (error: Error) => toast.error(error.message),
  });

  const stopMutation = useMutation({
    mutationFn: timeTrackingService.stop,
    onSuccess: () => {
      toast.success('Timer stopped');
      setActiveTaskId(null);
    },
    onError: (error: Error) => toast.error(error.message),
  });

  if (tasksQuery.isLoading) return <LoadingScreen message="Loading tasks..." />;
  if (tasksQuery.isError)
    return (
      <DataError
        message="Unable to load tasks."
        onRetry={() => tasksQuery.refetch()}
      />
    );

  const tasks = tasksQuery.data ?? [];
  // Show Todo + InProgress; hide Done
  const taskOptions = tasks.filter((task) => task.status !== 'Done');
  const currentTask =
    taskOptions.find((task) => task.id === activeTaskId) ?? taskOptions[0];

  return (
    <div className="space-y-6">
      <PageHeader
        title="Time tracking"
        description="Capture accurate effort across initiatives."
      />

      {currentTask ? (
        <TimerPanel
          task={currentTask}
          status={statusQuery.data}
          onStart={() => startMutation.mutate(currentTask.id)}
          onPause={() => activeTaskId && pauseMutation.mutate(activeTaskId)}
          onStop={() => activeTaskId && stopMutation.mutate(activeTaskId)}
        />
      ) : (
        <p className="rounded-3xl border border-slate-800 bg-slate-900/40 p-6 text-center text-sm text-slate-400">
          No tasks ready to track. Move a task to In Progress to begin.
        </p>
      )}

      <section className="rounded-3xl border border-slate-800 bg-slate-900/40 p-6">
        <h3 className="text-lg font-semibold text-white">Trackable tasks</h3>
        <div className="mt-4 space-y-3">
          {taskOptions.map((task) => (
            <div
              key={task.id}
              className="flex flex-col gap-3 rounded-2xl border border-slate-800/70 p-4 md:flex-row md:items-center md:justify-between"
            >
              <div>
                <p className="text-sm font-semibold text-white">{task.title}</p>
                <p className="text-xs text-slate-500">
                  Deadline {formatDateTime(task.deadline)}
                </p>
              </div>
              <Button
                variant="secondary"
                onClick={() => setActiveTaskId(task.id)}
              >
                Focus
              </Button>
            </div>
          ))}
          {taskOptions.length === 0 && (
            <p className="text-sm text-slate-500">
              No work currently in progress.
            </p>
          )}
        </div>
      </section>
    </div>
  );
}




