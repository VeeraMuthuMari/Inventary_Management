<script setup lang="ts">
defineProps<{ items: string[] }>()
</script>

<template>
  <v-breadcrumbs :items="items" class="pa-0" />
</template>
