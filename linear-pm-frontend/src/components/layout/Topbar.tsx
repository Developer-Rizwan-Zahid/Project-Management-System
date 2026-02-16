'use client';

import { FormEvent, useState } from 'react';
import { useRouter } from 'next/navigation';
import { Bell, LogOut, Search } from 'lucide-react';
import { useMutation } from '@tanstack/react-query';
import { useAppDispatch, useAppSelector } from '@/store/hooks';
import { clearAuth } from '@/store/slices/authSlice';
import { authService } from '@/services/auth';
import { toast } from 'sonner';
import { cn } from '@/lib/utils';
import { searchService } from '@/services/search';

type Props = {
  onSearch?: (term: string) => void;
};

export const Topbar = ({ onSearch }: Props) => {
  const router = useRouter();
  const dispatch = useAppDispatch();
  const { user, refreshToken } = useAppSelector((state) => state.auth);
  const [query, setQuery] = useState('');

  const searchMutation = useMutation({
    mutationFn: searchService.global,
    onSuccess: (payload) => {
      toast(
        `Found ${payload.tasks.length} tasks, ${payload.projects.length} projects, and ${payload.comments.length} comments for "${query}".`
      );
    },
    onError: (error: Error) => toast.error(error.message),
  });

  const handleLogout = async () => {
    try {
      if (refreshToken) {
        await authService.logout(refreshToken);
      }
    } catch {
      // ignore
    } finally {
      dispatch(clearAuth());
      router.replace('/login');
    }
  };

  const handleSearch = (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    if (query.trim().length === 0) return;
    if (onSearch) {
      onSearch(query);
    } else {
      searchMutation.mutate(query);
    }
  };

  return (
    <header className="flex h-20 items-center justify-between border-b border-slate-900/70 bg-slate-950/40 px-6 backdrop-blur">
      <form
        onSubmit={handleSearch}
        className="flex items-center gap-3 rounded-full border border-slate-800 bg-slate-900/60 px-4 py-2 text-sm text-slate-200"
      >
        <Search size={16} className="text-slate-500" />
        <input
          type="search"
          placeholder="Search tasks, projects, comments..."
          value={query}
          onChange={(e) => setQuery(e.target.value)}
          className="w-64 bg-transparent text-sm text-white outline-none placeholder:text-slate-500"
        />
        <button type="submit" className="text-xs uppercase tracking-wide text-slate-400">
          Enter
        </button>
      </form>

      <div className="flex items-center gap-4">
        <button className="relative rounded-full border border-slate-800 bg-slate-900/60 p-2 text-slate-300 transition hover:text-white">
          <Bell size={18} />
        </button>
        <div className="flex items-center gap-3 rounded-full border border-slate-800 bg-slate-900/60 px-3 py-2">
          <div className="flex h-10 w-10 items-center justify-center rounded-full bg-blue-500/20 text-sm font-semibold text-blue-300">
            {user?.name
              ?.split(' ')
              .map((p) => p[0])
              .join('')
              .slice(0, 2)
              .toUpperCase() || '?'}
          </div>
          <div className="leading-snug">
            <p className="text-sm font-semibold text-white">{user?.name}</p>
            <p className="text-xs text-slate-400">{user?.email}</p>
          </div>
          <button
            type="button"
            onClick={handleLogout}
            className={cn(
              'rounded-full border border-transparent p-2 text-slate-400 transition hover:border-slate-700 hover:text-white'
            )}
            title="Sign out"
          >
            <LogOut size={16} />
          </button>
        </div>
      </div>
    </header>
  );
};

