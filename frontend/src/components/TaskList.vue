<script setup lang="ts">

import type { TaskDto } from '@/types/task'
import TaskItem from '@/components/TaskItem.vue'

defineProps<{
  tasks: TaskDto[]
}>()

const emit = defineEmits<{
  (e: 'toggle', task: TaskDto, event: Event): void
  (e: 'edit', task: TaskDto): void
  (e: 'delete', task: TaskDto): void
}>()
</script>

<template>
  <ul class="space-y-2">
    <TaskItem
      v-for="task in tasks"
      :key="task.id"
      :task="task"
      @toggle="(...args) => emit('toggle', ...args)"
      @edit="emit('edit', $event)"
      @delete="emit('delete', $event)"
    />
  </ul>
</template>
