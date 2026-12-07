<script setup lang="ts">
interface Header {
  title: string
  key: string
  sortable?: boolean
  width?: string
}

const props = defineProps<{
  headers: Header[]
  items: unknown[]
  loading?: boolean
  totalItems?: number
  page?: number
  itemsPerPage?: number
}>()

defineEmits<{
  'update:page': [value: number]
  'update:itemsPerPage': [value: number]
}>()
</script>

<template>
  <v-card class="erp-data-table" elevation="0">
    <v-data-table-server
      :headers="props.headers"
      :items="props.items"
      :loading="props.loading"
      :items-length="props.totalItems ?? props.items.length"
      :page="props.page"
      :items-per-page="props.itemsPerPage"
      @update:page="$emit('update:page', $event)"
      @update:items-per-page="$emit('update:itemsPerPage', $event)"
    >
      <template v-for="(_, slot) in $slots" #[slot]="scope">
        <slot :name="slot" v-bind="scope" />
      </template>
    </v-data-table-server>
  </v-card>
</template>
