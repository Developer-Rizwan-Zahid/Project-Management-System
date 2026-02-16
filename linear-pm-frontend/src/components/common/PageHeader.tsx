import { ReactNode } from 'react';
import { cn } from '@/lib/utils';

type Props = {
  title: string;
  description?: string;
  actions?: ReactNode;
  className?: string;
};

export const PageHeader = ({
  title,
  description,
  actions,
  className,
}: Props) => (
  <header
    className={cn(
      'flex flex-col gap-3 rounded-2xl border border-slate-800 bg-slate-900/40 p-6 md:flex-row md:items-center md:justify-between',
      className
    )}
  >
    <div>
      <h1 className="text-xl font-semibold text-white md:text-2xl">
        {title}
      </h1>
      {description && (
        <p className="text-sm text-slate-400">{description}</p>
      )}
    </div>
    {actions && <div className="flex items-center gap-3">{actions}</div>}
  </header>
);







