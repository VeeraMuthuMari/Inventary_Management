<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import AppPageHeader from '../../components/common/AppPageHeader.vue'
import AppTextField from '../../components/inputs/AppTextField.vue'
import AppNumberField from '../../components/inputs/AppNumberField.vue'
import AppDatePicker from '../../components/inputs/AppDatePicker.vue'
import AppFormActions from '../../components/common/AppFormActions.vue'
import { useUiStore } from '../../stores/ui'
import { salesService } from '../../services/api/sales.service'
import { salesDocumentTypes, type SalesDocumentRequest } from '../../types/sales.types'

const route = useRoute()
const router = useRouter()
const ui = useUiStore()
const id = computed(() => route.params.id ? Number(route.params.id) : null)
const documentType = computed(() => String(route.params.documentType ?? 'SalesOrder'))
const definition = computed(() => salesDocumentTypes.find((item) => item.key === documentType.value))
const form = ref<{ validate: () => Promise<{ valid: boolean }> } | null>(null)
const loading = ref(false)
const model = reactive<SalesDocumentRequest>({
  documentType: documentType.value as SalesDocumentRequest['documentType'],
  documentDate: new Date().toISOString().slice(0, 10),
  discountAmount: 0,
  additionalCharges: 0,
  receivedAmount: 0,
  notes: '',
  lines: [{ productId: 0, orderedQuantity: 1, quantity: 1, unitPrice: 0, discountPercent: 0, taxPercent: 0 }],
})

function addLine(): void {
  model.lines.push({ productId: 0, orderedQuantity: 1, quantity: 1, unitPrice: 0, discountPercent: 0, taxPercent: 0 })
}

async function load(): Promise<void> {
  if (!id.value) return
  loading.value = true
  try {
    const { data } = await salesService.get(id.value)
    if (data.success && data.data) {
      model.documentType = data.data.documentType
      model.documentDate = data.data.documentDate
      model.customerId = data.data.customerId
      model.discountAmount = data.data.discountAmount
      model.additionalCharges = data.data.additionalCharges
      model.receivedAmount = data.data.receivedAmount
      model.notes = data.data.notes
      model.lines = data.data.lines.map((line) => ({
        productId: line.productId,
        warehouseId: line.warehouseId,
        orderedQuantity: line.orderedQuantity,
        quantity: line.orderedQuantity,
        unitPrice: line.unitPrice,
        discountPercent: line.discountPercent,
        taxPercent: line.taxPercent,
      }))
    }
  } finally {
    loading.value = false
  }
}

async function submit(): Promise<void> {
  const result = await form.value?.validate()
  if (!result?.valid) return
  loading.value = true
  try {
    if (id.value) await salesService.update(id.value, model)
    else await salesService.create(model)
    ui.notify('Sales document saved.', 'success')
    await router.push({ name: 'sales-quotation' })
  } finally {
    loading.value = false
  }
}

watch([id, documentType], () => void load(), { immediate: true })
</script>

<template>
  <div class="pa-6 pa-md-8">
    <AppPageHeader :title="`${id ? 'Edit' : 'Create'} ${definition?.title ?? 'Sales Document'}`" />
    <v-card border="sm" elevation="0" rounded="lg" class="pa-6">
      <v-form ref="form" @submit.prevent="submit">
        <v-row>
          <v-col cols="12" md="4"><AppDatePicker v-model="model.documentDate" label="Document Date" /></v-col>
          <v-col cols="12" md="4"><AppNumberField v-model="model.customerId" label="Customer ID" /></v-col>
          <v-col cols="12" md="4"><AppNumberField v-model="model.warehouseId" label="Warehouse ID" /></v-col>
        </v-row>
        <v-table class="mb-4">
          <thead><tr><th>Product ID</th><th>Quantity</th><th>Unit Price</th><th>Discount %</th><th>Tax %</th></tr></thead>
          <tbody>
            <tr v-for="(line, index) in model.lines" :key="index">
              <td><AppNumberField v-model="line.productId" label="Product" /></td>
              <td><AppNumberField v-model="line.quantity" label="Quantity" /></td>
              <td><AppNumberField v-model="line.unitPrice" label="Price" /></td>
              <td><AppNumberField v-model="line.discountPercent" label="Discount" /></td>
              <td><AppNumberField v-model="line.taxPercent" label="Tax" /></td>
            </tr>
          </tbody>
        </v-table>
        <v-btn variant="outlined" prepend-icon="mdi-plus" @click="addLine">Add line</v-btn>
        <v-row class="mt-4">
          <v-col cols="12" md="4"><AppNumberField v-model="model.discountAmount" label="Document Discount" /></v-col>
          <v-col cols="12" md="4"><AppNumberField v-model="model.additionalCharges" label="Additional Charges" /></v-col>
          <v-col cols="12" md="4"><AppNumberField v-model="model.receivedAmount" label="Received Amount" /></v-col>
          <v-col cols="12"><AppTextField v-model="model.notes" label="Notes" /></v-col>
        </v-row>
        <AppFormActions :loading="loading" @cancel="router.back()" @submit="submit" />
      </v-form>
    </v-card>
  </div>
</template>
