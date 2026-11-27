<script setup lang="ts">
defineProps<{
  label: string
  modelValue?: unknown
  items?: unknown[]
  itemTitle?: string
  itemValue?: string
  loading?: boolean
  disabled?: boolean
}>()

defineEmits<{
  'update:modelValue': [value: unknown]
  'update:search': [value: string]
}>()
</script>

<template>
  <v-autocomplete
    :label="label"
    :model-value="modelValue"
    :items="items"
    :item-title="itemTitle"
    :item-value="itemValue"
    :loading="loading"
    :disabled="disabled"
    clearable
    @update:model-value="$emit('update:modelValue', $event)"
    @update:search="$emit('update:search', $event)"
  />
</template>
