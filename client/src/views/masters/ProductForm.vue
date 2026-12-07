<script setup lang="ts">
import { computed, onMounted, reactive, ref, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import AppTextField from '../../components/inputs/AppTextField.vue'
import AppNumberField from '../../components/inputs/AppNumberField.vue'
import { useMasterOptions } from '../../composables/useMasterOptions'
import { masterService } from '../../services/api/master.service'
import { useUiStore } from '../../stores/ui'
import type { MasterRequest } from '../../types/master.types'
import { required } from '../../validations/rules'

const route = useRoute()
const router = useRouter()
const ui = useUiStore()
const masters = useMasterOptions()
const id = computed(() => route.params.id ? Number(route.params.id) : null)
const form = ref<{ validate: () => Promise<{ valid: boolean }> } | null>(null)
const loading = ref(false)
const formError = ref('')
const model = reactive<MasterRequest>({
  code: '',
  name: '',
  description: '',
  extraData: {
    sku: '',
    barcode: '',
    categoryId: null,
    subCategoryId: null,
    brandId: null,
    unitId: null,
    purchasePrice: 0,
    retailPrice: 0,
    wholesalePrice: 0,
    gstPercent: 0,
    reorderLevel: 0,
  },
  isActive: true,
})

const pageTitle = computed(() => `${id.value ? 'Edit' : 'New'} product`)

async function load(): Promise<void> {
  if (!id.value) return
  loading.value = true
  try {
    const { data } = await masterService.get('product', id.value)
    if (!data.success || !data.data) throw new Error('Product record was not returned by the server.')
    Object.assign(model, {
      code: data.data.code,
      name: data.data.name,
      description: data.data.description ?? '',
      extraData: { ...model.extraData, ...data.data.extraData },
      isActive: data.data.isActive,
    })
  } catch (error) {
    formError.value = error instanceof Error ? error.message : 'Could not load product details.'
  } finally {
    loading.value = false
  }
}

async function loadOptions(): Promise<void> {
  try {
    await masters.load(['category', 'sub-category', 'brand', 'unit'])
  } catch {
    ui.notify('Unable to load product categories, brands or units.', 'error')
  }
}

async function submit(): Promise<void> {
  const validation = await form.value?.validate()
  if (!validation?.valid) return
  loading.value = true
  formError.value = ''
  try {
    if (id.value) await masterService.update('product', id.value, model)
    else await masterService.create('product', model)
    ui.notify(id.value ? 'Product updated.' : 'Product created.', 'success')
    await router.push({ name: 'master-list', params: { masterKey: 'product' } })
  } catch (error) {
    formError.value = error instanceof Error ? error.message : 'Could not save product.'
  } finally {
    loading.value = false
  }
}

onMounted(() => {
  void loadOptions()
  void load()
})

watch(id, () => void load())
</script>

<template>
  <div class="record-editor">
    <header class="record-editor-header">
      <div>
        <div class="record-breadcrumb">Masters <span>/</span> Products <span>/</span> {{ id ? 'Edit' : 'New' }}</div>
        <h1>{{ pageTitle }}</h1>
        <p>Set up product identity, classification, pricing and stock controls.</p>
      </div>
      <v-btn variant="text" prepend-icon="mdi-arrow-left" @click="router.push({ name: 'master-list', params: { masterKey: 'product' } })">
        Back to products
      </v-btn>
    </header>

    <div class="record-editor-layout">
      <v-form ref="form" class="record-editor-form" @submit.prevent="submit">
        <v-alert v-if="formError" type="error" variant="tonal" class="mb-4">{{ formError }}</v-alert>

        <section class="record-section">
          <div class="record-section-heading">
            <span class="record-section-number">01</span>
            <div><h2>Product identity</h2><p>Names and codes used across documents and reports.</p></div>
          </div>
          <v-row>
            <v-col cols="12" md="4"><AppTextField v-model="model.extraData.sku as string" label="SKU" :rules="[required()]" /></v-col>
            <v-col cols="12" md="4"><AppTextField v-model="model.code" label="Product code" :rules="[required()]" /></v-col>
            <v-col cols="12" md="4"><AppTextField v-model="model.extraData.barcode as string" label="Barcode" /></v-col>
            <v-col cols="12" md="8"><AppTextField v-model="model.name" label="Product name" :rules="[required()]" /></v-col>
            <v-col cols="12" md="4">
              <v-select v-model="model.isActive" :items="[{ title: 'Active', value: true }, { title: 'Inactive', value: false }]" item-title="title" item-value="value" label="Record status" />
            </v-col>
            <v-col cols="12"><AppTextField v-model="model.description" label="Description" /></v-col>
          </v-row>
        </section>

        <section class="record-section">
          <div class="record-section-heading">
            <span class="record-section-number">02</span>
            <div><h2>Classification</h2><p>Place this item in the right catalogue groups.</p></div>
          </div>
          <v-row>
            <v-col cols="12" md="6"><v-autocomplete v-model="model.extraData.categoryId" :items="masters.get('category')" item-title="title" item-value="id" label="Category" clearable /></v-col>
            <v-col cols="12" md="6"><v-autocomplete v-model="model.extraData.subCategoryId" :items="masters.get('sub-category')" item-title="title" item-value="id" label="Subcategory" clearable /></v-col>
            <v-col cols="12" md="6"><v-autocomplete v-model="model.extraData.brandId" :items="masters.get('brand')" item-title="title" item-value="id" label="Brand" clearable /></v-col>
            <v-col cols="12" md="6"><v-autocomplete v-model="model.extraData.unitId" :items="masters.get('unit')" item-title="title" item-value="id" label="Stock unit" clearable /></v-col>
          </v-row>
        </section>

        <section class="record-section">
          <div class="record-section-heading">
            <span class="record-section-number">03</span>
            <div><h2>Pricing and tax</h2><p>Configure buying and selling values for transactions.</p></div>
          </div>
          <v-row>
            <v-col cols="12" sm="6"><AppNumberField v-model="model.extraData.purchasePrice as number" label="Purchase price" /></v-col>
            <v-col cols="12" sm="6"><AppNumberField v-model="model.extraData.retailPrice as number" label="Retail price" /></v-col>
            <v-col cols="12" sm="6"><AppNumberField v-model="model.extraData.wholesalePrice as number" label="Wholesale price" /></v-col>
            <v-col cols="12" sm="6"><AppNumberField v-model="model.extraData.gstPercent as number" label="Tax rate (%)" /></v-col>
          </v-row>
        </section>

        <section class="record-section">
          <div class="record-section-heading">
            <span class="record-section-number">04</span>
            <div><h2>Stock control</h2><p>Set the level at which this item should be replenished.</p></div>
          </div>
          <v-row>
            <v-col cols="12" sm="6"><AppNumberField v-model="model.extraData.reorderLevel as number" label="Reorder level" /></v-col>
          </v-row>
        </section>

        <div class="record-editor-actions">
          <v-btn variant="outlined" @click="router.push({ name: 'master-list', params: { masterKey: 'product' } })">Cancel</v-btn>
          <v-btn color="primary" prepend-icon="mdi-content-save-outline" :loading="loading" @click="submit">
            {{ id ? 'Save changes' : 'Create product' }}
          </v-btn>
        </div>
      </v-form>

      <aside class="record-summary">
        <div class="record-summary-label">PRODUCT PREVIEW</div>
        <div class="record-preview-icon"><v-icon size="25">mdi-package-variant</v-icon></div>
        <h2>{{ model.name || 'Product name' }}</h2>
        <p>{{ model.code || 'Product code' }}</p>
        <v-chip size="small" :color="model.isActive ? 'success' : 'secondary'" variant="tonal">{{ model.isActive ? 'Active' : 'Inactive' }}</v-chip>
        <v-divider class="my-5" />
        <div class="record-summary-row"><span>SKU</span><strong>{{ model.extraData.sku || '—' }}</strong></div>
        <div class="record-summary-row"><span>Retail price</span><strong>{{ Number(model.extraData.retailPrice || 0).toFixed(2) }}</strong></div>
        <div class="record-summary-row"><span>Stock unit</span><strong>{{ masters.find('unit', Number(model.extraData.unitId))?.name ?? '—' }}</strong></div>
        <div class="record-summary-row"><span>Reorder at</span><strong>{{ Number(model.extraData.reorderLevel || 0) }}</strong></div>
      </aside>
    </div>
  </div>
</template>
