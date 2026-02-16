'use client';

import { useParams } from 'next/navigation';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { projectService } from '@/services/projects';
import { taskService } from '@/services/tasks';
import { activityService } from '@/services/activity';
import { PageHeader } from '@/components/common/PageHeader';
import { ProjectKanban } from '@/components/projects/ProjectKanban';
import { LoadingScreen } from '@/components/common/LoadingScreen';
import { DataError } from '@/components/common/DataError';
import { Input } from '@/components/forms/Input';
import { Textarea } from '@/components/forms/Textarea';
import { Select } from '@/components/forms/Select';
import { Button } from '@/components/common/Button';
import { toast } from 'sonner';
import { useForm } from 'react-hook-form';

type TaskForm = {
  title: string;
  description: string;
  priority: 'Low' | 'Medium' | 'High';
};

export default function ProjectDetailPage() {
  const params = useParams<{ id: string }>();
  const projectId = Number(params?.id);
  const form = useForm<TaskForm>({
    defaultValues: {
      title: '',
      description: '',
      priority: 'Medium',
    },
  });
  const queryClient = useQueryClient();

  const projectQuery = useQuery({
    queryKey: ['project', projectId],
    queryFn: () => projectService.detail(projectId),
    enabled: Boolean(projectId),
  });

  const tasksQuery = useQuery({
    queryKey: ['project', projectId, 'tasks'],
    queryFn: () => taskService.byProject(projectId),
    enabled: Boolean(projectId),
  });

  const activityQuery = useQuery({
    queryKey: ['project', projectId, 'activity'],
    queryFn: () => activityService.forProject(projectId),
    enabled: Boolean(projectId),
  });

  const createTask = useMutation({
    mutationFn: taskService.create,
    onSuccess: () => {
      toast.success('Task created');
      form.reset({ title: '', description: '', priority: 'Medium' });
      queryClient.invalidateQueries({
        queryKey: ['project', projectId, 'tasks'],
      });
    },
    onError: (error: Error) => toast.error(error.message),
  });

  const onSubmit = form.handleSubmit((values) => {
    if (!projectId) return;
    createTask.mutate({
      title: values.title,
      description: values.description,
      priority: values.priority,
      projectId,
    });
  });

  if (
    projectQuery.isLoading ||
    tasksQuery.isLoading ||
    !projectId
  ) {
    return <LoadingScreen message="Loading project..." />;
  }

  if (projectQuery.isError || tasksQuery.isError) {
    return <DataError message="Unable to load project." />;
  }

  const project = projectQuery.data!;
  const tasks = tasksQuery.data ?? [];
  const activity = activityQuery.data ?? [];

  return (
    <div className="space-y-6">
      <PageHeader
        title={project.name}
        description={project.description ?? 'No description provided.'}
      />

      <section className="grid gap-6 lg:grid-cols-3">
        <form
          onSubmit={onSubmit}
          className="rounded-3xl border border-slate-800 bg-slate-900/40 p-6 lg:col-span-1"
        >
          <h3 className="text-lg font-semibold text-white">Create task</h3>
          <div className="mt-4 space-y-4">
            <Input label="Title" {...form.register('title')} />
            <Textarea label="Description" rows={4} {...form.register('description')} />
            <Select label="Priority" {...form.register('priority')}>
              <option value="Low">Low</option>
              <option value="Medium">Medium</option>
              <option value="High">High</option>
            </Select>
          </div>
          <Button
            type="submit"
            className="mt-4 w-full"
            loading={createTask.isPending}
          >
            Add task
          </Button>
        </form>

        <div className="lg:col-span-2">
          <ProjectKanban tasks={tasks} />
        </div>
      </section>

      <section className="rounded-3xl border border-slate-800 bg-slate-900/40 p-6">
        <h3 className="text-lg font-semibold text-white">Activity</h3>
        <div className="mt-4 space-y-3">
          {activity.map((item) => (
            <div
              key={item.id}
              className="flex items-center justify-between rounded-2xl border border-slate-800/60 p-3 text-sm text-slate-300"
            >
              <p>
                <span className="font-semibold text-blue-300">
                  {item.actorName}
                </span>{' '}
                {item.action}
              </p>
              <span className="text-xs text-slate-500">
                {new Date(item.createdAt).toLocaleString()}
              </span>
            </div>
          ))}
          {activity.length === 0 && (
            <p className="text-sm text-slate-500">No activity yet.</p>
          )}
        </div>
      </section>
    </div>
  );
}

