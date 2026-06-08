import { ref } from 'vue'
import { defineStore } from 'pinia'
import * as tasksApi from '@/api/tasks'
import type { CreateTaskRequest, TaskDto, UpdateTaskRequest } from '@/types/task'

export const useTasksStore = defineStore('tasks', () => {
  const tasks = ref<TaskDto[]>([])
  const loading = ref(false)
  const error = ref<string | null>(null)

  async function load(): Promise<void> {
    loading.value = true
    error.value = null
    try {
      tasks.value = await tasksApi.list()
    } catch (err) {

      error.value = 'Could not load your tasks. Please try again.'
      throw err
    } finally {
      loading.value = false
    }
  }

  async function create(body: CreateTaskRequest): Promise<TaskDto> {
    const created = await tasksApi.create(body)
    tasks.value.push(created)
    return created
  }

  async function update(id: number, body: UpdateTaskRequest): Promise<TaskDto> {
    const updated = await tasksApi.update(id, body)
    const index = tasks.value.findIndex((task) => task.id === id)
    if (index !== -1) {
      tasks.value[index] = updated
    }
    return updated
  }

  async function remove(id: number): Promise<void> {
    await tasksApi.remove(id)
    const index = tasks.value.findIndex((task) => task.id === id)
    if (index !== -1) {
      tasks.value.splice(index, 1)
    }
  }

  return { tasks, loading, error, load, create, update, remove }
})
