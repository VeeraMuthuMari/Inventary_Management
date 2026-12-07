<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import AppPageHeader from '../../components/common/AppPageHeader.vue'
import AppDataTable from '../../components/tables/AppDataTable.vue'
import { inventoryService } from '../../services/api/inventory.service'
import type { StockBalance, StockLedgerEntry } from '../../types/inventory.types'
import { useMasterOptions } from '../../composables/useMasterOptions'

const stock = ref<StockBalance[]>([])
const lowStock = ref<StockBalance[]>([])
const ledger = ref<StockLedgerEntry[]>([])
const loading = ref(false)
const masters = useMasterOptions()
const stockRows = computed(() => stock.value.map((item) => ({
  ...item,
  productName: masters.find('product', item.productId)?.name ?? `Item #${item.productId}`,
  warehouseName: masters.find('warehouse', item.warehouseId)?.name ?? `Warehouse #${item.warehouseId}`,
})))
const ledgerRows = computed(() => ledger.value.map((item) => ({
  ...item,
  productName: masters.find('product', item.productId)?.name ?? `Item #${item.productId}`,
  warehouseName: item.warehouseId
    ? masters.find('warehouse', item.warehouseId)?.name ?? `Warehouse #${item.warehouseId}`
    : '—',
})))

const stockHeaders = [
  { title: 'Item', key: 'productName' },
  { title: 'Warehouse', key: 'warehouseName' },
  { title: 'Quantity', key: 'quantity' },
  { title: 'Average Cost', key: 'weightedAverageCost' },
  { title: 'Stock Value', key: 'stockValue' },
]
const ledgerHeaders = [
  { title: 'Movement', key: 'movementType' },
  { title: 'Item', key: 'productName' },
  { title: 'Warehouse', key: 'warehouseName' },
  { title: 'Quantity', key: 'quantity' },
  { title: 'Unit Cost', key: 'unitCost' },
  { title: 'Reference', key: 'referenceType' },
]

async function load(): Promise<void> {
  loading.value = true
  try {
    const [stockResponse, lowResponse, ledgerResponse] = await Promise.all([
      inventoryService.stock(),
      inventoryService.lowStock(),
      inventoryService.ledger(),
      masters.load(['product', 'warehouse']),
    ])
    if (stockResponse.data.success && stockResponse.data.data) stock.value = stockResponse.data.data.items
    if (lowResponse.data.success && lowResponse.data.data) lowStock.value = lowResponse.data.data.items
    if (ledgerResponse.data.success && ledgerResponse.data.data) ledger.value = ledgerResponse.data.data.items
  } finally {
    loading.value = false
  }
}

onMounted(load)
</script>

<template>
  <div class="pa-6 pa-md-8">
    <AppPageHeader title="Inventory" subtitle="Stock balances, valuation, movement history, and low-stock alerts" />
    <v-row>
      <v-col cols="12" md="4">
        <v-card border="sm" elevation="0" rounded="lg" class="pa-5">
          <div class="text-caption text-medium-emphasis">Stock Products</div>
          <div class="text-h5 font-weight-bold">{{ stock.length }}</div>
        </v-card>
      </v-col>
      <v-col cols="12" md="4">
        <v-card border="sm" elevation="0" rounded="lg" class="pa-5">
          <div class="text-caption text-medium-emphasis">Low Stock Alerts</div>
          <div class="text-h5 font-weight-bold text-error">{{ lowStock.length }}</div>
        </v-card>
      </v-col>
      <v-col cols="12" md="4">
        <v-card border="sm" elevation="0" rounded="lg" class="pa-5">
          <div class="text-caption text-medium-emphasis">Ledger Entries</div>
          <div class="text-h5 font-weight-bold">{{ ledger.length }}</div>
        </v-card>
      </v-col>
    </v-row>

    <v-card border="sm" elevation="0" rounded="lg" class="mt-6 pa-4">
      <div class="text-subtitle-1 font-weight-bold mb-3">Current Stock</div>
      <AppDataTable :headers="stockHeaders" :items="stockRows" :loading="loading" :total-items="stock.length" />
    </v-card>
    <v-card border="sm" elevation="0" rounded="lg" class="mt-6 pa-4">
      <div class="text-subtitle-1 font-weight-bold mb-3">Recent Ledger</div>
      <AppDataTable :headers="ledgerHeaders" :items="ledgerRows" :loading="loading" :total-items="ledger.length" />
    </v-card>
  </div>
</template>
