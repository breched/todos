<script setup lang="ts">

import { computed, onMounted, ref } from 'vue'
import { ApiError } from '@/api/client'
import { useTasksStore } from '@/stores/tasks'
import type { CreateTaskRequest, TaskDto, UpdateTaskRequest } from '@/types/task'
import TaskList from '@/components/TaskList.vue'
import TaskForm from '@/components/TaskForm.vue'
import ErrorList from '@/components/ErrorList.vue'

const store = useTasksStore()


const activeTasks = computed(() => store.tasks.filter((task) => !task.isComplete))
const completedTasks = computed(() => store.tasks.filter((task) => task.isComplete))

const formOpen = ref(false)
const editingTask = ref<TaskDto | null>(null)
const formSubmitting = ref(false)
const formServerErrors = ref<string[]>([])
const formKey = ref(0)

const actionError = ref<string | null>(null)

onMounted(() => {

  void store.load().catch(() => {})
})

function openCreate(): void {
  editingTask.value = null
  formServerErrors.value = []
  formKey.value += 1
  formOpen.value = true
}

function openEdit(task: TaskDto): void {
  editingTask.value = task
  formServerErrors.value = []
  formKey.value += 1
  formOpen.value = true
}

function closeForm(): void {
  formOpen.value = false
  editingTask.value = null
  formServerErrors.value = []
}

async function onCreate(body: CreateTaskRequest): Promise<void> {
  formServerErrors.value = []
  formSubmitting.value = true
  try {
    await store.create(body)
    closeForm() 
  } catch (err) {

    formServerErrors.value = err instanceof ApiError ? err.errors : ['Something went wrong.']
  } finally {
    formSubmitting.value = false
  }
}

async function onUpdate(body: UpdateTaskRequest): Promise<void> {
  if (!editingTask.value) return
  formServerErrors.value = []
  formSubmitting.value = true
  try {
    await store.update(editingTask.value.id, body)
    closeForm() 
  } catch (err) {
    formServerErrors.value = err instanceof ApiError ? err.errors : ['Something went wrong.']
  } finally {
    formSubmitting.value = false
  }
}

async function onToggle(task: TaskDto, event: Event): Promise<void> {
  actionError.value = null

  const body: UpdateTaskRequest = {
    title: task.title,
    description: task.description,
    dueDateUtc: task.dueDateUtc,
    isComplete: !task.isComplete,
  }
  try {
    await store.update(task.id, body)
  } catch (err) {
    const checkbox = event.target as HTMLInputElement | null
    if (checkbox) checkbox.checked = task.isComplete
    actionError.value =
      err instanceof ApiError
        ? err.errors.join(' ')
        : 'Could not update the task. Please try again.'
  }
}

async function onDelete(task: TaskDto): Promise<void> {
  actionError.value = null
  try {
    await store.remove(task.id) 
  } catch (err) {
    actionError.value =
      err instanceof ApiError
        ? err.errors.join(' ')
        : 'Could not delete the task. Please try again.'
  }
}
</script>

<template>
  <main class="mx-auto max-w-2xl">
    <div class="flex items-center justify-between">
      <h1 class="text-2xl font-bold text-gray-900">Your tasks</h1>
      <button
        type="button"
        class="rounded-md bg-blue-600 px-4 py-2 text-sm font-semibold text-white shadow hover:bg-blue-700 focus:outline-none focus:ring-2 focus:ring-blue-500 focus:ring-offset-2"
        @click="openCreate"
      >
        New task
      </button>
    </div>

    <p v-if="actionError" class="mt-4 text-sm text-red-600" role="alert">{{ actionError }}</p>

    <p v-if="store.loading" class="mt-8 text-center text-gray-500">Loading your tasks…</p>

    <div v-else-if="store.error" class="mt-8">
      <ErrorList :errors="[store.error]" />
    </div>

    <div
      v-else-if="store.tasks.length === 0"
      class="mt-12 rounded-md border border-dashed border-gray-300 bg-white px-6 py-12 text-center"
    >
      <p class="text-gray-900">No tasks yet.</p>
    </div>

    <div v-else class="mt-6 space-y-8">
      <section>
        <h2 class="mb-2 text-xs font-semibold uppercase tracking-wide text-gray-500">
          Active<span v-if="activeTasks.length"> ({{ activeTasks.length }})</span>
        </h2>
        <TaskList
          v-if="activeTasks.length"
          :tasks="activeTasks"
          @toggle="onToggle"
          @edit="openEdit"
          @delete="onDelete"
        />
        <p v-else class="rounded-md border border-dashed border-gray-300 px-4 py-6 text-center text-sm text-gray-500">
          You have no active tasks.
        </p>
      </section>

      <section v-if="completedTasks.length">
        <h2 class="mb-2 text-xs font-semibold uppercase tracking-wide text-gray-500">
          Completed ({{ completedTasks.length }})
        </h2>
        <TaskList
          :tasks="completedTasks"
          @toggle="onToggle"
          @edit="openEdit"
          @delete="onDelete"
        />
      </section>
    </div>

    <div
      v-if="formOpen"
      class="fixed inset-0 z-10 flex items-start justify-center overflow-y-auto bg-black/40 p-4"
      role="dialog"
      aria-modal="true"
      @click.self="closeForm"
    >
      <div class="mt-16 w-full max-w-md rounded-lg bg-white p-6 shadow-xl">
        <TaskForm
          :key="formKey"
          :task="editingTask"
          :server-errors="formServerErrors"
          :submitting="formSubmitting"
          @create="onCreate"
          @update="onUpdate"
          @cancel="closeForm"
        />
      </div>
    </div>
  </main>
</template>
