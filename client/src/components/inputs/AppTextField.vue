<script setup lang="ts">
import type { ValidationRule } from '../../validations/rules'

defineProps<{
  label: string
  modelValue?: string | number | null
  rules?: ValidationRule[]
  type?: string
  disabled?: boolean
  prependIcon?: string
}>()

defineEmits<{ 'update:modelValue': [value: string] }>()
</script>

<template>
  <v-text-field
    :label="label"
    :model-value="modelValue"
    :rules="rules"
    :type="type"
    :disabled="disabled"
    :prepend-inner-icon="prependIcon"
    @update:model-value="$emit('update:modelValue', $event)"
  />
</template>
