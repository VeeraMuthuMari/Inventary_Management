<script setup lang="ts">
defineProps<{ modelValue: boolean; title: string; maxWidth?: number }>()
defineEmits<{ 'update:modelValue': [value: boolean] }>()
</script>

<template>
  <v-dialog
    :model-value="modelValue"
    :max-width="maxWidth ?? 640"
    @update:model-value="$emit('update:modelValue', $event)"
  >
    <v-card>
      <v-card-title class="d-flex align-center px-6 py-4">
        <span>{{ title }}</span>
        <v-spacer />
        <v-btn icon="mdi-close" variant="text" size="small" @click="$emit('update:modelValue', false)" />
      </v-card-title>
      <v-divider />
      <v-card-text class="pa-6"><slot /></v-card-text>
      <v-divider />
      <v-card-actions class="px-6 py-4"><v-spacer /><slot name="actions" /></v-card-actions>
    </v-card>
  </v-dialog>
</template>
