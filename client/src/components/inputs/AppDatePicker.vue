<script setup lang="ts">
defineProps<{ label: string; modelValue?: string | null; disabled?: boolean }>()
defineEmits<{ 'update:modelValue': [value: string | null] }>()
</script>

<template>
  <v-text-field
    :label="label"
    :model-value="modelValue"
    type="date"
    :disabled="disabled"
    @update:model-value="$emit('update:modelValue', $event)"
  />
</template>
