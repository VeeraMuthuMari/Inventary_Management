<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import AppSearch from '../../components/common/AppSearch.vue'
import AppDataTable from '../../components/tables/AppDataTable.vue'
import AppConfirmDialog from '../../components/dialogs/AppConfirmDialog.vue'
import MasterRecordDialog from './MasterRecordDialog.vue'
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
const activeTab = ref<'all' | 'active' | 'history'>('all')
const page = ref(1)
const pageSize = ref(20)
const totalItems = ref(0)
const loading = ref(false)
const deleteDialog = ref(false)
const deleteTarget = ref<MasterRecord | null>(null)
const recordDialog = ref(false)
const editingRecordId = ref<number | null>(null)

const headers = [
  { title: 'Code', key: 'code', sortable: true },
  { title: 'Name', key: 'name', sortable: true },
  { title: 'Status', key: 'isActive', sortable: true },
  { title: 'Actions', key: 'actions', sortable: false, width: '180px' },
]

async function load(): Promise<void> {
  loading.value = true
  try {
    const { data } = await masterService.list(
      masterKey.value,
      page.value,
      pageSize.value,
      search.value,
      'name',
      'ASC',
      activeTab.value === 'all' ? undefined : activeTab.value === 'active',
    )
    if (data.success && data.data) {
      items.value = data.data.items
      totalItems.value = data.data.totalCount
    }
  } finally {
    loading.value = false
  }
}

function create(): void {
  editingRecordId.value = null
  recordDialog.value = true
}

function edit(item: MasterRecord): void {
  editingRecordId.value = item.id
  recordDialog.value = true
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

watch(activeTab, () => {
  page.value = 1
})
watch(
  () => route.query.create,
  (createQuery) => {
    if (createQuery !== 'new') return
    create()
    void router.replace({ name: 'master-list', params: { masterKey: masterKey.value } })
  },
  { immediate: true },
)
watch([masterKey, page, pageSize, search, activeTab], () => void load(), { immediate: true })
</script>

<template>
  <div class="master-workspace">
    <header class="workspace-heading">
      <div>
        <div class="record-breadcrumb">Masters <span>/</span> {{ definition?.title ?? 'Records' }}</div>
        <h1>{{ definition?.title ?? 'Master records' }}</h1>
        <p>Search, review and maintain your {{ (definition?.title ?? 'master').toLowerCase() }} records.</p>
      </div>
      <div class="workspace-heading-actions">
        <v-btn variant="outlined" prepend-icon="mdi-refresh" :loading="loading" @click="load">Refresh</v-btn>
        <v-btn class="workspace-primary-action" color="primary" prepend-icon="mdi-plus" @click="create">Add New</v-btn>
      </div>
    </header>

    <div class="master-workspace-grid">
      <aside class="workspace-filters">
        <div class="workspace-filter-title"><v-icon size="18">mdi-filter-variant</v-icon> Filters</div>
        <div class="workspace-filter-group">
          <div class="workspace-filter-label">Record status</div>
          <v-btn-toggle v-model="activeTab" class="workspace-status-filter" mandatory divided>
            <v-btn value="all" size="small">All records</v-btn>
            <v-btn value="active" size="small">Active</v-btn>
            <v-btn value="history" size="small">Inactive</v-btn>
          </v-btn-toggle>
        </div>
        <v-divider class="my-4" />
        <div class="workspace-filter-label">Current result</div>
        <div class="workspace-result-count">{{ totalItems }}</div>
        <div class="text-caption text-medium-emphasis">matching records</div>
      </aside>

      <section class="master-results">
        <div class="master-results-toolbar">
          <AppSearch v-model="search" />
          <span class="text-caption text-medium-emphasis">{{ totalItems }} records</span>
        </div>
        <AppDataTable
          :headers="headers"
          :items="items"
          :loading="loading"
          :total-items="totalItems"
          v-model:page="page"
          v-model:items-per-page="pageSize"
        >
          <template #item.isActive="{ item }">
            <v-chip :color="item.isActive ? 'success' : 'error'" size="small" variant="tonal">
              {{ item.isActive ? 'Active' : 'Inactive' }}
            </v-chip>
          </template>
          <template #item.actions="{ item }">
            <v-btn icon="mdi-eye-outline" variant="text" size="small" aria-label="View record" @click="view(item)" />
            <v-btn icon="mdi-pencil-outline" variant="text" size="small" aria-label="Edit record" @click="edit(item)" />
            <v-btn icon="mdi-delete-outline" variant="text" size="small" color="error" aria-label="Deactivate record" @click="requestDelete(item)" />
          </template>
        </AppDataTable>
      </section>
    </div>

    <AppConfirmDialog
      v-model="deleteDialog"
      title="Delete master record"
      :text="`Delete ${deleteTarget?.name ?? 'this record'}?`"
      @confirm="confirmDelete"
    />
    <MasterRecordDialog
      v-model="recordDialog"
      :master-key="masterKey"
      :record-id="editingRecordId"
      @saved="load"
    />
  </div>
</template>
