import { createSlice, PayloadAction } from '@reduxjs/toolkit';
import type { User } from '@/types';

type AuthState = {
  accessToken: string | null;
  refreshToken: string | null;
  user: User | null;
  hydrated: boolean;
};

const initialState: AuthState = {
  accessToken: null,
  refreshToken: null,
  user: null,
  hydrated: false,
};

const authSlice = createSlice({
  name: 'auth',
  initialState,
  reducers: {
    setCredentials(
      state,
      action: PayloadAction<{ accessToken: string; refreshToken: string }>
    ) {
      state.accessToken = action.payload.accessToken;
      state.refreshToken = action.payload.refreshToken;
    },
    setUser(state, action: PayloadAction<User | null>) {
      state.user = action.payload;
    },
    clearAuth(state) {
      state.accessToken = null;
      state.refreshToken = null;
      state.user = null;
    },
    hydrate(state, action: PayloadAction<Partial<AuthState>>) {
      state.accessToken = action.payload.accessToken ?? state.accessToken;
      state.refreshToken = action.payload.refreshToken ?? state.refreshToken;
      state.user = action.payload.user ?? state.user;
      state.hydrated = true;
    },
    markHydrated(state) {
      state.hydrated = true;
    },
  },
});

export const {
  setCredentials,
  setUser,
  clearAuth,
  hydrate,
  markHydrated,
} = authSlice.actions;

export default authSlice.reducer;







