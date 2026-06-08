// @vitest-environment jsdom
import { beforeEach, describe, it, expect } from 'vitest'
import router from '../index'
import { setToken, clearToken } from '@/api/token'


const STARTING_PATH = '/starting-path-that-is-not-a-route'

async function navigateTo(path: string) {
  await router.push(STARTING_PATH).catch(() => {})
  await router.push(path)
  await router.isReady()
}

describe('router auth guard', () => {
  beforeEach(() => {
    clearToken()
  })

  it('redirects an unauthenticated user away from a protected route to /login', async () => {
    clearToken()

    await navigateTo('/')

    expect(router.currentRoute.value.name).toBe('login')
    expect(router.currentRoute.value.path).toBe('/login')
  })

  it('allows an authenticated user to visit a protected route', async () => {
    setToken('valid-token')

    await navigateTo('/')

    expect(router.currentRoute.value.name).toBe('tasks')
    expect(router.currentRoute.value.path).toBe('/')
  })

})
