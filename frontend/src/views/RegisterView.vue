<script setup lang="ts">
import { reactive, ref } from 'vue'
import { useRouter } from 'vue-router'
import { ApiError } from '@/api/client'
import { useAuthStore } from '@/stores/auth'
import ErrorList from '@/components/ErrorList.vue'

const router = useRouter()
const auth = useAuthStore()

const form = reactive({ email: '', password: '' })

const fieldErrors = reactive({ email: '', password: '' })
const serverErrors = ref<string[]>([])
const submitting = ref(false)

const EMAIL_RE = /^[^\s@]+@[^\s@]+\.[^\s@]+$/
const MIN_PASSWORD_LENGTH = 8

function validate(): boolean {
  fieldErrors.email = ''
  fieldErrors.password = ''

  if (!form.email.trim()) {
    fieldErrors.email = 'Email is required.'
  } else if (!EMAIL_RE.test(form.email.trim())) {
    fieldErrors.email = 'Enter a valid email address.'
  }

  if (!form.password) {
    fieldErrors.password = 'Password is required.'
  } else if (form.password.length < MIN_PASSWORD_LENGTH) {
    fieldErrors.password = `Password must be at least ${MIN_PASSWORD_LENGTH} characters.`
  }

  return !fieldErrors.email && !fieldErrors.password
}

async function onSubmit(): Promise<void> {
  serverErrors.value = []
  if (!validate()) return 

  submitting.value = true
  try {
    await auth.register(form.email.trim(), form.password)
    await router.push({ name: 'tasks' })
  } catch (error) {
    if (error instanceof ApiError) {
      serverErrors.value = error.errors
    } else {
      serverErrors.value = ['Something went wrong. Please try again.']
    }
  } finally {
    submitting.value = false
  }
}
</script>

<template>
  <main class="flex min-h-[calc(100vh-4rem)] items-center justify-center">
    <div class="w-full max-w-sm">
      <p class="mb-6 text-center text-lg font-semibold text-blue-700">Todos</p>

      <div class="rounded-xl border border-gray-200 bg-white p-8 shadow-sm">
        <h1 class="text-2xl font-bold text-gray-900">Create your account</h1>

        <form class="mt-6 space-y-4" novalidate @submit.prevent="onSubmit">
          <div>
            <label for="email" class="block text-sm font-medium text-gray-700">Email</label>
            <input
              id="email"
              v-model="form.email"
              type="email"
              autocomplete="email"
              class="mt-1 block w-full rounded-md border border-gray-300 px-3 py-2 shadow-sm focus:border-blue-500 focus:outline-none focus:ring-1 focus:ring-blue-500"
            />
            <p v-if="fieldErrors.email" class="mt-1 text-sm text-red-600">
              {{ fieldErrors.email }}
            </p>
          </div>

          <div>
            <label for="password" class="block text-sm font-medium text-gray-700">Password</label>
            <input
              id="password"
              v-model="form.password"
              type="password"
              autocomplete="new-password"
              class="mt-1 block w-full rounded-md border border-gray-300 px-3 py-2 shadow-sm focus:border-blue-500 focus:outline-none focus:ring-1 focus:ring-blue-500"
            />
            <p v-if="fieldErrors.password" class="mt-1 text-sm text-red-600">
              {{ fieldErrors.password }}
            </p>
            <p v-else class="mt-1 text-xs text-gray-500">At least 8 characters.</p>
          </div>

          <ErrorList :errors="serverErrors" />

          <button
            type="submit"
            :disabled="submitting"
            class="w-full rounded-md bg-blue-600 px-4 py-2 font-semibold text-white shadow hover:bg-blue-700 focus:outline-none focus:ring-2 focus:ring-blue-500 focus:ring-offset-2 disabled:cursor-not-allowed disabled:opacity-60"
          >
            {{ submitting ? 'Creating account…' : 'Register' }}
          </button>
        </form>
      </div>

      <p class="mt-6 text-center text-sm text-gray-600">
        Have an account?
        <RouterLink to="/login" class="font-medium text-blue-700 hover:underline">
          Log in
        </RouterLink>
      </p>
    </div>
  </main>
</template>
