import { apiFetch } from './client'

export type AuthResponse = {
  token: string
}

export const register = async (email: string, password: string) =>
  apiFetch<AuthResponse>('/api/auth/register', {
    method: 'POST',
    body: JSON.stringify({ email, password }),
  })

export const login = async (email: string, password: string) =>
  apiFetch<AuthResponse>('/api/auth/login', {
    method: 'POST',
    body: JSON.stringify({ email, password }),
  })
