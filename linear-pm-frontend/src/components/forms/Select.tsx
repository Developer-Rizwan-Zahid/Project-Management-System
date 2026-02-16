'use client';

import { forwardRef, SelectHTMLAttributes } from 'react';
import { cn } from '@/lib/utils';

type Props = SelectHTMLAttributes<HTMLSelectElement> & {
  label?: string;
  error?: string;
};

export const Select = forwardRef<HTMLSelectElement, Props>(
  ({ label, error, className, children, ...rest }, ref) => (
    <label className="flex flex-col gap-1 text-sm text-slate-200">
      {label && <span>{label}</span>}
      <select
        ref={ref}
        className={cn(
          'rounded-2xl border border-slate-800 bg-slate-900/70 px-4 py-2 text-base text-white focus:border-blue-500 focus:outline-none focus:ring-2 focus:ring-blue-500/30',
          error ? 'border-rose-500' : '',
          className
        )}
        {...rest}
      >
        {children}
      </select>
      {error && <span className="text-xs text-rose-400">{error}</span>}
    </label>
  )
);

Select.displayName = 'Select';







