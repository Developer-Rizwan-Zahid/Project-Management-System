'use client';

import { forwardRef, InputHTMLAttributes } from 'react';
import { cn } from '@/lib/utils';

type Props = InputHTMLAttributes<HTMLInputElement> & {
  label?: string;
  error?: string;
};

export const Input = forwardRef<HTMLInputElement, Props>(
  ({ label, error, className, ...rest }, ref) => (
    <label className="flex flex-col gap-1 text-sm text-slate-200">
      {label && <span>{label}</span>}
      <input
        ref={ref}
        className={cn(
          'rounded-2xl border border-slate-800 bg-slate-900/70 px-4 py-2 text-base text-white placeholder:text-slate-500 focus:border-blue-500 focus:outline-none focus:ring-2 focus:ring-blue-500/30',
          error ? 'border-rose-500' : '',
          className
        )}
        {...rest}
      />
      {error && <span className="text-xs text-rose-400">{error}</span>}
    </label>
  )
);

Input.displayName = 'Input';







