<script setup lang="ts">
import AppDialog from './AppDialog.vue'

defineProps<{ modelValue: boolean; title?: string; text?: string; loading?: boolean }>()
defineEmits<{ 'update:modelValue': [value: boolean]; confirm: [] }>()
</script>

<template>
  <AppDialog
    :model-value="modelValue"
    :title="title ?? 'Confirm action'"
    :max-width="440"
    @update:model-value="$emit('update:modelValue', $event)"
  >
    <p class="text-body-1">{{ text }}</p>
    <template #actions>
      <v-btn variant="text" @click="$emit('update:modelValue', false)">Cancel</v-btn>
      <v-btn color="error" :loading="loading" @click="$emit('confirm')">Confirm</v-btn>
    </template>
  </AppDialog>
</template>
