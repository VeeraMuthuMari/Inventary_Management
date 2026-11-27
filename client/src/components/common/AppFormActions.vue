<script setup lang="ts">
defineProps<{ loading?: boolean }>()
defineEmits<{ cancel: []; submit: [] }>()
</script>

<template>
  <div class="d-flex justify-end ga-2">
    <v-btn variant="outlined" :disabled="loading" @click="$emit('cancel')">Cancel</v-btn>
    <v-btn color="primary" :loading="loading" @click="$emit('submit')">Save</v-btn>
  </div>
</template>
