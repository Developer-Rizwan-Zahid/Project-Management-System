'use client';

import { useState } from 'react';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { teamService } from '@/services/teams';
import { PageHeader } from '@/components/common/PageHeader';
import { Input } from '@/components/forms/Input';
import { Button } from '@/components/common/Button';
import { LoadingScreen } from '@/components/common/LoadingScreen';
import { DataError } from '@/components/common/DataError';
import { toast } from 'sonner';
import type { Team, User } from '@/types';

/* ---------------------------------------------
   Team Members Component
---------------------------------------------- */
function TeamMembers({
  teamId,
  removeMemberMutation,
  addMemberMutation,
}: {
  teamId: number;
  removeMemberMutation: any; // FIXED
  addMemberMutation: any; // FIXED
}) {
  const [memberEmail, setMemberEmail] = useState('');

  const membersQuery = useQuery({
    queryKey: ['team', teamId, 'members'],
    queryFn: () => teamService.members(teamId),
  });

  const members = membersQuery.data ?? [];

  return (
    <div className="mt-4 space-y-2 border-t border-slate-700 pt-3">
      {membersQuery.isLoading && <p>Loading members...</p>}
      {membersQuery.isError && (
        <p className="text-red-500">Failed to load members.</p>
      )}

      {members.map((member: User) => (
        <div
          key={member.id}
          className="flex items-center justify-between rounded-xl bg-slate-800 p-2"
        >
          <span>
            {member.name} ({member.email})
          </span>
          <Button
            variant="danger"
            onClick={() =>
              removeMemberMutation.mutate({
                teamId,
                userId: member.id,
              })
            }
          >
            Remove
          </Button>
        </div>
      ))}

      {/* Add member */}
      <div className="flex gap-2 mt-2">
        <Input
          placeholder="Enter email"
          value={memberEmail}
          onChange={(e) => setMemberEmail(e.target.value)}
        />
        <Button
          onClick={() =>
            memberEmail &&
            addMemberMutation.mutate({ teamId, email: memberEmail })
          }
          loading={addMemberMutation.isPending}
        >
          Add
        </Button>
      </div>
    </div>
  );
}

/* ---------------------------------------------
   Main Page
---------------------------------------------- */

export default function TeamsPage() {
  const queryClient = useQueryClient();
  const [name, setName] = useState('');
  const [expandedTeamId, setExpandedTeamId] = useState<number | null>(null);

  // Fetch my teams
  const teamsQuery = useQuery({
    queryKey: ['teams', 'my'],
    queryFn: () => teamService.myTeams(),
  });

  // Create team
  const createMutation = useMutation({
    mutationFn: teamService.create,
    onSuccess: () => {
      toast.success('Team created');
      setName('');
      queryClient.invalidateQueries({ queryKey: ['teams', 'my'] });
    },
    onError: (error: Error) => toast.error(error.message),
  });

  // Add member
  const addMemberMutation = useMutation({
    mutationFn: ({ teamId, email }: { teamId: number; email: string }) =>
      teamService.addMember(teamId, { email }),
    onSuccess: (_, { teamId }) => {
      toast.success('Member added');
      queryClient.invalidateQueries({ queryKey: ['team', teamId, 'members'] });
    },
    onError: (error: Error) => toast.error(error.message),
  });

  // Remove member
  const removeMemberMutation = useMutation({
    mutationFn: ({ teamId, userId }: { teamId: number; userId: number }) =>
      teamService.removeMember(teamId, userId),
    onSuccess: (_, { teamId }) => {
      toast.success('Member removed');
      queryClient.invalidateQueries({ queryKey: ['team', teamId, 'members'] });
    },
    onError: (error: Error) => toast.error(error.message),
  });

  if (teamsQuery.isLoading)
    return <LoadingScreen message="Loading teams..." />;

  if (teamsQuery.isError)
    return (
      <DataError
        message="Unable to load teams."
        onRetry={() => teamsQuery.refetch()}
      />
    );

  const teams = teamsQuery.data ?? [];

  return (
    <div className="space-y-6">
      {/* Page Header */}
      <PageHeader
        title="Teams"
        description="Organize collaborators and manage membership."
        actions={
          <Button
            onClick={() => name && createMutation.mutate({ name })}
            loading={createMutation.isPending}
          >
            Create team
          </Button>
        }
      />

      {/* Create team input */}
      <div className="rounded-3xl border border-slate-800 bg-slate-900/40 p-6">
        <Input
          label="Team name"
          placeholder="Design Guild"
          value={name}
          onChange={(e) => setName(e.target.value)}
        />
      </div>

      {/* Teams list */}
      <div className="space-y-4">
        {teams.map((team: Team) => {
          const isExpanded = expandedTeamId === team.id;

          return (
            <div
              key={team.id}
              className="rounded-3xl border border-slate-800 bg-slate-900/40 p-5"
            >
              <div className="flex items-center justify-between">
                <div>
                  <p className="text-xs uppercase tracking-wide text-slate-500">
                    Team #{team.id}
                  </p>
                  <h3 className="text-xl font-semibold text-white">
                    {team.name}
                  </h3>
                  <p className="mt-1 text-sm text-slate-400">
                    Members: {team.members?.length ?? '—'}
                  </p>
                </div>
                <Button
                  variant="secondary"
                  onClick={() =>
                    setExpandedTeamId(isExpanded ? null : team.id)
                  }
                >
                  {isExpanded ? 'Hide Members' : 'Show Members'}
                </Button>
              </div>

              {/* Members section */}
              {isExpanded && (
                <TeamMembers
                  teamId={team.id}
                  removeMemberMutation={removeMemberMutation}
                  addMemberMutation={addMemberMutation}
                />
              )}
            </div>
          );
        })}

        {teams.length === 0 && (
          <p className="rounded-3xl border border-dashed border-slate-800 p-6 text-center text-sm text-slate-500">
            No teams detected from your projects yet.
          </p>
        )}
      </div>
    </div>
  );
}
