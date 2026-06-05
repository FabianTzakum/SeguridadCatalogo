export const appEnv = {
  name: import.meta.env.VITE_APP_NAME || "SeguridadCatalogo",
  apiBaseUrl: import.meta.env.VITE_API_BASE_URL || "https://localhost:7045/api",
  publicUrl: import.meta.env.VITE_PUBLIC_URL || "http://localhost:5173",
  storageBaseUrl: import.meta.env.VITE_STORAGE_BASE_URL || "https://localhost:7045",
  isProduction: import.meta.env.PROD,
  isDevelopment: import.meta.env.DEV
}
