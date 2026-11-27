<script setup lang="ts">
defineProps<{
  label: string
  modelValue?: unknown
  items?: unknown[]
  itemTitle?: string
  itemValue?: string
  disabled?: boolean
  clearable?: boolean
}>()

defineEmits<{ 'update:modelValue': [value: unknown] }>()
</script>

<template>
  <v-select
    :label="label"
    :model-value="modelValue"
    :items="items"
    :item-title="itemTitle"
    :item-value="itemValue"
    :disabled="disabled"
    :clearable="clearable"
    @update:model-value="$emit('update:modelValue', $event)"
  />
</template>
