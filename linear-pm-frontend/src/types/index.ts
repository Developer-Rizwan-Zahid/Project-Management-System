export type User = {
  id: number;
  name: string;
  email: string;
  bio?: string | null;
  avatarUrl?: string | null;
  createdAt: string;
};

export type AuthResponse = {
  userId: number;
  token: string;
  refreshToken: string;
  name: string;
  email: string;
};

export type Project = {
  id: number;
  name: string;
  description?: string | null;
  teamId: number;
  leadId: number;
  isArchived: boolean;
  createdAt: string;
};

export type Task = {
  id: number;
  title: string;
  description?: string | null;
  status: 'Todo' | 'InProgress' | 'Done' | string;
  priority: 'Low' | 'Medium' | 'High' | string;
  deadline?: string | null;
  assigneeId?: number | null;
  assigneeName?: string | null;
  projectId: number;
  isArchived: boolean;
  createdAt: string;
};

export type Comment = {
  id: number;
  taskId: number;
  userId: number;
  userName: string;
  content: string;
  createdAt: string;
  updatedAt?: string | null;
};

export type Notification = {
  id: number;
  message: string;
  isRead: boolean;
  createdAt: string;
};

export type ActivityLog = {
  id: number;
  projectId?: number | null;
  taskId?: number | null;
  action: string;
  actorName: string;
  details?: string | null;
  createdAt: string;
};

export type TimeEntry = {
  id: number;
  taskId: number;
  userId: number;
  userName: string;
  startTime: string;
  endTime?: string | null;
  durationSeconds?: number | null;
  isActive: boolean;
};

export type TimerStatus = {
  hasActive: boolean;
  entryId?: number | null;
  startTime?: string | null;
  lastHeartBeat?: string | null;
  lastHeartbeat?: string | null;
  elapsedSeconds: number;
};

export type TimeSummary = {
  projectId: number;
  totalSeconds: number;
};

export type TimeBreakdownItem = {
  referenceId: number;
  label: string;
  totalSeconds: number;
};

export type SearchResult = {
  type: string;
  id: number;
  title: string;
  snippet?: string | null;
};

export type GlobalSearchResponse = {
  tasks: SearchResult[];
  projects: SearchResult[];
  comments: SearchResult[];
};

export type TeamMember = {
  id: number;
  userId: number;
  teamId: number;
  user: User;
  joinedAt?: string;
};

export type Team = {
  id: number;
  name: string;
  ownerId: number;
  members?: TeamMember[];
  isArchived: boolean;
  createdAt: string;
};

