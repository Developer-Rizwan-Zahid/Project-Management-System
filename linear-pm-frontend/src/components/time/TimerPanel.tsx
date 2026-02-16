import { Button } from '@/components/common/Button';
import type { Task, TimerStatus } from '@/types';
import { formatDuration } from '@/lib/utils';

type Props = {
  task: Task;
  status?: TimerStatus;
  onStart: () => void;
  onPause: () => void;
  onStop: () => void;
};

export const TimerPanel = ({
  task,
  status,
  onStart,
  onPause,
  onStop,
}: Props) => {
  const running = status?.hasActive;

  return (
    <div className="rounded-3xl border border-slate-800 bg-slate-900/50 p-5">
      <div className="flex items-center justify-between">
        <div>
          <p className="text-xs uppercase tracking-wide text-slate-500">
            Tracking task
          </p>
          <h3 className="text-lg font-semibold text-white">{task.title}</h3>
        </div>
        <span className="text-3xl font-semibold text-blue-400">
          {formatDuration(status?.elapsedSeconds)}
        </span>
      </div>
      <p className="mt-2 text-sm text-slate-400">
        {task.description ?? 'No description'}
      </p>
      <div className="mt-4 flex gap-3">
        {!running && (
          <Button onClick={onStart} className="flex-1">
            Start
          </Button>
        )}
        {running && (
          <>
            <Button variant="secondary" onClick={onPause} className="flex-1">
              Pause
            </Button>
            <Button variant="danger" onClick={onStop} className="flex-1">
              Stop
            </Button>
          </>
        )}
      </div>
    </div>
  );
};







