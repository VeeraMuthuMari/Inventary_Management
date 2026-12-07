<script setup lang="ts">
import AppSidebar from './AppSidebar.vue'
import AppHeader from './AppHeader.vue'
import { ref, watch } from 'vue'
import { useDisplay } from 'vuetify'

const display = useDisplay()
const drawer = ref(true)
const rail = ref(false)

watch(
  () => display.mdAndUp.value,
  (desktop) => {
    drawer.value = desktop
    if (desktop) rail.value = false
  },
  { immediate: true },
)

function toggleNavigation(): void {
  if (display.smAndDown.value) drawer.value = !drawer.value
  else rail.value = !rail.value
}
</script>

<template>
  <v-navigation-drawer
    v-model="drawer"
    :rail="display.mdAndUp.value && rail"
    :permanent="display.mdAndUp.value"
    :temporary="display.smAndDown.value"
    :width="272"
    :rail-width="76"
    class="app-sidebar"
  >
    <AppSidebar :collapsed="display.mdAndUp.value && rail" @toggle="drawer = !drawer" />
  </v-navigation-drawer>

  <v-app-bar elevation="0" height="76" color="surface" class="erp-app-bar">
    <AppHeader @toggle-sidebar="toggleNavigation" />
  </v-app-bar>

  <v-main class="app-main">
    <router-view />
  </v-main>
</template>
