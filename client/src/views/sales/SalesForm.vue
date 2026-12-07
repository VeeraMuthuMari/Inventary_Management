<script setup lang="ts">
import { computed, onMounted, reactive, ref, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import AppTextField from '../../components/inputs/AppTextField.vue'
import AppNumberField from '../../components/inputs/AppNumberField.vue'
import AppDatePicker from '../../components/inputs/AppDatePicker.vue'
import { useUiStore } from '../../stores/ui'
import { salesService } from '../../services/api/sales.service'
import { salesDocumentTypes, type SalesDocumentRequest } from '../../types/sales.types'
import { useMasterOptions } from '../../composables/useMasterOptions'

const route = useRoute()
const router = useRouter()
const props = withDefaults(defineProps<{
  dialogMode?: boolean
  documentTypeOverride?: string
  recordId?: number | null
}>(), {
  dialogMode: false,
  documentTypeOverride: undefined,
  recordId: null,
})
const emit = defineEmits<{ cancel: []; saved: [] }>()
const ui = useUiStore()
const masters = useMasterOptions()
const id = computed(() => props.recordId ?? (route.params.id ? Number(route.params.id) : null))
const documentType = computed(() => props.documentTypeOverride ?? String(route.params.documentType ?? 'SalesOrder'))
const definition = computed(() => salesDocumentTypes.find((item) => item.key === documentType.value))
const form = ref<{ validate: () => Promise<{ valid: boolean }> } | null>(null)
const loading = ref(false)
const subtotal = computed(() => model.lines.reduce((sum, line) => {
  const amount = Number(line.quantity || 0) * Number(line.unitPrice || 0)
  return sum + amount - amount * Number(line.discountPercent || 0) / 100
}, 0))
const taxAmount = computed(() => model.lines.reduce((sum, line) => {
  const amount = Number(line.quantity || 0) * Number(line.unitPrice || 0)
  const discounted = amount - amount * Number(line.discountPercent || 0) / 100
  return sum + discounted * Number(line.taxPercent || 0) / 100
}, 0))
const grandTotal = computed(() =>
  subtotal.value + taxAmount.value + Number(model.additionalCharges || 0) - Number(model.discountAmount || 0),
)
const outstanding = computed(() => Math.max(0, grandTotal.value - Number(model.receivedAmount || 0)))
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

function selectProduct(productId: number | null, line: SalesDocumentRequest['lines'][number]): void {
  const product = masters.find('product', productId ?? undefined)
  if (!product) return
  const extra = product.extraData
  const customerType = String(masters.find('customer', model.customerId)?.extraData.customerType ?? '').toLowerCase()
  line.unitPrice = Number(
    customerType === 'wholesale'
      ? extra.wholesalePrice ?? extra.sellingPrice ?? 0
      : extra.retailPrice ?? extra.sellingPrice ?? 0,
  )
  line.taxPercent = Number(extra.gstPercent ?? 0)
}

async function loadMasters(): Promise<void> {
  try {
    await masters.load(['customer', 'product', 'warehouse'])
  } catch {
    ui.notify('Unable to load customer, item or warehouse records.', 'error')
  }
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
    if (props.dialogMode) emit('saved')
    else await router.push({ name: 'sales-quotation' })
  } finally {
    loading.value = false
  }
}

function cancel(): void {
  if (props.dialogMode) emit('cancel')
  else void router.back()
}

watch([id, documentType], () => {
  model.documentType = documentType.value as SalesDocumentRequest['documentType']
  void load()
}, { immediate: true })
onMounted(() => void loadMasters())
</script>

