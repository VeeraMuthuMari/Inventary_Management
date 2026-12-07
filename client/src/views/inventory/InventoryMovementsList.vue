<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import { useRouter } from 'vue-router'
import AppPageHeader from '../../components/common/AppPageHeader.vue'
import AppDataTable from '../../components/tables/AppDataTable.vue'
import AppConfirmDialog from '../../components/dialogs/AppConfirmDialog.vue'
import { useUiStore } from '../../stores/ui'
import { inventoryService } from '../../services/api/inventory.service'
import type { InventoryMovement } from '../../types/inventory.types'
import { useMasterOptions } from '../../composables/useMasterOptions'

const router = useRouter()
const ui = useUiStore()
const masters = useMasterOptions()
const items = ref<InventoryMovement[]>([])
const loading = ref(false)
const cancelDialog = ref(false)
const selected = ref<InventoryMovement | null>(null)
const movementRows = computed(() => items.value.map((item) => ({
  ...item,
  sourceWarehouseName: item.sourceWarehouseId
    ? masters.find('warehouse', item.sourceWarehouseId)?.name ?? `Warehouse #${item.sourceWarehouseId}`
    : '—',
  destinationWarehouseName: item.destinationWarehouseId
    ? masters.find('warehouse', item.destinationWarehouseId)?.name ?? `Warehouse #${item.destinationWarehouseId}`
    : '—',
})))
const headers = [
  { title: 'Document', key: 'documentNumber' },
  { title: 'Type', key: 'movementType' },
  { title: 'Date', key: 'movementDate' },
  { title: 'Source warehouse', key: 'sourceWarehouseName' },
  { title: 'Destination warehouse', key: 'destinationWarehouseName' },
  { title: 'Status', key: 'status' },
  { title: 'Actions', key: 'actions', width: '150px' },
]

async function load(): Promise<void> {
  loading.value = true
  try {
    const [response] = await Promise.all([
      inventoryService.movements(),
      masters.load(['warehouse']),
    ])
    const { data } = response
    if (data.success && data.data) items.value = data.data.items
  } finally {
    loading.value = false
  }
}

async function post(item: InventoryMovement): Promise<void> {
  await inventoryService.postMovement(item.id)
  ui.notify('Inventory movement posted.', 'success')
  await load()
}

async function confirmCancel(): Promise<void> {
  if (!selected.value) return
  await inventoryService.cancelMovement(selected.value.id)
  cancelDialog.value = false
  selected.value = null
  ui.notify('Inventory movement cancelled.', 'success')
  await load()
}

onMounted(load)
</script>

<template>
  <div class="pa-6 pa-md-8">
    <AppPageHeader title="Inventory Movements" subtitle="Opening, inward, outward, adjustment, transfer, reconciliation, and verification">
      <template #actions>
        <v-btn color="primary" prepend-icon="mdi-plus" @click="router.push({ name: 'inventory-movement-create' })">Create Movement</v-btn>
      </template>
    </AppPageHeader>
    <AppDataTable :headers="headers" :items="movementRows" :loading="loading" :total-items="items.length">
      <template #item.status="{ item }">
        <v-chip :color="item.status === 'Posted' ? 'success' : item.status === 'Cancelled' ? 'error' : 'warning'" size="small">{{ item.status }}</v-chip>
      </template>
      <template #item.actions="{ item }">
        <v-btn icon="mdi-check-circle-outline" variant="text" size="small" color="success" :disabled="item.isPosted" @click="post(item)" />
        <v-btn icon="mdi-close-circle-outline" variant="text" size="small" color="error" :disabled="item.isPosted" @click="selected = item; cancelDialog = true" />
      </template>
    </AppDataTable>
    <AppConfirmDialog v-model="cancelDialog" title="Cancel inventory movement" :text="`Cancel ${selected?.documentNumber ?? 'this movement'}?`" @confirm="confirmCancel" />
  </div>
</template>
