<script setup lang="ts">

import { reactive } from 'vue'
import type { CreateTaskRequest, TaskDto, UpdateTaskRequest } from '@/types/task'
import { toDateInputValue, toUtcIso } from '@/utils/date'
import ErrorList from '@/components/ErrorList.vue'

const props = defineProps<{
  task?: TaskDto | null
  serverErrors?: string[]
  submitting?: boolean
}>()

const emit = defineEmits<{
  (e: 'create', body: CreateTaskRequest): void
  (e: 'update', body: UpdateTaskRequest): void
  (e: 'cancel'): void
}>()

const TITLE_MAX = 200
const DESCRIPTION_MAX = 2000

const isEdit = props.task != null


const form = reactive({
  title: props.task?.title ?? '',
  description: props.task?.description ?? '',
  dueDate: toDateInputValue(props.task?.dueDateUtc ?? null),
})

const fieldErrors = reactive({ title: '', description: '', dueDate: '' })

function validate(): boolean {
  fieldErrors.title = ''
  fieldErrors.description = ''
  fieldErrors.dueDate = ''

  const title = form.title.trim()
  if (!title) {
    fieldErrors.title = 'Title is required.'
  } else if (title.length > TITLE_MAX) {
    fieldErrors.title = `Title must be ${TITLE_MAX} characters or fewer.`
  }

  if (form.description.length > DESCRIPTION_MAX) {
    fieldErrors.description = `Description must be ${DESCRIPTION_MAX} characters or fewer.`
  }

  if (form.dueDate.trim() && toUtcIso(form.dueDate) === null) {
    fieldErrors.dueDate = 'Due date is not a valid date.'
  }

  return !fieldErrors.title && !fieldErrors.description && !fieldErrors.dueDate
}

function onSubmit(): void {
  if (!validate()) return 

  const title = form.title.trim()
  const description = form.description.trim() === '' ? null : form.description.trim()
  const dueDateUtc = toUtcIso(form.dueDate)

  if (props.task) {
    const body: UpdateTaskRequest = {
      title,
      description,
      dueDateUtc,
      isComplete: props.task.isComplete,
    }
    emit('update', body)
  } else {
    const body: CreateTaskRequest = { title, description, dueDateUtc }
    emit('create', body)
  }
}
</script>

<template>
  <form class="space-y-4" novalidate @submit.prevent="onSubmit">
    <h2 class="text-lg font-semibold text-gray-900">
      {{ isEdit ? 'Edit task' : 'New task' }}
    </h2>

    <div>
      <label for="task-title" class="block text-sm font-medium text-gray-700">Title</label>
      <input
        id="task-title"
        v-model="form.title"
        type="text"
        :maxlength="TITLE_MAX"
        autocomplete="off"
        class="mt-1 block w-full rounded-md border border-gray-300 px-3 py-2 shadow-sm focus:border-blue-500 focus:outline-none focus:ring-1 focus:ring-blue-500"
      />
      <p v-if="fieldErrors.title" class="mt-1 text-sm text-red-600">{{ fieldErrors.title }}</p>
    </div>

    <div>
      <label for="task-description" class="block text-sm font-medium text-gray-700">
        Description <span class="font-normal text-gray-400">(optional)</span>
      </label>
      <textarea
        id="task-description"
        v-model="form.description"
        rows="3"
        :maxlength="DESCRIPTION_MAX"
        class="mt-1 block w-full rounded-md border border-gray-300 px-3 py-2 shadow-sm focus:border-blue-500 focus:outline-none focus:ring-1 focus:ring-blue-500"
      ></textarea>
      <p v-if="fieldErrors.description" class="mt-1 text-sm text-red-600">
        {{ fieldErrors.description }}
      </p>
    </div>

    <div>
      <label for="task-due" class="block text-sm font-medium text-gray-700">
        Due date <span class="font-normal text-gray-400">(optional)</span>
      </label>
      <input
        id="task-due"
        v-model="form.dueDate"
        type="date"
        class="mt-1 block w-full rounded-md border border-gray-300 px-3 py-2 shadow-sm focus:border-blue-500 focus:outline-none focus:ring-1 focus:ring-blue-500"
      />
      <p v-if="fieldErrors.dueDate" class="mt-1 text-sm text-red-600">{{ fieldErrors.dueDate }}</p>
    </div>

    <ErrorList :errors="serverErrors ?? []" />

    <div class="flex justify-end gap-3 pt-2">
      <button
        type="button"
        :disabled="submitting"
        class="rounded-md border border-gray-300 px-4 py-2 text-sm font-medium text-gray-700 hover:bg-gray-100 focus:outline-none focus:ring-2 focus:ring-blue-500 disabled:opacity-60"
        @click="emit('cancel')"
      >
        Cancel
      </button>
      <button
        type="submit"
        :disabled="submitting"
        class="rounded-md bg-blue-600 px-4 py-2 text-sm font-semibold text-white shadow hover:bg-blue-700 focus:outline-none focus:ring-2 focus:ring-blue-500 focus:ring-offset-2 disabled:cursor-not-allowed disabled:opacity-60"
      >
        {{ submitting ? 'Saving…' : isEdit ? 'Save changes' : 'Create task' }}
      </button>
    </div>
  </form>
</template>
