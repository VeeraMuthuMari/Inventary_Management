<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import AppPageHeader from '../../components/common/AppPageHeader.vue'
import AppSearch from '../../components/common/AppSearch.vue'
import AppDataTable from '../../components/tables/AppDataTable.vue'
import AppConfirmDialog from '../../components/dialogs/AppConfirmDialog.vue'
import { useUiStore } from '../../stores/ui'
import { masterService } from '../../services/api/master.service'
import { masterDefinitions, type MasterRecord } from '../../types/master.types'

const route = useRoute()
const router = useRouter()
const ui = useUiStore()
const masterKey = computed(() => String(route.params.masterKey))
const definition = computed(() =>
  masterDefinitions.find((item) => item.key === masterKey.value),
)
const items = ref<MasterRecord[]>([])
const search = ref('')
const page = ref(1)
const pageSize = ref(20)
const totalItems = ref(0)
const loading = ref(false)
const deleteDialog = ref(false)
const deleteTarget = ref<MasterRecord | null>(null)

const headers = [
  { title: 'Code', key: 'code', sortable: true },
  { title: 'Name', key: 'name', sortable: true },
  { title: 'Status', key: 'isActive', sortable: true },
  { title: 'Actions', key: 'actions', sortable: false, width: '180px' },
]

async function load(): Promise<void> {
  loading.value = true
  try {
    const { data } = await masterService.list(masterKey.value, page.value, pageSize.value, search.value)
    if (data.success && data.data) {
      items.value = data.data.items
      totalItems.value = data.data.totalCount
    }
  } finally {
    loading.value = false
  }
}

function create(): void {
  void router.push({ name: 'master-create', params: { masterKey: masterKey.value } })
}

function edit(item: MasterRecord): void {
  void router.push({ name: 'master-edit', params: { masterKey: masterKey.value, id: item.id } })
}

function view(item: MasterRecord): void {
  void router.push({ name: 'master-view', params: { masterKey: masterKey.value, id: item.id } })
}

function requestDelete(item: MasterRecord): void {
  deleteTarget.value = item
  deleteDialog.value = true
}

async function confirmDelete(): Promise<void> {
  if (!deleteTarget.value) return
  await masterService.remove(masterKey.value, deleteTarget.value.id)
  deleteDialog.value = false
  deleteTarget.value = null
  ui.notify('Master record deleted.', 'success')
  await load()
}

watch([masterKey, page, pageSize, search], () => void load(), { immediate: true })
</script>

<template>
  <div class="pa-6 pa-md-8">
    <AppPageHeader :title="definition?.title ?? 'Masters'" subtitle="Manage master data">
      <template #actions>
        <v-btn color="primary" prepend-icon="mdi-plus" @click="create">Create</v-btn>
      </template>
    </AppPageHeader>

    <v-row class="mb-4">
      <v-col cols="12" md="4">
        <AppSearch v-model="search" />
      </v-col>
    </v-row>

    <AppDataTable
      :headers="headers"
      :items="items"
      :loading="loading"
      :total-items="totalItems"
      v-model:page="page"
      v-model:items-per-page="pageSize"
    >
      <template #item.isActive="{ item }">
        <v-chip :color="item.isActive ? 'success' : 'error'" size="small">
          {{ item.isActive ? 'Active' : 'Inactive' }}
        </v-chip>
      </template>
      <template #item.actions="{ item }">
        <v-btn icon="mdi-eye-outline" variant="text" size="small" @click="view(item)" />
        <v-btn icon="mdi-pencil-outline" variant="text" size="small" @click="edit(item)" />
        <v-btn icon="mdi-delete-outline" variant="text" size="small" color="error" @click="requestDelete(item)" />
      </template>
    </AppDataTable>

    <AppConfirmDialog
      v-model="deleteDialog"
      title="Delete master record"
      :text="`Delete ${deleteTarget?.name ?? 'this record'}?`"
      @confirm="confirmDelete"
    />
  </div>
</template>
