import Link from 'next/link';
import { LoginForm } from '@/components/auth/LoginForm';

export default function LoginPage() {
  return (
    <div className="space-y-6">
      <div>
        <h2 className="text-3xl font-semibold text-white">Welcome back</h2>
        <p className="text-sm text-slate-400">
          Enter your credentials to access the control center.
        </p>
      </div>
      <LoginForm />
      <p className="text-center text-sm text-slate-500">
        Need an account?{' '}
        <Link href="/register" className="text-blue-400 hover:underline">
          Create one
        </Link>
      </p>
    </div>
  );
}







