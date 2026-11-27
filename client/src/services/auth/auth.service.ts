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
