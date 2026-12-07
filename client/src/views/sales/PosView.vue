<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import { masterService } from '../../services/api/master.service'
import { salesService } from '../../services/api/sales.service'
import { useUiStore } from '../../stores/ui'
import { useMasterOptions } from '../../composables/useMasterOptions'

interface PosLine {
  productId: number
  name: string
  quantity: number
  unitPrice: number
  taxPercent: number
}

const ui = useUiStore()
const masters = useMasterOptions()
const products = ref<Array<{ id: number; code: string; name: string; extraData: Record<string, unknown> }>>([])
const search = ref('')
const cart = ref<PosLine[]>([])
const customerId = ref<number>()
const warehouseId = ref<number>()
const paymentMode = ref('Cash')
const receivedAmount = ref(0)
const loading = ref(false)

const filteredProducts = computed(() => {
  const term = search.value.trim().toLowerCase()
  if (!term) return products.value
  return products.value.filter((item) =>
    item.name.toLowerCase().includes(term) || item.code.toLowerCase().includes(term))
})

const subtotal = computed(() => cart.value.reduce((sum, line) => sum + line.quantity * line.unitPrice, 0))
const tax = computed(() => cart.value.reduce((sum, line) =>
  sum + line.quantity * line.unitPrice * line.taxPercent / 100, 0))
const grandTotal = computed(() => subtotal.value + tax.value)

function addProduct(product: { id: number; code: string; name: string; extraData: Record<string, unknown> }): void {
  const existing = cart.value.find((line) => line.productId === product.id)
  if (existing) {
    existing.quantity += 1
    return
  }
  const retailPrice = Number(product.extraData.retailPrice ?? product.extraData.sellingPrice ?? 0)
  cart.value.push({
    productId: product.id,
    name: product.name,
    quantity: 1,
    unitPrice: retailPrice,
    taxPercent: Number(product.extraData.gstPercent ?? 0),
  })
}

function removeLine(index: number): void {
  cart.value.splice(index, 1)
}

async function loadProducts(): Promise<void> {
  const [response] = await Promise.all([
    masterService.list('product', 1, 500),
    masters.load(['customer', 'warehouse']),
  ])
  products.value = (response.data.data?.items ?? []) as typeof products.value
}

async function completeSale(): Promise<void> {
  if (cart.value.length === 0) return ui.notify('Add at least one item.', 'error')
  if (!warehouseId.value) return ui.notify('Select a warehouse before posting this sale.', 'error')
  loading.value = true
  try {
    const result = await salesService.create({
      documentType: 'SalesInvoice',
      documentDate: new Date().toISOString().slice(0, 10),
      customerId: customerId.value,
      warehouseId: warehouseId.value,
      discountAmount: 0,
      additionalCharges: 0,
      receivedAmount: receivedAmount.value,
      paymentMode: paymentMode.value,
      notes: 'POS sale',
      lines: cart.value.map((line) => ({
        productId: line.productId,
        warehouseId: warehouseId.value,
        orderedQuantity: line.quantity,
        quantity: line.quantity,
        unitPrice: line.unitPrice,
        discountPercent: 0,
        taxPercent: line.taxPercent,
      })),
    })
    const document = result.data.data
    if (!document) throw new Error('The sales invoice was not created.')
    await salesService.post(document.id)
    ui.notify(`Invoice ${document.documentNumber} posted.`, 'success')
    cart.value = []
    receivedAmount.value = 0
  } finally {
    loading.value = false
  }
}

onMounted(() => void loadProducts())
</script>

<template>
  <div class="pa-4 pa-md-7">
    <div class="d-flex align-center justify-space-between mb-5">
      <div><div class="text-caption text-medium-emphasis">POINT OF SALE</div><h1 class="text-h5 font-weight-bold">POS Billing</h1></div>
      <v-chip color="success" variant="tonal"><v-icon start>mdi-check-circle</v-icon> Ready</v-chip>
    </div>
    <v-row>
      <v-col cols="12" lg="7">
        <v-card elevation="0" border="sm" class="pa-4">
          <v-text-field v-model="search" prepend-inner-icon="mdi-magnify" label="Search or scan item" variant="outlined" hide-details />
          <v-row class="mt-3" style="max-height: 520px; overflow-y: auto">
            <v-col v-for="product in filteredProducts" :key="product.id" cols="6" sm="4" xl="3">
              <v-card border="sm" elevation="0" class="pa-3 pos-product" @click="addProduct(product)">
                <v-avatar color="primary" variant="tonal" size="42" class="mb-3"><v-icon>mdi-package-variant</v-icon></v-avatar>
                <div class="text-body-2 font-weight-bold text-truncate">{{ product.name }}</div>
                <div class="text-caption text-medium-emphasis">{{ product.code }}</div>
              </v-card>
            </v-col>
            <v-col v-if="filteredProducts.length === 0" cols="12" class="text-center py-12 text-medium-emphasis">No matching products</v-col>
          </v-row>
        </v-card>
      </v-col>
      <v-col cols="12" lg="5">
        <v-card elevation="0" border="sm" class="pos-cart">
          <v-card-title class="d-flex align-center justify-space-between">Current Bill<v-chip size="small">{{ cart.length }} items</v-chip></v-card-title>
          <v-divider />
          <v-card-text style="max-height: 300px; overflow-y: auto">
            <div v-for="(line, index) in cart" :key="line.productId" class="d-flex align-center py-3 pos-cart-line">
              <div class="flex-grow-1"><div class="text-body-2 font-weight-bold">{{ line.name }}</div><div class="text-caption text-medium-emphasis">{{ line.unitPrice.toLocaleString('en-IN') }} × {{ line.quantity }}</div></div>
              <v-text-field v-model.number="line.quantity" type="number" density="compact" variant="outlined" hide-details style="max-width: 82px" class="mx-2" />
              <v-btn icon="mdi-close" variant="text" color="error" size="small" @click="removeLine(index)" />
            </div>
            <div v-if="cart.length === 0" class="text-center py-12 text-medium-emphasis">Cart is empty</div>
          </v-card-text>
          <v-divider />
          <v-card-text>
            <v-row>
              <v-col cols="6"><v-autocomplete v-model="customerId" :items="masters.get('customer')" item-title="title" item-value="id" label="Customer" density="comfortable" clearable /></v-col>
                <v-col cols="6"><v-autocomplete v-model="warehouseId" :items="masters.get('warehouse')" item-title="title" item-value="id" label="Warehouse" density="comfortable" :loading="masters.loading.value" /></v-col>
            </v-row>
            <div class="d-flex justify-space-between text-body-2 mb-2"><span>Subtotal</span><strong>{{ subtotal.toLocaleString('en-IN') }}</strong></div>
            <div class="d-flex justify-space-between text-body-2 mb-2"><span>Tax</span><strong>{{ tax.toLocaleString('en-IN') }}</strong></div>
            <div class="d-flex justify-space-between text-h6 font-weight-bold mb-4"><span>Total</span><span>{{ grandTotal.toLocaleString('en-IN') }}</span></div>
            <v-row><v-col cols="6"><v-select v-model="paymentMode" :items="['Cash','UPI','Card','Bank Transfer']" label="Payment" density="comfortable" /></v-col><v-col cols="6"><v-text-field v-model.number="receivedAmount" type="number" label="Received" density="comfortable" /></v-col></v-row>
            <v-btn block size="large" color="primary" :loading="loading" prepend-icon="mdi-check-circle-outline" @click="completeSale">Complete & Post Sale</v-btn>
          </v-card-text>
        </v-card>
      </v-col>
    </v-row>
  </div>
</template>
