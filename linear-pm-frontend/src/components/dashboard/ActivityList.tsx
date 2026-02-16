import type { ActivityLog } from '@/types';
import { formatDateTime } from '@/lib/utils';

type Props = {
  items: ActivityLog[];
};

export const ActivityList = ({ items }: Props) => (
  <div className="rounded-3xl border border-slate-800 bg-slate-900/40 p-6">
    <h3 className="text-lg font-semibold text-white">Recent activity</h3>
    <div className="mt-4 space-y-4">
      {items.slice(0, 8).map((activity) => (
        <div
          key={activity.id}
          className="flex items-start gap-3 rounded-2xl border border-slate-800/60 p-3"
        >
          <div className="h-2 w-2 rounded-full bg-blue-400" />
          <div className="flex-1">
            <p className="text-sm text-white">
              <span className="font-semibold text-blue-300">
                {activity.actorName}
              </span>{' '}
              {activity.action}
            </p>
            {activity.details && (
              <p className="text-xs text-slate-400">{activity.details}</p>
            )}
          </div>
          <span className="text-xs text-slate-500">
            {formatDateTime(activity.createdAt)}
          </span>
        </div>
      ))}
      {items.length === 0 && (
        <p className="text-sm text-slate-500">No activity yet.</p>
      )}
    </div>
  </div>
);







