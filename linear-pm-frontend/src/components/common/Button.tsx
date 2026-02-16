'use client';

import { ButtonHTMLAttributes } from 'react';
import { cn } from '@/lib/utils';

const variants = {
  primary:
    'bg-blue-500 hover:bg-blue-400 text-white shadow-lg shadow-blue-500/20',
  secondary:
    'bg-slate-800 hover:bg-slate-700 text-white border border-slate-700',
  ghost: 'text-slate-300 hover:text-white hover:bg-slate-800/80',
  danger: 'bg-rose-500 hover:bg-rose-400 text-white',
};

type Props = ButtonHTMLAttributes<HTMLButtonElement> & {
  variant?: keyof typeof variants;
  loading?: boolean;
};

export const Button = ({
  className,
  variant = 'primary',
  loading,
  disabled,
  children,
  ...rest
}: Props) => (
  <button
    className={cn(
      'inline-flex items-center justify-center gap-2 rounded-full px-4 py-2 text-sm font-medium transition focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-blue-500/60 disabled:cursor-not-allowed disabled:opacity-60',
      variants[variant],
      className
    )}
    disabled={disabled || loading}
    {...rest}
  >
    {loading && (
      <span className="h-4 w-4 animate-spin rounded-full border-2 border-white/40 border-t-white" />
    )}
    {children}
  </button>
);







