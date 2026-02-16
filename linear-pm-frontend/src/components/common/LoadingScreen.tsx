'use client';

import { cn } from '@/lib/utils';

type Props = {
  message?: string;
  fullscreen?: boolean;
};

export const LoadingScreen = ({
  message = 'Loading...',
  fullscreen = true,
}: Props) => {
  return (
    <div
      className={cn(
        'flex flex-col items-center justify-center gap-3 text-sm text-slate-400',
        fullscreen ? 'min-h-[60vh]' : 'py-10'
      )}
    >
      <div className="h-10 w-10 animate-spin rounded-full border-2 border-slate-600 border-t-blue-500" />
      <p>{message}</p>
    </div>
  );
};







