import Link from 'next/link';
import type { Project } from '@/types';
import { formatDateTime } from '@/lib/utils';
import { ArrowUpRight, Users } from 'lucide-react';

type Props = {
  project: Project;
};

export const ProjectCard = ({ project }: Props) => (
  <Link
    href={`/projects/${project.id}`}
    className="group rounded-3xl border border-slate-800 bg-slate-900/40 p-5 transition hover:-translate-y-1 hover:border-blue-500/50 hover:bg-slate-900/60"
  >
    <div className="flex items-start justify-between">
      <div>
        <p className="text-xs uppercase tracking-wide text-slate-500">
          Project #{project.id}
        </p>
        <h3 className="mt-1 text-xl font-semibold text-white">
          {project.name}
        </h3>
      </div>
      <ArrowUpRight className="text-slate-600 transition group-hover:text-blue-400" />
    </div>
    {project.description && (
      <p className="mt-3 line-clamp-3 text-sm text-slate-400">
        {project.description}
      </p>
    )}
    <div className="mt-4 flex items-center justify-between text-xs text-slate-500">
      <span className="flex items-center gap-1">
        <Users size={14} />
        Team #{project.teamId}
      </span>
      <span>{formatDateTime(project.createdAt)}</span>
    </div>
  </Link>
);







