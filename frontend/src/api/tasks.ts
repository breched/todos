
import { apiDelete, apiGet, apiPost, apiPut } from './client'
import type { CreateTaskRequest, TaskDto, UpdateTaskRequest } from '@/types/task'

const BASE_PATH = '/api/tasks'

export function list(): Promise<TaskDto[]> {
  return apiGet<TaskDto[]>(BASE_PATH)
}

export function get(id: number): Promise<TaskDto> {
  return apiGet<TaskDto>(`${BASE_PATH}/${id}`)
}

export function create(body: CreateTaskRequest): Promise<TaskDto> {
  return apiPost<TaskDto>(BASE_PATH, body)
}

export function update(id: number, body: UpdateTaskRequest): Promise<TaskDto> {
  return apiPut<TaskDto>(`${BASE_PATH}/${id}`, body)
}

export function remove(id: number): Promise<void> {
  return apiDelete(`${BASE_PATH}/${id}`)
}
