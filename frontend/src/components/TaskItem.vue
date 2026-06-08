<script setup lang="ts">


import { ref } from 'vue'
import type { TaskDto } from '@/types/task'

const props = defineProps<{
  task: TaskDto
}>()

const emit = defineEmits<{
  (e: 'toggle', task: TaskDto, event: Event): void
  (e: 'edit', task: TaskDto): void
  (e: 'delete', task: TaskDto): void
}>()

const confirmingDelete = ref(false)

function onToggle(event: Event): void {
  emit('toggle', props.task, event)
}

function formatDueDate(utcIso: string): string {
  const date = new Date(utcIso)
  if (Number.isNaN(date.getTime())) return ''
  return date.toLocaleDateString(undefined, {
    year: 'numeric',
    month: 'short',
    day: 'numeric',
    timeZone: 'UTC',
  })
}
</script>

<template>
  <li class="flex items-start gap-3 rounded-md border border-gray-200 bg-white px-4 py-3 shadow-sm">

    <input
      type="checkbox"
      :checked="task.isComplete"
      :aria-label="`Mark &quot;${task.title}&quot; ${task.isComplete ? 'incomplete' : 'complete'}`"
      class="mt-1 h-4 w-4 shrink-0 rounded border-gray-300 text-blue-600 focus:ring-blue-500"
      @change="onToggle"
    />

    <div class="min-w-0 flex-1">
      <p
        class="break-words font-medium"
        :class="task.isComplete ? 'text-gray-400 line-through' : 'text-gray-900'"
      >
        {{ task.title }}
      </p>

      <p v-if="task.description" class="mt-0.5 break-words text-sm text-gray-600">
        {{ task.description }}
      </p>

      <p v-if="task.dueDateUtc" class="mt-1 text-xs text-gray-500">
        Due {{ formatDueDate(task.dueDateUtc) }}
      </p>
    </div>

    <div class="flex shrink-0 items-center gap-2">
      <template v-if="!confirmingDelete">
        <button
          type="button"
          class="rounded-md px-2 py-1 text-sm font-medium text-gray-600 hover:bg-gray-100 focus:outline-none focus:ring-2 focus:ring-blue-500"
          @click="emit('edit', task)"
        >
          Edit
        </button>
        <button
          type="button"
          class="rounded-md px-2 py-1 text-sm font-medium text-gray-600 hover:bg-gray-100 focus:outline-none focus:ring-2 focus:ring-blue-500"
          @click="confirmingDelete = true"
        >
          Delete
        </button>
      </template>

      <template v-else>
        <span class="text-sm text-gray-600">Delete?</span>
        <button
          type="button"
          class="rounded-md bg-blue-600 px-2 py-1 text-sm font-medium text-white hover:bg-blue-700 focus:outline-none focus:ring-2 focus:ring-blue-500"
          @click="emit('delete', task)"
        >
          Confirm
        </button>
        <button
          type="button"
          class="rounded-md px-2 py-1 text-sm font-medium text-gray-600 hover:bg-gray-100 focus:outline-none focus:ring-2 focus:ring-blue-500"
          @click="confirmingDelete = false"
        >
          Cancel
        </button>
      </template>
    </div>
  </li>
</template>
