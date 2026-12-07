import { defineStore } from 'pinia'
import { ref } from 'vue'

export const useUiStore = defineStore('ui', () => {
  const snackbar = ref(false)
  const snackbarText = ref('')
  const snackbarColor = ref<'success' | 'error' | 'warning' | 'info'>('success')
  const theme = ref<'inventoryLight' | 'inventoryDark'>(
    localStorage.getItem('inventory-theme') === 'inventoryDark'
      ? 'inventoryDark'
      : 'inventoryLight',
  )

  function setTheme(nextTheme: 'inventoryLight' | 'inventoryDark'): void {
    theme.value = nextTheme
    localStorage.setItem('inventory-theme', nextTheme)
  }

  function toggleTheme(): void {
    setTheme(theme.value === 'inventoryLight' ? 'inventoryDark' : 'inventoryLight')
  }

  function notify(
    text: string,
    color: 'success' | 'error' | 'warning' | 'info' = 'success',
  ): void {
    snackbarText.value = text
    snackbarColor.value = color
    snackbar.value = true
  }

  return { snackbar, snackbarText, snackbarColor, theme, setTheme, toggleTheme, notify }
})
