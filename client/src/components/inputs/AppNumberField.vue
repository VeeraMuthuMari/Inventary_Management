<script setup lang="ts">
defineProps<{ label: string; modelValue?: number | null; disabled?: boolean }>()
defineEmits<{ 'update:modelValue': [value: number | null] }>()
</script>

<template>
  <v-text-field
    :label="label"
    :model-value="modelValue"
    type="number"
    :disabled="disabled"
    @update:model-value="$emit('update:modelValue', $event === '' ? null : Number($event))"
  />
</template>
