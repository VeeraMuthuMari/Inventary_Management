const ACCESS_TOKEN = 'inventory.access_token'
const REFRESH_TOKEN = 'inventory.refresh_token'
const USER = 'inventory.user'

export function getAccessToken(): string | null {
  return localStorage.getItem(ACCESS_TOKEN)
}

export function setAccessToken(token: string | null): void {
  token ? localStorage.setItem(ACCESS_TOKEN, token) : localStorage.removeItem(ACCESS_TOKEN)
}

export function getRefreshToken(): string | null {
  return localStorage.getItem(REFRESH_TOKEN)
}

export function setRefreshToken(token: string | null): void {
  token ? localStorage.setItem(REFRESH_TOKEN, token) : localStorage.removeItem(REFRESH_TOKEN)
}

export function getStoredUser<T>(): T | null {
  const value = localStorage.getItem(USER)
  if (!value) return null
  try {
    return JSON.parse(value) as T
  } catch {
    localStorage.removeItem(USER)
    return null
  }
}

export function setStoredUser<T>(user: T | null): void {
  user ? localStorage.setItem(USER, JSON.stringify(user)) : localStorage.removeItem(USER)
}
