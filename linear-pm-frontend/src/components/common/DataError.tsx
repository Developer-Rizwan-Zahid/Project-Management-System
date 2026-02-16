type Props = {
  message?: string;
  onRetry?: () => void;
};

export const DataError = ({
  message = 'We could not load this data.',
  onRetry,
}: Props) => (
  <div className="rounded-2xl border border-rose-500/40 bg-rose-500/10 px-4 py-6 text-center text-sm text-rose-100">
    <p>{message}</p>
    {onRetry && (
      <button
        className="mt-3 rounded-full border border-rose-500 px-4 py-1 text-xs uppercase tracking-wide transition hover:bg-rose-500 hover:text-white"
        onClick={onRetry}
      >
        Retry
      </button>
    )}
  </div>
);







