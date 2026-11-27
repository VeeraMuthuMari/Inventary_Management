import { defineStore } from 'pinia'
import { ref } from 'vue'

export const useUiStore = defineStore('ui', () => {
  const snackbar = ref(false)
  const snackbarText = ref('')
  const snackbarColor = ref<'success' | 'error' | 'warning' | 'info'>('success')

  function notify(
    text: string,
    color: 'success' | 'error' | 'warning' | 'info' = 'success',
  ): void {
    snackbarText.value = text
    snackbarColor.value = color
    snackbar.value = true
  }

  return { snackbar, snackbarText, snackbarColor, notify }
})
