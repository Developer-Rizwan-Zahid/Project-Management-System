type Tokens = {
  accessToken: string | null;
  refreshToken: string | null;
};

const STORAGE_KEY = 'linear-pm/auth-tokens';

function read(): Tokens {
  if (typeof window === 'undefined') {
    return { accessToken: null, refreshToken: null };
  }

  try {
    const raw = localStorage.getItem(STORAGE_KEY);
    if (!raw) return { accessToken: null, refreshToken: null };

    const parsed = JSON.parse(raw);

    return {
      accessToken: parsed.accessToken ?? null,
      refreshToken: parsed.refreshToken ?? null,
    };
  } catch {
    return { accessToken: null, refreshToken: null };
  }
}

function write(tokens: Tokens) {
  if (typeof window === 'undefined') return;
  try {
    localStorage.setItem(STORAGE_KEY, JSON.stringify(tokens));
  } catch {}
}

export const authStorage = {
  /**
   * Merge + Save tokens (DOES NOT CLEAR TOKEN ACCIDENTALLY)
   */
  set(update: Partial<Tokens>) {
    const current = read();
    const merged: Tokens = {
      accessToken: update.accessToken ?? current.accessToken,
      refreshToken: update.refreshToken ?? current.refreshToken,
    };

    write(merged);
  },

  clear() {
    if (typeof window !== 'undefined') {
      localStorage.removeItem(STORAGE_KEY);
    }
  },

  getAccessToken() {
    return read().accessToken;
  },

  getRefreshToken() {
    return read().refreshToken;
  },
};
