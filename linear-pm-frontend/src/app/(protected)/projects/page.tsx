'use client';

import { useState } from 'react';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { projectService } from '@/services/projects';
import { teamService } from '@/services/teams';
import { authService } from '@/services/auth';
import { PageHeader } from '@/components/common/PageHeader';
import { ProjectCard } from '@/components/projects/ProjectCard';
import { LoadingScreen } from '@/components/common/LoadingScreen';
import { DataError } from '@/components/common/DataError';
import { Button } from '@/components/common/Button';
import { Input } from '@/components/forms/Input';
import { Textarea } from '@/components/forms/Textarea';
import { Select } from '@/components/forms/Select';
import { useAppDispatch, useAppSelector } from '@/store/hooks';
import { setUser } from '@/store/slices/authSlice';
import { toast } from 'sonner';

export default function ProjectsPage() {
  const dispatch = useAppDispatch();
  const queryClient = useQueryClient();
  const [teamId, setTeamId] = useState('');
  const [name, setName] = useState('');
  const [description, setDescription] = useState('');
  const currentUser = useAppSelector((state) => state.auth.user);
  const accessToken = useAppSelector((state) => state.auth.accessToken);

  const projectsQuery = useQuery({
    queryKey: ['projects', 'all'],
    queryFn: () => projectService.list(),
  });

  // Get user's teams directly
  const teamsQuery = useQuery({
    queryKey: ['teams', 'my-teams'],
    queryFn: () => teamService.myTeams(),
  });

  const createMutation = useMutation({
    mutationFn: projectService.create,
    onSuccess: (project) => {
      toast.success(`Project "${project.name}" created`);
      setName('');
      setDescription('');
      setTeamId('');
      queryClient.invalidateQueries({ queryKey: ['projects'] });
    },
    onError: (error: Error) => toast.error(error.message),
  });

  const handleCreate = async () => {
    if (!teamId || !name) {
      toast.error('Team ID and name are required');
      return;
    }
    let userId = currentUser?.id;
    if (!userId) {
      if (!accessToken) {
        toast.error('You must be logged in to create a project');
        return;
      }
      try {
        const me = await authService.me();
        dispatch(setUser(me));
        userId = me.id;
      } catch {
        toast.error('Session expired. Please log in again.');
        return;
      }
    }
    createMutation.mutate({
      name,
      description,
      teamId: Number(teamId),
      leadId: userId,
    });
  };

  if (projectsQuery.isLoading) return <LoadingScreen message="Loading projects..." />;
  if (projectsQuery.isError)
    return <DataError message="Unable to load projects." onRetry={() => projectsQuery.refetch()} />;

  const projects = projectsQuery.data ?? [];

  return (
    <div className="space-y-6">
      <PageHeader
        title="Projects"
        description="Spin up initiatives, review status, and jump into detail."
        actions={
          <Button onClick={handleCreate} loading={createMutation.isPending}>
            Create project
          </Button>
        }
      />

      <div className="grid gap-4 rounded-3xl border border-slate-800 bg-slate-900/40 p-6 md:grid-cols-3">
        <div>
          <label className="mb-2 block text-sm font-medium text-slate-300">
            Team
          </label>
          <Select
            value={teamId}
            onChange={(e) => setTeamId(e.target.value)}
            className="w-full rounded-lg border border-slate-700 bg-slate-800 px-3 py-2 text-white"
          >
            <option value="">Select a team</option>
            {(teamsQuery.data ?? []).map((team) => (
              <option key={team.id} value={team.id}>
                {team.name} (ID: {team.id})
              </option>
            ))}
          </Select>
          {teamsQuery.data?.length === 0 && (
            <p className="mt-1 text-xs text-slate-500">
              No teams available. Create a team first.
            </p>
          )}
        </div>
        <Input
          label="Project name"
          placeholder="Mobile redesign"
          value={name}
          onChange={(e) => setName(e.target.value)}
        />
        <div className="md:col-span-3">
          <Textarea
            label="Description"
            placeholder="Optional summary"
            value={description}
            onChange={(e) => setDescription(e.target.value)}
          />
        </div>
      </div>

      <div className="grid gap-4 md:grid-cols-2">
        {projects.map((project) => (
          <ProjectCard key={project.id} project={project} />
        ))}
      </div>
    </div>
  );
}

