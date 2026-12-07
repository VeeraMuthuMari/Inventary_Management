<script setup lang="ts">
import type { ValidationRule } from '../../validations/rules'

defineProps<{
  label: string
  modelValue?: number | null
  disabled?: boolean
  rules?: ValidationRule[]
}>()
defineEmits<{ 'update:modelValue': [value: number | null] }>()
</script>

<template>
  <v-text-field
    :label="label"
    :model-value="modelValue"
    :rules="rules"
    type="number"
    :disabled="disabled"
    @update:model-value="$emit('update:modelValue', $event === '' ? null : Number($event))"
  />
</template>
