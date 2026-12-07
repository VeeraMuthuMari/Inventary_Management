import vue from '@vitejs/plugin-vue'
import { defineConfig, loadEnv } from 'vite'

export default defineConfig(({ mode }) => {
  const env = loadEnv(mode, process.cwd(), '')
  const configuredApiUrl = env.VITE_API_BASE_URL
  const proxyTarget = env.VITE_API_PROXY_TARGET
    || (configuredApiUrl?.startsWith('http')
      ? new URL(configuredApiUrl).origin
      : 'http://127.0.0.1:5260')

  return {
    plugins: [vue()],
    server: {
      host: '0.0.0.0',
      port: 5173,
      watch: {
        usePolling: true,
        interval: 1000,
      },
      proxy: {
        '/api/v1': {
          target: proxyTarget,
          changeOrigin: true,
        },
      },
    },
  }
})
