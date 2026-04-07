import { apiClient } from './client';

export type AuthPayload = {
  email: string;
  password: string;
};

type AuthResponse = {
  token: string;
  email: string;
  userId: string;
};

export async function loginRequest(payload: AuthPayload): Promise<string> {
  const response = await apiClient.post<AuthResponse>(
    '/api/auth/login',
    payload,
  );
  return response.data.token;
}

export async function registerRequest(payload: AuthPayload): Promise<string> {
  const response = await apiClient.post<AuthResponse>(
    '/api/auth/register',
    payload,
  );
  return response.data.token;
}
