import { clearToken, getToken } from './token'

export interface ErrorResult {
  errors: string[]
}

const BASE_URL = import.meta.env.VITE_API_BASE_URL


if (!BASE_URL) {
  throw new Error(
    'VITE_API_BASE_URL is not set. Define it in an .env file',
  )
}

export class ApiError extends Error {
  readonly status: number
  readonly errors: string[]

  constructor(status: number, errors: string[]) {
    super(errors[0] ?? `Request failed with status ${status}`)
    this.name = 'ApiError'
    this.status = status
    this.errors = errors
  }
}


let unauthorizedHandler: (() => void) | null = null

export function setUnauthorizedHandler(fn: () => void): void {
  unauthorizedHandler = fn
}

function handleUnauthorized(): void {
  clearToken()
  unauthorizedHandler?.()
}

function buildHeaders(hasBody: boolean): HeadersInit {
  const headers: Record<string, string> = {}
  if (hasBody) headers['Content-Type'] = 'application/json'

  const token = getToken()
  if (token) headers['Authorization'] = `Bearer ${token}`

  return headers
}

async function parseErrors(response: Response): Promise<string[]> {
  try {
    const body = (await response.json()) as Partial<ErrorResult> | null
    if (body && Array.isArray(body.errors) && body.errors.length > 0) {
      return body.errors
    }
  } catch {
    // Non-JSON or empty error body — fall through to a generic message.
  }
  return [`Request failed with status ${response.status}`]
}

async function request<T>(method: string, path: string, body?: unknown): Promise<T> {
  const hasBody = body !== undefined
  const response = await fetch(`${BASE_URL}${path}`, {
    method,
    headers: buildHeaders(hasBody),
    body: hasBody ? JSON.stringify(body) : undefined,
  })

  if (!response.ok) {
    if (response.status === 401) handleUnauthorized()
    throw new ApiError(response.status, await parseErrors(response))
  }

  if (response.status === 204) return undefined as T

  const text = await response.text()
  if (text.length === 0) return undefined as T

  return JSON.parse(text) as T
}

export function apiGet<T>(path: string): Promise<T> {
  return request<T>('GET', path)
}

export function apiPost<T>(path: string, body?: unknown): Promise<T> {
  return request<T>('POST', path, body)
}

export function apiPut<T>(path: string, body?: unknown): Promise<T> {
  return request<T>('PUT', path, body)
}

export function apiDelete(path: string): Promise<void> {
  return request<void>('DELETE', path)
}
