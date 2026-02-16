import { ReactNode } from 'react';

type Props = {
  title: string;
  description?: string;
  action?: ReactNode;
};

export const EmptyState = ({ title, description, action }: Props) => (
  <div className="flex flex-col items-center justify-center gap-2 rounded-2xl border border-dashed border-slate-700 px-6 py-10 text-center">
    <h4 className="text-lg font-semibold text-slate-100">{title}</h4>
    {description && (
      <p className="text-sm text-slate-400">{description}</p>
    )}
    {action && <div className="pt-2">{action}</div>}
  </div>
);







