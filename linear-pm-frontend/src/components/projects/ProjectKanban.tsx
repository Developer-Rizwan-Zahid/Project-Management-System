import type { Task } from '@/types';
import { TaskCard } from '@/components/tasks/TaskCard';

type Props = {
  tasks: Task[];
};

const columns: { key: Task['status']; label: string }[] = [
  { key: 'Todo', label: 'To do' },
  { key: 'InProgress', label: 'In progress' },
  { key: 'Done', label: 'Done' },
];

export const ProjectKanban = ({ tasks }: Props) => (
  <div className="grid gap-4 md:grid-cols-3">
    {columns.map((column) => (
      <div
        key={column.key}
        className="rounded-3xl border border-slate-800 bg-slate-900/40 p-4"
      >
        <div className="flex items-center justify-between">
          <h4 className="text-sm font-semibold text-white">
            {column.label}
          </h4>
          <span className="text-xs text-slate-500">
            {tasks.filter((task) => task.status === column.key).length}
          </span>
        </div>
        <div className="mt-4 space-y-3">
          {tasks
            .filter((task) => task.status === column.key)
            .map((task) => (
              <TaskCard key={task.id} task={task} />
            ))}
        </div>
      </div>
    ))}
  </div>
);







