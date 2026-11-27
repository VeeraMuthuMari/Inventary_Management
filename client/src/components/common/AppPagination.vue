<script setup lang="ts">
defineProps<{ modelValue: number; length: number }>()
defineEmits<{ 'update:modelValue': [value: number] }>()
</script>

<template>
  <v-pagination
    :model-value="modelValue"
    :length="Math.max(length, 1)"
    total-visible="7"
    @update:model-value="$emit('update:modelValue', $event)"
  />
</template>
