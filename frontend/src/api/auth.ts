import { apiGet, apiPost } from './client'
import type { AuthResponse, LoginRequest, RegisterRequest, UserResponse } from '@/types/auth'

export function register(body: RegisterRequest): Promise<AuthResponse> {
  return apiPost<AuthResponse>('/api/auth/register', body)
}

export function login(body: LoginRequest): Promise<AuthResponse> {
  return apiPost<AuthResponse>('/api/auth/login', body)
}

export function getUser(): Promise<UserResponse> {
  return apiGet<UserResponse>('/api/auth/user')
}

export function logout(): Promise<void> {
  return apiPost<void>('/api/auth/logout')
}
