<script setup lang="ts">
defineProps<{ title: string; subtitle?: string }>()
</script>

<template>
  <div class="app-page-header d-flex align-center justify-space-between mb-6">
    <div>
      <h1 class="text-h5 font-weight-bold">{{ title }}</h1>
      <p v-if="subtitle" class="app-page-subtitle text-body-2 text-medium-emphasis mt-1">{{ subtitle }}</p>
    </div>
    <div><slot name="actions" /></div>
  </div>
</template>
