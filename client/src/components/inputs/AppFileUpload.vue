<script setup lang="ts">
defineProps<{ modelValue?: File[] | File | null; label?: string; accept?: string; disabled?: boolean }>()
defineEmits<{ 'update:modelValue': [value: File[]] }>()
</script>

<template>
  <v-file-input
    :model-value="modelValue"
    :label="label ?? 'Upload file'"
    :accept="accept"
    :disabled="disabled"
    prepend-icon="mdi-paperclip"
    @update:model-value="$emit('update:modelValue', Array.isArray($event) ? $event : $event ? [$event] : [])"
  />
</template>
