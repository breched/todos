<script setup lang="ts">
defineProps<{
  errors: string[]
}>()
</script>

<template>
  <ul v-if="errors.length > 0" class="space-y-1 text-sm text-red-600" role="alert">
    <li v-for="(error, index) in errors" :key="index">{{ error }}</li>
  </ul>
</template>
