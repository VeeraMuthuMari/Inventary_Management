import axios from 'axios'
import {
  getAccessToken,
  getRefreshToken,
  setAccessToken,
  setRefreshToken,
  setStoredUser,
} from '../storage/storage'

export const apiClient = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL ?? '/api/v1',
  timeout: 30_000,
  headers: { 'Content-Type': 'application/json' },
})

apiClient.interceptors.request.use((config) => {
  const token = getAccessToken()
  if (token) config.headers.Authorization = `Bearer ${token}`
  return config
})

apiClient.interceptors.response.use(
  (response) => response,
  async (error) => {
    const originalRequest = error.config as {
      headers?: Record<string, string>
      _retry?: boolean
    } | undefined
    if (error.response?.status === 401 && originalRequest && !originalRequest._retry) {
      const refreshToken = getRefreshToken()
      if (refreshToken) {
        originalRequest._retry = true
        try {
          const response = await axios.post<{ data?: { accessToken: string; refreshToken: string } }>(
            `${apiClient.defaults.baseURL}/auth/refresh`,
            { refreshToken },
          )
          const session = response.data.data
          if (session?.accessToken && session.refreshToken) {
            setAccessToken(session.accessToken)
            setRefreshToken(session.refreshToken)
            originalRequest.headers ??= {}
            originalRequest.headers.Authorization = `Bearer ${session.accessToken}`
            return apiClient.request(originalRequest)
          }
          throw new Error('The refresh endpoint returned an invalid session.')
        } catch {
          expireSession()
        }
      } else if (getAccessToken()) {
        expireSession()
      }
    }
    return Promise.reject(error)
  },
)

function expireSession(): void {
  setAccessToken(null)
  setRefreshToken(null)
  setStoredUser(null)
  if (typeof window !== 'undefined')
    window.dispatchEvent(new Event('inventory:auth-expired'))
}
