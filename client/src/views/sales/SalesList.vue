<script setup lang="ts">
import { computed, onMounted, ref, watch } from 'vue'
import { useDisplay } from 'vuetify'
import { useRoute, useRouter } from 'vue-router'
import AppPageHeader from '../../components/common/AppPageHeader.vue'
import AppSearch from '../../components/common/AppSearch.vue'
import AppDataTable from '../../components/tables/AppDataTable.vue'
import AppConfirmDialog from '../../components/dialogs/AppConfirmDialog.vue'
import SalesForm from './SalesForm.vue'
import { useUiStore } from '../../stores/ui'
import { salesService } from '../../services/api/sales.service'
import { salesDocumentTypes, type SalesDocument } from '../../types/sales.types'
import { useMasterOptions } from '../../composables/useMasterOptions'

const route = useRoute()
const router = useRouter()
const { smAndDown } = useDisplay()
const ui = useUiStore()
const masters = useMasterOptions()
const definition = computed(() => salesDocumentTypes.find((item) => item.route === String(route.name)))
const documentType = computed(() => definition.value?.key)
const items = ref<SalesDocument[]>([])
const search = ref('')
const page = ref(1)
const pageSize = ref(20)
const totalItems = ref(0)
const loading = ref(false)
const cancelDialog = ref(false)
const selected = ref<SalesDocument | null>(null)
const editorOpen = ref(false)
const editingId = ref<number | null>(null)

const headers = [
  { title: 'Document', key: 'documentNumber' },
  { title: 'Date', key: 'documentDate' },
  { title: 'Customer', key: 'customerId' },
  { title: 'Total', key: 'grandTotal' },
  { title: 'Outstanding', key: 'outstandingAmount' },
  { title: 'Status', key: 'status' },
  { title: 'Actions', key: 'actions', width: '220px' },
]

async function load(): Promise<void> {
  loading.value = true
  try {
    const { data } = await salesService.list(documentType.value, page.value, pageSize.value, search.value)
    if (data.success && data.data) {
      items.value = data.data.items
      totalItems.value = data.data.totalCount
    }
  } finally {
    loading.value = false
  }
}

function create(): void {
  editingId.value = null
  editorOpen.value = true
}

function view(item: SalesDocument): void {
  void router.push({ name: 'sales-view', params: { id: item.id } })
}

function edit(item: SalesDocument): void {
  editingId.value = item.id
  editorOpen.value = true
}

async function onEditorSaved(): Promise<void> {
  editorOpen.value = false
  editingId.value = null
  await load()
}

async function post(item: SalesDocument): Promise<void> {
  const { data } = await salesService.get(item.id)
  if (!data.success || !data.data) return
  const payload = {
    documentType: data.data.documentType,
    documentDate: data.data.documentDate,
    customerId: data.data.customerId,
    discountAmount: data.data.discountAmount,
    additionalCharges: data.data.additionalCharges,
    receivedAmount: data.data.receivedAmount,
    lines: data.data.lines.map((line) => ({
      productId: line.productId,
      warehouseId: line.warehouseId,
      orderedQuantity: line.orderedQuantity,
      quantity: item.documentType === 'SalesReturn'
        ? line.orderedQuantity - line.returnedQuantity
        : line.orderedQuantity - line.deliveredQuantity,
      unitPrice: line.unitPrice,
      discountPercent: line.discountPercent,
      taxPercent: line.taxPercent,
    })).filter((line) => line.quantity > 0),
  }

  if (item.documentType === 'DeliveryChallan') await salesService.postDelivery(item.id, payload)
  else if (item.documentType === 'SalesReturn') await salesService.postReturn(item.id, payload)
  else await salesService.post(item.id)
  ui.notify('Sales document posted.', 'success')
  await load()
}

async function confirmCancel(): Promise<void> {
  if (!selected.value) return
  await salesService.cancel(selected.value.id)
  cancelDialog.value = false
  selected.value = null
  ui.notify('Sales document cancelled.', 'success')
  await load()
}

watch([documentType, page, pageSize, search], () => void load(), { immediate: true })
onMounted(() => {
  void masters.load(['customer']).catch(() => ui.notify('Unable to load customer records.', 'error'))
})
</script>

<template>
  <div class="erp-screen">
    <section class="erp-panel">
    <div class="erp-panel-toolbar">
      <AppPageHeader :title="definition?.title ?? 'Sales'" subtitle="Quotation, order, delivery, invoice, return, credit and receipts" />
      <div class="erp-toolbar-actions">
        <AppSearch v-model="search" />
        <v-btn class="erp-refresh-button" prepend-icon="mdi-refresh" @click="load">Refresh</v-btn>
        <v-btn class="erp-add-button" prepend-icon="mdi-plus" @click="create">Add New</v-btn>
      </div>
    </div>
    <AppDataTable :headers="headers" :items="items" :loading="loading" :total-items="totalItems" v-model:page="page" v-model:items-per-page="pageSize">
      <template #item.customerId="{ item }">{{ masters.find('customer', item.customerId)?.name ?? '—' }}</template>
      <template #item.grandTotal="{ item }">{{ Number(item.grandTotal).toFixed(2) }}</template>
      <template #item.outstandingAmount="{ item }">{{ Number(item.outstandingAmount).toFixed(2) }}</template>
      <template #item.status="{ item }">
        <v-chip :color="item.status === 'Posted' ? 'success' : item.status === 'Cancelled' ? 'error' : 'warning'" size="small">{{ item.status }}</v-chip>
      </template>
      <template #item.actions="{ item }">
        <v-btn icon="mdi-eye-outline" variant="text" size="small" @click="view(item)" />
        <v-btn icon="mdi-pencil-outline" variant="text" size="small" :disabled="item.isPosted" @click="edit(item)" />
        <v-btn icon="mdi-check-circle-outline" variant="text" size="small" color="success" :disabled="item.isPosted" @click="post(item)" />
        <v-btn icon="mdi-close-circle-outline" variant="text" size="small" color="error" :disabled="item.isPosted" @click="selected = item; cancelDialog = true" />
      </template>
    </AppDataTable>
    </section>
    <AppConfirmDialog v-model="cancelDialog" title="Cancel sales document" :text="`Cancel ${selected?.documentNumber ?? 'this document'}?`" @confirm="confirmCancel" />
    <v-dialog v-model="editorOpen" max-width="1320" scrollable :fullscreen="smAndDown">
      <v-card class="transaction-dialog-card" rounded="xl">
        <SalesForm
          v-if="editorOpen"
          dialog-mode
          :document-type-override="documentType"
          :record-id="editingId"
          @cancel="editorOpen = false"
          @saved="onEditorSaved"
        />
      </v-card>
    </v-dialog>
  </div>
</template>
