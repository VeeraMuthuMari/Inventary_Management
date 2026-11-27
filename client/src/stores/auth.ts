import { defineStore } from 'pinia'
import { computed, ref } from 'vue'
import { authService, type LoginRequest, type LoginResponse } from '../services/auth/auth.service'
import {
  getAccessToken,
  getStoredUser,
  setAccessToken,
  setRefreshToken,
  setStoredUser,
} from '../services/storage/storage'
import type { MenuItem } from '../types/menu'

interface User {
  id: number
  displayName: string
  username: string
  permissions: string[]
}

export const useAuthStore = defineStore('auth', () => {
  const accessToken = ref(getAccessToken())
  const user = ref<User | null>(getStoredUser<User>())
  const menus = ref<MenuItem[]>([])
  const isLoading = ref(false)

  const isAuthenticated = computed(() => Boolean(accessToken.value))
  const permissions = computed(() => new Set(user.value?.permissions ?? []))

  function hasPermission(permission: string): boolean {
    return permissions.value.has(permission)
  }

  function clearSession(): void {
    accessToken.value = null
    user.value = null
    menus.value = []
    setAccessToken(null)
    setRefreshToken(null)
    setStoredUser(null)
  }

  if (typeof window !== 'undefined')
    window.addEventListener('inventory:auth-expired', clearSession)

  async function login(payload: LoginRequest): Promise<void> {
    isLoading.value = true
    try {
      const { data } = await authService.login(payload)
      if (!data.success || !data.data) throw new Error(data.message || 'Login failed.')
      applySession(data.data)
    } finally {
      isLoading.value = false
    }
  }

  function applySession(session: LoginResponse): void {
    accessToken.value = session.accessToken
    user.value = session.user
    menus.value = session.menus.filter((menu) => menu.active)
    setAccessToken(session.accessToken)
    setRefreshToken(session.refreshToken)
    setStoredUser(session.user)
  }

  async function loadMenus(): Promise<void> {
    if (!isAuthenticated.value) return
    const { data } = await authService.getMenus()
    if (data.success && data.data) menus.value = data.data.filter((menu) => menu.active)
  }

  async function logout(): Promise<void> {
    try {
      await authService.logout()
    } finally {
      clearSession()
    }
  }

  return {
    accessToken,
    user,
    menus,
    isLoading,
    isAuthenticated,
    hasPermission,
    login,
    loadMenus,
    logout,
  }
})
