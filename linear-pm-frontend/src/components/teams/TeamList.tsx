'use client';

import { useState } from 'react';
import { useMutation, useQuery } from '@tanstack/react-query';
import type { Team, User } from '@/types';
import { teamService, AddMemberPayload } from '@/services/teams';
import { formatDateTime } from '@/lib/utils';
import { Users, Plus, X } from 'lucide-react';
import { Input } from '@/components/forms/Input';
import { Button } from '@/components/common/Button';
import { toast } from 'sonner';

type Props = {
  teams: Team[];
};

export const TeamList = ({ teams }: Props) => {
  return (
    <div className="grid gap-4 md:grid-cols-2">
      {teams.map((team) => (
        <TeamCard key={team.id} team={team} />
      ))}

      {teams.length === 0 && (
        <p className="rounded-3xl border border-dashed border-slate-800 p-6 text-center text-sm text-slate-500">
          No teams detected from your projects yet.
        </p>
      )}
    </div>
  );
};

type TeamCardProps = {
  team: Team;
};

const TeamCard = ({ team }: TeamCardProps) => {
  const [showMembers, setShowMembers] = useState(false);
  const [newEmail, setNewEmail] = useState('');

  // Fetch team members
  const membersQuery = useQuery({
    queryKey: ['team', team.id, 'members'],
    queryFn: () => teamService.members(team.id),
    enabled: showMembers, // fetch only when expanded
  });

  // Add member mutation
  const addMutation = useMutation({
    mutationFn: (payload: AddMemberPayload) => teamService.addMember(team.id, payload),
    onSuccess: () => {
      toast.success('Member added');
      setNewEmail('');
      membersQuery.refetch();
    },
    onError: (err: any) => toast.error(err.message ?? 'Failed to add member'),
  });

  // Remove member mutation
  const removeMutation = useMutation({
    mutationFn: (userId: number) => teamService.removeMember(team.id, userId),
    onSuccess: () => {
      toast.success('Member removed');
      membersQuery.refetch();
    },
    onError: (err: any) => toast.error(err.message ?? 'Failed to remove member'),
  });

  return (
    <div className="rounded-3xl border border-slate-800 bg-slate-900/40 p-5">
      {/* Team Header */}
      <div className="flex items-center justify-between">
        <div>
          <p className="text-xs uppercase tracking-wide text-slate-500">
            Team #{team.id}
          </p>
          <h3 className="text-xl font-semibold text-white">{team.name}</h3>
        </div>
        <Users className="text-slate-600 cursor-pointer" onClick={() => setShowMembers(!showMembers)} />
      </div>

      <p className="mt-2 text-sm text-slate-400">
        Members: {team.members?.length ?? 0}
      </p>
      <p className="text-xs text-slate-500">
        Created {formatDateTime(team.createdAt)}
      </p>

      {/* Members List */}
      {showMembers && (
        <div className="mt-4 space-y-2 border-t border-slate-700 pt-4">
          {membersQuery.isLoading && <p>Loading members...</p>}
          {membersQuery.isError && <p className="text-red-500">Failed to load members.</p>}
          {membersQuery.data?.map((user: User) => (
            <div key={user.id} className="flex items-center justify-between rounded-md border border-slate-700 p-2">
              <span>{user.name} ({user.email})</span>
              <button
                className="text-red-500 hover:text-red-400"
                onClick={() => removeMutation.mutate(user.id)}
              >
                <X size={16} />
              </button>
            </div>
          ))}

          {/* Add Member */}
          <div className="flex gap-2 mt-2">
            <Input
              placeholder="Email"
              value={newEmail}
              onChange={(e) => setNewEmail(e.target.value)}
            />
            <Button
              variant="primary"
              onClick={() => newEmail && addMutation.mutate({ email: newEmail })}
              loading={addMutation.isPending}
            >
              <Plus size={16} />
            </Button>
          </div>
        </div>
      )}
    </div>
  );
};
