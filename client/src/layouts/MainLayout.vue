<script setup lang="ts">
import AppSidebar from './AppSidebar.vue'
import AppHeader from './AppHeader.vue'
import { ref } from 'vue'

const drawer = ref(true)
</script>

<template>
  <v-navigation-drawer
    v-model="drawer"
    :permanent="$vuetify.display.mdAndUp"
    :temporary="$vuetify.display.smAndDown"
    width="272"
    color="#17283d"
  >
    <AppSidebar />
  </v-navigation-drawer>

  <v-app-bar elevation="1" height="64" color="surface">
    <AppHeader @toggle-sidebar="drawer = !drawer" />
  </v-app-bar>

  <v-main class="app-main">
    <router-view />
  </v-main>
</template>
