<script setup lang="ts">
import { RouterView, useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/auth'

const router = useRouter()
const auth = useAuthStore()

async function onLogout(): Promise<void> {
  await auth.logout()
  await router.push({ name: 'login' })
}
</script>

<template>
  <div class="min-h-screen bg-gray-50 text-gray-900">
    <header
      v-if="auth.isAuthenticated"
      class="border-b border-gray-200 bg-white"
    >
      <div class="mx-auto flex max-w-2xl items-center justify-between px-4 py-3">
        <span class="font-bold text-blue-700">Todos</span>
        <div class="flex items-center gap-3">
          <span v-if="auth.user" class="hidden text-sm text-gray-600 sm:inline">
            {{ auth.user.email }}
          </span>
          <button
            type="button"
            class="rounded-md border border-gray-300 px-3 py-1.5 text-sm font-medium text-gray-700 hover:bg-gray-100 focus:outline-none focus:ring-2 focus:ring-blue-500"
            @click="onLogout"
          >
            Log out
          </button>
        </div>
      </div>
    </header>

    <div class="px-4 py-8">
      <RouterView />
    </div>
  </div>
</template>
