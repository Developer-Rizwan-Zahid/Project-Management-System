import { ReactNode } from 'react';
import { cn } from '@/lib/utils';

type Props = {
  label: string;
  value: ReactNode;
  change?: string;
  icon?: ReactNode;
  variant?: 'default' | 'success' | 'warning';
};

const variantStyles: Record<NonNullable<Props['variant']>, string> = {
  default: 'border-slate-800 bg-slate-900/60',
  success: 'border-emerald-500/30 bg-emerald-500/10',
  warning: 'border-amber-500/30 bg-amber-500/10',
};

export const StatCard = ({
  label,
  value,
  change,
  icon,
  variant = 'default',
}: Props) => (
  <div
    className={cn(
      'rounded-3xl border px-5 py-6 text-sm text-slate-400',
      variantStyles[variant]
    )}
  >
    <div className="flex items-center justify-between">
      <span>{label}</span>
      {icon && <span className="text-white">{icon}</span>}
    </div>
    <p className="mt-3 text-3xl font-semibold text-white">{value}</p>
    {change && <p className="mt-2 text-xs text-slate-500">{change}</p>}
  </div>
);







