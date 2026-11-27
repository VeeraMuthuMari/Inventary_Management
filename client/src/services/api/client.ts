import axios from 'axios'
import {
  getAccessToken,
  getRefreshToken,
  setAccessToken,
  setRefreshToken,
} from '../storage/storage'

export const apiClient = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL ?? 'http://localhost:5000/api/v1',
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
          if (session) {
            setAccessToken(session.accessToken)
            setRefreshToken(session.refreshToken)
            originalRequest.headers ??= {}
            originalRequest.headers.Authorization = `Bearer ${session.accessToken}`
            return apiClient.request(originalRequest)
          }
        } catch {
          setAccessToken(null)
          setRefreshToken(null)
        }
      }
    }
    return Promise.reject(error)
  },
)
