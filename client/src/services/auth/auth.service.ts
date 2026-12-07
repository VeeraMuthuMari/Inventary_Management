import axios from 'axios'
import { apiClient } from '../api/client'
import type { ApiResponse } from '../../types/api'
import type { MenuItem } from '../../types/menu'

export interface LoginRequest {
  username: string
  password: string
}

export interface LoginResponse {
  accessToken: string
  refreshToken: string
  user: {
    id: number
    displayName: string
    username: string
    permissions: string[]
  }
  menus: MenuItem[]
}

export function getAuthErrorMessage(error: unknown): string {
  if (axios.isAxiosError<ApiResponse<unknown>>(error)) {
    if (error.response?.status === 502)
      return 'The API server is not reachable. Start the project with "npm run dev" from the client directory.'
    const response = error.response?.data
    if (response?.message) return response.message
    if (response?.errors?.length) return response.errors.join(' ')
    if (!error.response) return 'Cannot connect to the server. Check that the API is running.'
  }

  return error instanceof Error ? error.message : 'Unable to sign in.'
}

export const authService = {
  login(payload: LoginRequest) {
    return apiClient.post<ApiResponse<LoginResponse>>('/auth/login', payload)
  },
  logout() {
    return apiClient.post<ApiResponse<null>>('/auth/logout')
  },
  getMenus() {
    return apiClient.get<ApiResponse<MenuItem[]>>('/auth/menus')
  },
}
