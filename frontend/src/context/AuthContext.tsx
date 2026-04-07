import { useMemo, useState } from 'react';
import type { ReactNode } from 'react';
import { loginRequest, registerRequest } from '../api/authApi';
import type { AuthPayload } from '../api/authApi';
import { AuthContext } from './auth-context';

const TOKEN_KEY = 'meditate_token';

type AuthProviderProps = {
  children: ReactNode;
};

export function AuthProvider({ children }: AuthProviderProps) {
  const [token, setToken] = useState<string | null>(() =>
    localStorage.getItem(TOKEN_KEY),
  );

  const login = async (payload: AuthPayload) => {
    const jwt = await loginRequest(payload);
    localStorage.setItem(TOKEN_KEY, jwt);
    setToken(jwt);
  };

  const register = async (payload: AuthPayload) => {
    const jwt = await registerRequest(payload);
    localStorage.setItem(TOKEN_KEY, jwt);
    setToken(jwt);
  };

  const logout = () => {
    localStorage.removeItem(TOKEN_KEY);
    setToken(null);
  };

  const value = useMemo(
    () => ({
      token,
      isAuthenticated: Boolean(token),
      login,
      register,
      logout,
    }),
    [token],
  );

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}
