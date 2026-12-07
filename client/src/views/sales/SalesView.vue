<script setup lang="ts">
import { ref, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import AppPageHeader from '../../components/common/AppPageHeader.vue'
import { salesService } from '../../services/api/sales.service'
import type { SalesDocument } from '../../types/sales.types'
import { useMasterOptions } from '../../composables/useMasterOptions'
import { useUiStore } from '../../stores/ui'

const route = useRoute()
const router = useRouter()
const ui = useUiStore()
const masters = useMasterOptions()
const record = ref<SalesDocument | null>(null)

async function load(): Promise<void> {
  try {
    const [response] = await Promise.all([
      salesService.get(Number(route.params.id)),
      masters.load(['customer', 'product']),
    ])
    if (response.data.success && response.data.data) record.value = response.data.data
  } catch {
    ui.notify('Unable to load sales document or master records.', 'error')
  }
}

watch(() => route.params.id, () => void load(), { immediate: true })
</script>

<template>
  <div class="pa-6 pa-md-8">
    <AppPageHeader :title="record?.documentNumber ?? 'Sales Document'">
      <template #actions><v-btn variant="outlined" prepend-icon="mdi-arrow-left" @click="router.back()">Back</v-btn></template>
    </AppPageHeader>
    <v-card v-if="record" border="sm" elevation="0" rounded="lg" class="pa-6">
      <v-row>
        <v-col cols="12" md="3"><span class="text-caption">Status</span><div>{{ record.status }}</div></v-col>
        <v-col cols="12" md="3"><span class="text-caption">Document Date</span><div>{{ record.documentDate }}</div></v-col>
        <v-col cols="12" md="3"><span class="text-caption">Grand Total</span><div>{{ record.grandTotal.toFixed(2) }}</div></v-col>
        <v-col cols="12" md="3"><span class="text-caption">Customer</span><div>{{ masters.find('customer', record.customerId)?.name ?? '—' }}</div></v-col>
        <v-col cols="12" md="3"><span class="text-caption">Outstanding</span><div>{{ record.outstandingAmount.toFixed(2) }}</div></v-col>
      </v-row>
      <v-table class="mt-6">
        <thead><tr><th>Product</th><th>Ordered</th><th>Delivered</th><th>Invoiced</th><th>Returned</th><th>Amount</th></tr></thead>
        <tbody>
          <tr v-for="line in record.lines" :key="line.id">
            <td>{{ masters.find('product', line.productId)?.name ?? `Item #${line.productId}` }}</td><td>{{ line.orderedQuantity }}</td><td>{{ line.deliveredQuantity }}</td>
            <td>{{ line.invoicedQuantity }}</td><td>{{ line.returnedQuantity }}</td><td>{{ line.lineAmount }}</td>
          </tr>
        </tbody>
      </v-table>
    </v-card>
  </div>
</template>
