import {
  Area,
  AreaChart,
  ResponsiveContainer,
  XAxis,
  YAxis,
  Tooltip,
} from 'recharts';

type Props = {
  data: Array<{ label: string; value: number }>;
  title?: string;
};

export const TaskStatusChart = ({
  data,
  title = 'Task progression',
}: Props) => (
  <div className="rounded-3xl border border-slate-800 bg-slate-900/50 p-6">
    <div className="mb-4 flex items-center justify-between">
      <div>
        <p className="text-sm text-slate-400">Status overview</p>
        <p className="text-xl font-semibold text-white">{title}</p>
      </div>
    </div>
    <div className="h-64">
      <ResponsiveContainer width="100%" height="100%">
        <AreaChart data={data}>
          <defs>
            <linearGradient id="colorPrimary" x1="0" y1="0" x2="0" y2="1">
              <stop offset="0%" stopColor="#38bdf8" stopOpacity={0.8} />
              <stop offset="100%" stopColor="#38bdf8" stopOpacity={0.05} />
            </linearGradient>
          </defs>
          <XAxis dataKey="label" stroke="#475569" />
          <YAxis stroke="#475569" />
          <Tooltip
            contentStyle={{
              backgroundColor: '#0f172a',
              borderColor: '#1e293b',
            }}
          />
          <Area
            type="monotone"
            dataKey="value"
            stroke="#38bdf8"
            strokeWidth={2}
            fill="url(#colorPrimary)"
          />
        </AreaChart>
      </ResponsiveContainer>
    </div>
  </div>
);







