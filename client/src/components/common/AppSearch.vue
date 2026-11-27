<script setup lang="ts">
defineProps<{ modelValue?: string }>()
defineEmits<{ 'update:modelValue': [value: string] }>()
</script>

<template>
  <v-text-field
    :model-value="modelValue"
    label="Search"
    prepend-inner-icon="mdi-magnify"
    clearable
    hide-details
    @update:model-value="$emit('update:modelValue', $event ?? '')"
  />
</template>
