'use client';

import { useMemo } from 'react';
import { useQuery } from '@tanstack/react-query';
import { projectService } from '@/services/projects';
import { taskService } from '@/services/tasks';
import { notificationService } from '@/services/notifications';
import { activityService } from '@/services/activity';
import { StatCard } from '@/components/dashboard/StatCard';
import { TaskStatusChart } from '@/components/dashboard/TaskStatusChart';
import { ActivityList } from '@/components/dashboard/ActivityList';
import { ProjectCard } from '@/components/projects/ProjectCard';
import { PageHeader } from '@/components/common/PageHeader';
import { LoadingScreen } from '@/components/common/LoadingScreen';
import { DataError } from '@/components/common/DataError';
import { Bell, CheckCircle, FolderKanban, TimerReset } from 'lucide-react';

export default function DashboardPage() {
  const projectsQuery = useQuery({
    queryKey: ['projects', 'active'],
    queryFn: () => projectService.list('active'),
    retry: 2,
    retryDelay: 1000,
  });

  const tasksQuery = useQuery({
    queryKey: ['tasks', 'all'],
    queryFn: () => taskService.filter({}),
    retry: 2,
    retryDelay: 1000,
  });

  const notificationsQuery = useQuery({
    queryKey: ['notifications', 'unread'],
    queryFn: () => notificationService.list(true),
    retry: 2,
    retryDelay: 1000,
  });

  const activityQuery = useQuery({
    queryKey: ['activity', projectsQuery.data?.[0]?.id],
    queryFn: () =>
      activityService.forProject(projectsQuery.data?.[0]?.id ?? 0),
    enabled: Boolean(projectsQuery.data?.[0]?.id),
    retry: false,
    onError: () => {
      // Silently handle activity errors - not critical for dashboard
    },
  });

  const loading =
    projectsQuery.isLoading ||
    tasksQuery.isLoading ||
    notificationsQuery.isLoading;

  const hasError =
    projectsQuery.isError || tasksQuery.isError || notificationsQuery.isError;

  // Show more detailed error information in development
  const errorMessage = useMemo(() => {
    if (projectsQuery.isError) {
      const error = projectsQuery.error as Error;
      return `Failed to load projects: ${error.message || 'Unknown error'}`;
    }
    if (tasksQuery.isError) {
      const error = tasksQuery.error as Error;
      return `Failed to load tasks: ${error.message || 'Unknown error'}`;
    }
    if (notificationsQuery.isError) {
      const error = notificationsQuery.error as Error;
      return `Failed to load notifications: ${error.message || 'Unknown error'}`;
    }
    return 'Unable to load dashboard. Please verify the backend API is running on http://localhost:5037';
  }, [projectsQuery.isError, tasksQuery.isError, notificationsQuery.isError, projectsQuery.error, tasksQuery.error, notificationsQuery.error]);

  const stats = useMemo(() => {
    const projects = projectsQuery.data ?? [];
    const tasks = tasksQuery.data ?? [];

    const completed = tasks.filter((task) => task.status === 'Done').length;
    const inProgress = tasks.filter(
      (task) => task.status === 'InProgress'
    ).length;
    const overdue = tasks
      .filter((task) => task.deadline)
      .filter((task) => new Date(task.deadline!) < new Date()).length;

    return {
      projects: projects.length,
      completed,
      inProgress,
      overdue,
    };
  }, [projectsQuery.data, tasksQuery.data]);

  const chartData = useMemo(() => {
    const tasks = tasksQuery.data ?? [];
    return ['Todo', 'InProgress', 'Done'].map((status) => ({
      label: status,
      value: tasks.filter((task) => task.status === status).length,
    }));
  }, [tasksQuery.data]);

  if (loading) return <LoadingScreen message="Loading workspace..." />;
  if (hasError)
    return (
      <DataError 
        message={errorMessage} 
        onRetry={() => {
          projectsQuery.refetch();
          tasksQuery.refetch();
          notificationsQuery.refetch();
        }}
      />
    );

  return (
    <div className="space-y-6">
      <PageHeader
        title="Mission control"
        description="Track progress, unblock work, and keep teams aligned."
      />

      <section className="grid gap-4 md:grid-cols-2 lg:grid-cols-4">
        <StatCard
          label="Active projects"
          value={stats.projects}
          change="Based on your team membership"
          icon={<FolderKanban size={18} />}
        />
        <StatCard
          label="Tasks in progress"
          value={stats.inProgress}
          change="Work currently being executed"
          icon={<TimerReset size={18} />}
        />
        <StatCard
          label="Done this week"
          value={stats.completed}
          change="Marked as shipped"
          icon={<CheckCircle size={18} />}
          variant="success"
        />
        <StatCard
          label="Unread alerts"
          value={notificationsQuery.data?.length ?? 0}
          change="Notifications waiting for you"
          icon={<Bell size={18} />}
          variant="warning"
        />
      </section>

      <section className="grid gap-6 lg:grid-cols-2">
        <TaskStatusChart data={chartData} />
        <ActivityList items={activityQuery.data ?? []} />
      </section>

      <section className="space-y-4">
        <div className="flex items-center justify-between">
          <h3 className="text-lg font-semibold text-white">
            Priority projects
          </h3>
        </div>
        <div className="grid gap-4 md:grid-cols-2">
          {(projectsQuery.data ?? []).slice(0, 4).map((project) => (
            <ProjectCard key={project.id} project={project} />
          ))}
        </div>
      </section>
    </div>
  );
}


