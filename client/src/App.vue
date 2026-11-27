<script setup lang="ts">
import AppSnackbar from './components/common/AppSnackbar.vue'
</script>

<template>
  <v-app>
    <router-view />
    <AppSnackbar />
  </v-app>
</template>
