<script setup lang="ts">
import { onMounted, ref } from 'vue'
import AppPageHeader from '../../components/common/AppPageHeader.vue'
import AppDataTable from '../../components/tables/AppDataTable.vue'
import AppSelect from '../../components/inputs/AppSelect.vue'
import { purchaseService } from '../../services/api/purchase.service'
import { purchaseDocumentTypes, type PurchaseDocument } from '../../types/purchase.types'

const documentType = ref<string>()
const items = ref<PurchaseDocument[]>([])
const loading = ref(false)
const headers = [
  { title: 'Document', key: 'documentNumber' },
  { title: 'Type', key: 'documentType' },
  { title: 'Date', key: 'documentDate' },
  { title: 'Supplier', key: 'supplierId' },
  { title: 'Total', key: 'grandTotal' },
  { title: 'Status', key: 'status' },
]

async function load(): Promise<void> {
  loading.value = true
  try {
    const { data } = await purchaseService.register(documentType.value)
    if (data.success && data.data) items.value = data.data.items
  } finally {
    loading.value = false
  }
}

onMounted(load)
</script>

<template>
  <div class="pa-6 pa-md-8">
    <AppPageHeader title="Purchase Register" subtitle="Purchase requisitions, orders, receipts, invoices, returns, debit notes, and payments" />
    <v-row class="mb-4">
      <v-col cols="12" md="4">
        <AppSelect
          v-model="documentType"
          label="Document Type"
          :items="purchaseDocumentTypes"
          item-title="title"
          item-value="key"
          clearable
        />
      </v-col>
      <v-col cols="12" md="2" class="d-flex align-end">
        <v-btn color="primary" block @click="load">Apply Filter</v-btn>
      </v-col>
    </v-row>
    <AppDataTable :headers="headers" :items="items" :loading="loading" :total-items="items.length" />
  </div>
</template>
