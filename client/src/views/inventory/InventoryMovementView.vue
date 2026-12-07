<script setup lang="ts">
import { onMounted, reactive, ref } from 'vue'
import { useRouter } from 'vue-router'
import AppPageHeader from '../../components/common/AppPageHeader.vue'
import AppNumberField from '../../components/inputs/AppNumberField.vue'
import AppDatePicker from '../../components/inputs/AppDatePicker.vue'
import AppSelect from '../../components/inputs/AppSelect.vue'
import AppTextField from '../../components/inputs/AppTextField.vue'
import AppFormActions from '../../components/common/AppFormActions.vue'
import { useUiStore } from '../../stores/ui'
import { inventoryService } from '../../services/api/inventory.service'
import { inventoryMovementTypes, type InventoryMovementRequest } from '../../types/inventory.types'
import { useMasterOptions } from '../../composables/useMasterOptions'

const router = useRouter()
const ui = useUiStore()
const masters = useMasterOptions()
const loading = ref(false)
const model = reactive<InventoryMovementRequest>({
  movementType: 'StockAdjustment',
  movementDate: new Date().toISOString().slice(0, 10),
  notes: '',
  lines: [{ productId: 0, warehouseId: undefined, quantity: 1, unitCost: 0 }],
})

function addLine(): void {
  model.lines.push({ productId: 0, warehouseId: undefined, quantity: 1, unitCost: 0 })
}

async function loadMasters(): Promise<void> {
  try {
    await masters.load(['product', 'warehouse'])
  } catch {
    ui.notify('Unable to load item or warehouse records.', 'error')
  }
}

async function submit(): Promise<void> {
  loading.value = true
  try {
    await inventoryService.createMovement(model)
    ui.notify('Inventory movement created.', 'success')
    await router.push({ name: 'inventory-movements' })
  } finally {
    loading.value = false
  }
}

onMounted(() => void loadMasters())
</script>

<template>
  <div class="pa-6 pa-md-8">
    <AppPageHeader title="Create Inventory Movement" />
    <v-card border="sm" elevation="0" rounded="lg" class="pa-6">
      <v-row>
        <v-col cols="12" md="4">
          <AppSelect v-model="model.movementType" label="Movement Type" :items="inventoryMovementTypes" item-title="title" item-value="key" />
        </v-col>
        <v-col cols="12" md="4"><AppDatePicker v-model="model.movementDate" label="Movement Date" /></v-col>
        <v-col cols="12" md="4"><v-autocomplete v-model="model.sourceWarehouseId" label="Source Warehouse" :items="masters.get('warehouse')" item-title="title" item-value="id" :loading="masters.loading.value" clearable /></v-col>
        <v-col cols="12" md="4"><v-autocomplete v-model="model.destinationWarehouseId" label="Destination Warehouse" :items="masters.get('warehouse')" item-title="title" item-value="id" :loading="masters.loading.value" clearable /></v-col>
        <v-col cols="12" md="8"><AppTextField v-model="model.notes" label="Notes" /></v-col>
      </v-row>
      <v-table class="mb-4">
        <thead><tr><th>Item</th><th>Warehouse</th><th>Quantity</th><th>Unit Cost</th></tr></thead>
        <tbody>
          <tr v-for="(line, index) in model.lines" :key="index">
            <td><v-autocomplete v-model="line.productId" label="Item" :items="masters.get('product')" item-title="title" item-value="id" :loading="masters.loading.value" /></td>
            <td><v-autocomplete v-model="line.warehouseId" label="Warehouse" :items="masters.get('warehouse')" item-title="title" item-value="id" clearable /></td>
            <td><AppNumberField v-model="line.quantity" label="Quantity" /></td>
            <td><AppNumberField v-model="line.unitCost" label="Unit Cost" /></td>
          </tr>
        </tbody>
      </v-table>
      <v-btn variant="outlined" prepend-icon="mdi-plus" @click="addLine">Add line</v-btn>
      <div class="mt-6">
        <AppFormActions :loading="loading" @cancel="router.back()" @submit="submit" />
      </div>
    </v-card>
  </div>
</template>
