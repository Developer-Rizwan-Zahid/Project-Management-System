import Link from 'next/link';
import { RegisterForm } from '@/components/auth/RegisterForm';

export default function RegisterPage() {
  return (
    <div className="space-y-6">
      <div>
        <h2 className="text-3xl font-semibold text-white">Create account</h2>
        <p className="text-sm text-slate-400">
          Spin up a new workspace for your team.
        </p>
      </div>
      <RegisterForm />
      <p className="text-center text-sm text-slate-500">
        Already onboard?{' '}
        <Link href="/login" className="text-blue-400 hover:underline">
          Sign in
        </Link>
      </p>
    </div>
  );
}







