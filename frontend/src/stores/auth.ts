import { computed, ref } from 'vue'
import { defineStore } from 'pinia'
import * as authApi from '@/api/auth'
import { clearToken, getToken, setToken } from '@/api/token'
import type { AuthResponse } from '@/types/auth'

export interface AuthUser {
  userId: string
  email: string
}

export const useAuthStore = defineStore('auth', () => {
  const token = ref<string | null>(getToken())
  const user = ref<AuthUser | null>(null)

  const isAuthenticated = computed(() => token.value !== null)

  function applySession(response: AuthResponse): void {
    setToken(response.token)
    token.value = response.token
    user.value = { userId: response.userId, email: response.email }
  }

  function clearSession(): void {
    clearToken()
    token.value = null
    user.value = null
  }

  async function register(email: string, password: string): Promise<void> {
    const response = await authApi.register({ email, password })
    applySession(response)
  }

  async function login(email: string, password: string): Promise<void> {
    const response = await authApi.login({ email, password })
    applySession(response)
  }

  async function loadUser(): Promise<void> {
    if (token.value === null) return

    try {
      user.value = await authApi.getUser()
    } catch {
      user.value = null
    }
  }

  async function logout(): Promise<void> {
    clearSession()
  }

  return { token, user, isAuthenticated, register, login, loadUser, logout, clearSession }
})
