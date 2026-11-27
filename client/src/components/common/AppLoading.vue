<script setup lang="ts">
defineProps<{ loading?: boolean }>()
</script>

<template>
  <div v-if="loading" class="d-flex justify-center pa-8">
    <v-progress-circular indeterminate color="primary" />
  </div>
  <slot v-else />
</template>