<template>
  <div class="transaction-editor" :class="{ 'transaction-editor-dialog': props.dialogMode }">
    <header class="transaction-editor-heading">
      <div>
        <div class="record-breadcrumb">Sales <span>/</span> {{ definition?.title ?? 'Document' }}</div>
        <h1>{{ id ? 'Edit' : 'Create' }} {{ definition?.title ?? 'Sales Document' }}</h1>
      </div>
      <v-chip size="small" color="warning" variant="tonal"><v-icon start size="14">mdi-circle-small</v-icon>Draft</v-chip>
    </header>

    <v-form ref="form" @submit.prevent="submit">
      <div class="transaction-editor-layout">
        <main class="transaction-main">
          <section class="transaction-section">
            <div class="transaction-section-title"><span>Document details</span><small>Customer and fulfilment context</small></div>
            <v-row>
              <v-col cols="12" md="4"><AppDatePicker v-model="model.documentDate" label="Document date" /></v-col>
              <v-col cols="12" md="4">
                <v-autocomplete v-model="model.customerId" label="Customer" :items="masters.get('customer')" item-title="title" item-value="id" :loading="masters.loading.value" clearable />
              </v-col>
              <v-col cols="12" md="4">
                <v-autocomplete v-model="model.warehouseId" label="Dispatch warehouse" :items="masters.get('warehouse')" item-title="title" item-value="id" :loading="masters.loading.value" clearable />
              </v-col>
            </v-row>
          </section>

          <section class="transaction-section">
            <div class="transaction-section-title">
              <div><span>Items</span><small>{{ model.lines.length }} line items</small></div>
              <v-btn size="small" variant="outlined" prepend-icon="mdi-plus" @click="addLine">Add item</v-btn>
            </div>
            <div class="transaction-lines-wrap">
              <v-table class="transaction-lines">
                <thead><tr><th>Product</th><th>Warehouse</th><th>Qty</th><th>Unit price</th><th>Disc. %</th><th>Tax %</th></tr></thead>
                <tbody>
                  <tr v-for="(line, index) in model.lines" :key="index">
                    <td><v-autocomplete v-model="line.productId" :items="masters.get('product')" item-title="title" item-value="id" placeholder="Select item" :loading="masters.loading.value" @update:model-value="selectProduct($event, line)" /></td>
                    <td><v-autocomplete v-model="line.warehouseId" :items="masters.get('warehouse')" item-title="title" item-value="id" placeholder="Warehouse" clearable /></td>
                    <td><AppNumberField v-model="line.quantity" label="Quantity" /></td>
                    <td><AppNumberField v-model="line.unitPrice" label="Price" /></td>
                    <td><AppNumberField v-model="line.discountPercent" label="Discount" /></td>
                    <td><AppNumberField v-model="line.taxPercent" label="Tax" /></td>
                  </tr>
                </tbody>
              </v-table>
            </div>
          </section>

          <section class="transaction-section transaction-notes">
            <div class="transaction-section-title"><span>Notes and adjustments</span></div>
            <v-row>
              <v-col cols="12" sm="4"><AppNumberField v-model="model.discountAmount" label="Document discount" /></v-col>
              <v-col cols="12" sm="4"><AppNumberField v-model="model.additionalCharges" label="Additional charges" /></v-col>
              <v-col cols="12" sm="4"><AppNumberField v-model="model.receivedAmount" label="Received now" /></v-col>
              <v-col cols="12"><AppTextField v-model="model.notes" label="Internal notes" /></v-col>
            </v-row>
          </section>
        </main>

        <aside class="transaction-summary">
          <div class="transaction-summary-heading">Sales summary</div>
          <div class="transaction-summary-caption">Calculated from the current line items</div>
          <div class="transaction-summary-line"><span>Line subtotal</span><strong>{{ subtotal.toLocaleString('en-IN', { minimumFractionDigits: 2 }) }}</strong></div>
          <div class="transaction-summary-line"><span>Tax</span><strong>{{ taxAmount.toLocaleString('en-IN', { minimumFractionDigits: 2 }) }}</strong></div>
          <div class="transaction-summary-line"><span>Document discount</span><strong>− {{ Number(model.discountAmount || 0).toLocaleString('en-IN', { minimumFractionDigits: 2 }) }}</strong></div>
          <div class="transaction-summary-line"><span>Additional charges</span><strong>{{ Number(model.additionalCharges || 0).toLocaleString('en-IN', { minimumFractionDigits: 2 }) }}</strong></div>
          <div class="transaction-grand-total"><span>Total due</span><strong>{{ grandTotal.toLocaleString('en-IN', { minimumFractionDigits: 2 }) }}</strong></div>
          <div class="transaction-summary-line"><span>Received now</span><strong>{{ Number(model.receivedAmount || 0).toLocaleString('en-IN', { minimumFractionDigits: 2 }) }}</strong></div>
          <div class="transaction-due"><span>Balance due</span><strong>{{ outstanding.toLocaleString('en-IN', { minimumFractionDigits: 2 }) }}</strong></div>
        </aside>
      </div>
      <footer class="transaction-savebar">
        <span class="text-caption text-medium-emphasis">Changes are saved as a draft until posted.</span>
        <div>
          <v-btn variant="text" class="mr-2" @click="cancel">Cancel</v-btn>
          <v-btn color="primary" type="submit" :loading="loading" prepend-icon="mdi-content-save-outline">Save draft</v-btn>
        </div>
      </footer>
    </v-form>
  </div>
</template>
