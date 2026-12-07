<script setup lang="ts">
defineProps<{ modelValue?: string }>()
defineEmits<{ 'update:modelValue': [value: string] }>()
</script>

<template>
  <v-text-field
    class="app-search"
    :model-value="modelValue"
    placeholder="Search"
    prepend-inner-icon="mdi-magnify"
    variant="outlined"
    density="compact"
    clearable
    hide-details
    @update:model-value="$emit('update:modelValue', $event ?? '')"
  />
</template>
