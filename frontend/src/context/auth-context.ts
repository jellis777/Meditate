import { createContext } from 'react';
import type { AuthPayload } from '../api/authApi';

// The shape all consumers receive.
export type AuthContextValue = {
  token: string | null;
  isAuthenticated: boolean;
  login: (payload: AuthPayload) => Promise<void>;
  register: (payload: AuthPayload) => Promise<void>;
  logout: () => void;
};

export const AuthContext = createContext<AuthContextValue | undefined>(
  undefined,
);
