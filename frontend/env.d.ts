/// <reference types="vite/client" />

interface ImportMetaEnv {
  /** Base URL of the todo backend API (see .env / .env.example). */
  readonly VITE_API_BASE_URL: string
}

interface ImportMeta {
  readonly env: ImportMetaEnv
}
