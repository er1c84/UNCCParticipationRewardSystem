import react from '@vitejs/plugin-react'
import { defineConfig, loadEnv } from 'vite'

const proxy = { '/api': process.env.CAMPUS_API_URL || 'http://127.0.0.1:5000' }

export default defineConfig(({ command, isPreview, mode }) => {
  const demoPasswords = command === 'serve' && !isPreview && mode === 'development'
    ? loadEnv(mode, process.cwd(), 'CAMPUS_DEMO_ADMIN_PASSWORD_')
    : {}

  return {
    plugins: [react()],
    define: { __CAMPUS_DEMO_ADMIN_PASSWORDS__: JSON.stringify(demoPasswords) },
    server: { proxy },
    preview: { proxy },
  }
})
