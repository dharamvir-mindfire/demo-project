/// <reference types="vite/client" />

interface ImportMetaEnv {
  readonly VITE_API_URL: string;
  readonly VITE_AUTH_API_URL: string;
  // Add more VITE_ variables here
}

interface ImportMeta {
  readonly env: ImportMetaEnv;
}
