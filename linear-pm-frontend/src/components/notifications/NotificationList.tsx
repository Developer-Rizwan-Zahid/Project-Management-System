import type { Notification } from '@/types';
import { formatDateTime } from '@/lib/utils';
import { Button } from '@/components/common/Button';

type Props = {
  data: Notification[];
  onMarkRead?: (id: number) => void;
  onDelete?: (id: number) => void;
};

export const NotificationList = ({
  data,
  onMarkRead,
  onDelete,
}: Props) => (
  <div className="space-y-3">
    {data.map((notification) => (
      <div
        key={notification.id}
        className="flex flex-col gap-3 rounded-3xl border border-slate-800 bg-slate-900/40 p-4 md:flex-row md:items-center md:justify-between"
      >
        <div>
          <p className="text-sm text-white">{notification.message}</p>
          <p className="text-xs text-slate-500">
            {formatDateTime(notification.createdAt)}
          </p>
        </div>
        <div className="flex items-center gap-2">
          {!notification.isRead && (
            <Button
              variant="secondary"
              onClick={() => onMarkRead?.(notification.id)}
            >
              Mark read
            </Button>
          )}
          <Button variant="ghost" onClick={() => onDelete?.(notification.id)}>
            Remove
          </Button>
        </div>
      </div>
    ))}
    {data.length === 0 && (
      <p className="rounded-3xl border border-slate-800 bg-slate-900/40 p-4 text-center text-sm text-slate-400">
        You are all caught up.
      </p>
    )}
  </div>
);







