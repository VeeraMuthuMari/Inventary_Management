<script setup lang="ts">
import { ref, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import AppPageHeader from '../../components/common/AppPageHeader.vue'
import { purchaseService } from '../../services/api/purchase.service'
import type { PurchaseDocument } from '../../types/purchase.types'
import { useMasterOptions } from '../../composables/useMasterOptions'
import { useUiStore } from '../../stores/ui'

const route = useRoute()
const router = useRouter()
const ui = useUiStore()
const masters = useMasterOptions()
const record = ref<PurchaseDocument | null>(null)

async function load(): Promise<void> {
  try {
    const [response] = await Promise.all([
      purchaseService.get(Number(route.params.id)),
      masters.load(['supplier', 'product']),
    ])
    if (response.data.success && response.data.data) record.value = response.data.data
  } catch {
    ui.notify('Unable to load purchase document or master records.', 'error')
  }
}

watch(() => route.params.id, () => void load(), { immediate: true })
</script>

<template>
  <div class="pa-6 pa-md-8">
    <AppPageHeader :title="record?.documentNumber ?? 'Purchase Document'">
      <template #actions><v-btn variant="outlined" prepend-icon="mdi-arrow-left" @click="router.back()">Back</v-btn></template>
    </AppPageHeader>
    <v-card v-if="record" border="sm" elevation="0" rounded="lg" class="pa-6">
      <v-row>
        <v-col cols="12" md="4"><span class="text-caption">Status</span><div>{{ record.status }}</div></v-col>
        <v-col cols="12" md="4"><span class="text-caption">Document Date</span><div>{{ record.documentDate }}</div></v-col>
        <v-col cols="12" md="4"><span class="text-caption">Supplier</span><div>{{ masters.find('supplier', record.supplierId)?.name ?? '—' }}</div></v-col>
        <v-col cols="12" md="4"><span class="text-caption">Grand Total</span><div>{{ record.grandTotal.toFixed(2) }}</div></v-col>
      </v-row>
      <v-table class="mt-6">
        <thead><tr><th>Product</th><th>Ordered</th><th>Received</th><th>Invoiced</th><th>Price</th><th>Amount</th></tr></thead>
        <tbody>
          <tr v-for="line in record.lines" :key="line.id">
            <td>{{ masters.find('product', line.productId)?.name ?? `Item #${line.productId}` }}</td><td>{{ line.orderedQuantity }}</td><td>{{ line.receivedQuantity }}</td>
            <td>{{ line.invoicedQuantity }}</td><td>{{ line.unitPrice }}</td><td>{{ line.lineAmount }}</td>
          </tr>
        </tbody>
      </v-table>
    </v-card>
  </div>
</template>
