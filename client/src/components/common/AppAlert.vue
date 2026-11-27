<script setup lang="ts">
defineProps<{ type?: 'success' | 'error' | 'warning' | 'info'; text: string }>()
</script>

<template>
  <v-alert :type="type ?? 'info'" variant="tonal" border="start" class="mb-4">
    {{ text }}
  </v-alert>
</template>
