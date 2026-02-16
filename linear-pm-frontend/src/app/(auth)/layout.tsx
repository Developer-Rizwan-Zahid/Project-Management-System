import { ReactNode } from 'react';
import Link from 'next/link';

export default function AuthLayout({ children }: { children: ReactNode }) {
  return (
    <div className="flex min-h-screen">
      <div className="hidden flex-1 flex-col justify-between bg-linear-to-b from-slate-900 to-blue-900 px-12 py-10 text-white lg:flex">
        <div>
          <p className="text-sm uppercase tracking-[0.5em] text-blue-200">
            LSPMS
          </p>
          <h1 className="mt-6 text-4xl font-semibold">
            Ship projects with clarity and precision.
          </h1>
          <p className="mt-4 text-slate-200">
            Collaborate in real time, track work, and make confident
            decisions backed by analytics.
          </p>
        </div>
        <p className="text-sm text-blue-100">Powered by Rizwan Zahid LSPMS</p>
      </div>
      <div className="flex min-h-screen flex-1 items-center justify-center bg-slate-950 px-6 py-12">
        <div className="w-full max-w-md space-y-6 rounded-3xl border border-slate-900 bg-slate-950/70 p-8 shadow-2xl shadow-blue-500/5">
          <Link
            href="/"
            className="text-sm font-semibold uppercase tracking-[0.4em] text-slate-500"
          >
            Linear PM
          </Link>
          {children}
        </div>
      </div>
    </div>
  );
}






