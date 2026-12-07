<script setup lang="ts">
import AppSnackbar from './components/common/AppSnackbar.vue'
import { watch } from 'vue'
import { useTheme } from 'vuetify'
import { useUiStore } from './stores/ui'

const ui = useUiStore()
const theme = useTheme()
theme.change(ui.theme)
watch(() => ui.theme, (value) => {
  theme.change(value)
})
</script>

<template>
  <v-app>
    <router-view />
    <AppSnackbar />
  </v-app>
</template>
