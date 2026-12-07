<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'
import { useDisplay } from 'vuetify'
import AppNumberField from '../../components/inputs/AppNumberField.vue'
import AppTextField from '../../components/inputs/AppTextField.vue'
import { useMasterOptions } from '../../composables/useMasterOptions'
import { masterService } from '../../services/api/master.service'
import { useUiStore } from '../../stores/ui'
import { masterDefinitions, type MasterRequest } from '../../types/master.types'
import { required } from '../../validations/rules'

const props = defineProps<{
  modelValue: boolean
  masterKey: string
  recordId?: number | null
}>()
const emit = defineEmits<{
  'update:modelValue': [value: boolean]
  saved: []
}>()

const ui = useUiStore()
const display = useDisplay()
const masters = useMasterOptions()
const form = ref<{ validate: () => Promise<{ valid: boolean }> } | null>(null)
const loading = ref(false)
const formError = ref('')
const model = reactive<MasterRequest>({
  code: '',
  name: '',
  description: '',
  extraData: {},
  isActive: true,
})

const definition = computed(() => masterDefinitions.find((item) => item.key === props.masterKey))
const isProduct = computed(() => props.masterKey === 'product')
const dialogTitle = computed(() =>
  `${props.recordId ? 'Edit' : 'Add'} ${definition.value?.title ?? 'record'}`,
)
const open = computed({
  get: () => props.modelValue,
  set: (value: boolean) => emit('update:modelValue', value),
})

function defaultExtraData(): Record<string, unknown> {
  const fields: Record<string, unknown> = {}
  for (const field of definition.value?.fields ?? []) {
    fields[field.key] = field.type === 'boolean' ? false : field.type === 'number' ? 0 : ''
  }
  if (isProduct.value) {
    Object.assign(fields, {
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
    })
  }
  return fields
}

function resetForm(): void {
  model.code = ''
  model.name = ''
  model.description = ''
  model.extraData = defaultExtraData()
  model.isActive = true
  formError.value = ''
}

async function initialize(): Promise<void> {
  resetForm()
  if (isProduct.value) {
    try {
      await masters.load(['category', 'sub-category', 'brand', 'unit'])
    } catch {
      formError.value = 'Product categories, brands or units could not be loaded.'
    }
  }

  if (!props.recordId) return

  loading.value = true
  try {
    const { data } = await masterService.get(props.masterKey, props.recordId)
    if (!data.success || !data.data) {
      throw new Error('The requested record was not returned by the server.')
    }
    model.code = data.data.code
    model.name = data.data.name
    model.description = data.data.description ?? ''
    model.extraData = { ...defaultExtraData(), ...data.data.extraData }
    model.isActive = data.data.isActive
  } catch (error) {
    formError.value = error instanceof Error ? error.message : 'Could not load this record.'
  } finally {
    loading.value = false
  }
}

async function save(): Promise<void> {
  const validation = await form.value?.validate()
  if (!validation?.valid) return

  loading.value = true
  formError.value = ''
  try {
    if (props.recordId) {
      await masterService.update(props.masterKey, props.recordId, model)
    } else {
      await masterService.create(props.masterKey, model)
    }
    ui.notify(`${definition.value?.title ?? 'Record'} ${props.recordId ? 'updated' : 'created'}.`, 'success')
    emit('update:modelValue', false)
    emit('saved')
  } catch (error) {
    formError.value = error instanceof Error ? error.message : 'The record could not be saved.'
  } finally {
    loading.value = false
  }
}

function reset(): void {
  if (props.recordId) {
    void initialize()
    return
  }
  resetForm()
}

watch(
  [() => props.modelValue, () => props.masterKey, () => props.recordId],
  ([isOpen]) => {
    if (isOpen) void initialize()
  },
  { immediate: true },
)
</script>

<template>
  <v-dialog
    v-model="open"
    :fullscreen="display.smAndDown.value"
    :max-width="isProduct ? 980 : 820"
    scrollable
    transition="dialog-bottom-transition"
    class="master-record-dialog"
  >
    <v-card class="record-dialog-card">
      <header class="record-dialog-header">
        <div class="record-dialog-title-group">
          <div class="record-dialog-icon">
            <v-icon>{{ isProduct ? 'mdi-package-variant' : 'mdi-file-document-edit-outline' }}</v-icon>
          </div>
          <div>
            <div class="record-dialog-eyebrow">{{ definition?.title ?? 'Master data' }} · RECORD EDITOR</div>
            <h2>{{ dialogTitle }}</h2>
          </div>
        </div>
        <div class="record-dialog-header-actions">
          <span class="record-dialog-draft"><span />{{ props.recordId ? 'Editing record' : 'New draft' }}</span>
          <v-btn icon="mdi-close" variant="text" aria-label="Close dialog" @click="open = false" />
        </div>
      </header>

      <div class="record-dialog-body">
        <v-alert v-if="formError" type="error" variant="tonal" density="compact" class="mb-5">
          {{ formError }}
        </v-alert>

        <v-form ref="form" @submit.prevent="save">
          <section class="dialog-form-section">
            <div class="dialog-section-heading">
              <span class="dialog-section-icon"><v-icon size="17">mdi-identifier</v-icon></span>
              <div>
                <h3>Record identity</h3>
                <p>These details appear across your lists and documents.</p>
              </div>
            </div>
            <v-row dense>
              <v-col cols="12" sm="4">
                <AppTextField v-model="model.code" label="Code *" :rules="[required()]" />
              </v-col>
              <v-col cols="12" sm="8">
                <AppTextField v-model="model.name" label="Name *" :rules="[required()]" />
              </v-col>
              <v-col cols="12" sm="8" v-if="!isProduct">
                <AppTextField v-model="model.description" label="Description" />
              </v-col>
              <v-col cols="12" sm="4">
                <v-select
                  v-model="model.isActive"
                  :items="[{ title: 'Active', value: true }, { title: 'Inactive', value: false }]"
                  item-title="title"
                  item-value="value"
                  label="Status"
                  hide-details
                />
              </v-col>
            </v-row>
          </section>

          <template v-if="isProduct">
            <section class="dialog-form-section">
              <div class="dialog-section-heading">
                <span class="dialog-section-icon"><v-icon size="17">mdi-shape-outline</v-icon></span>
                <div>
                  <h3>Classification</h3>
                  <p>Organize this item for fast search and accurate stock reporting.</p>
                </div>
              </div>
              <v-row dense>
                <v-col cols="12" sm="4">
                  <AppTextField v-model="model.extraData.sku as string" label="SKU *" :rules="[required()]" />
                </v-col>
                <v-col cols="12" sm="4">
                  <AppTextField v-model="model.extraData.barcode as string" label="Barcode" />
                </v-col>
                <v-col cols="12" sm="4">
                  <v-autocomplete v-model="model.extraData.categoryId" :items="masters.get('category')" item-title="title" item-value="id" label="Category" clearable />
                </v-col>
                <v-col cols="12" sm="4">
                  <v-autocomplete v-model="model.extraData.subCategoryId" :items="masters.get('sub-category')" item-title="title" item-value="id" label="Subcategory" clearable />
                </v-col>
                <v-col cols="12" sm="4">
                  <v-autocomplete v-model="model.extraData.brandId" :items="masters.get('brand')" item-title="title" item-value="id" label="Brand" clearable />
                </v-col>
                <v-col cols="12" sm="4">
                  <v-autocomplete v-model="model.extraData.unitId" :items="masters.get('unit')" item-title="title" item-value="id" label="Stock unit" clearable />
                </v-col>
              </v-row>
            </section>

            <section class="dialog-form-section">
              <div class="dialog-section-heading">
                <span class="dialog-section-icon"><v-icon size="17">mdi-cash-multiple</v-icon></span>
                <div>
                  <h3>Pricing and stock</h3>
                  <p>Set working prices and a replenishment threshold.</p>
                </div>
              </div>
              <v-row dense>
                <v-col cols="12" sm="3"><AppNumberField v-model="model.extraData.purchasePrice as number" label="Purchase price" /></v-col>
                <v-col cols="12" sm="3"><AppNumberField v-model="model.extraData.retailPrice as number" label="Retail price" /></v-col>
                <v-col cols="12" sm="3"><AppNumberField v-model="model.extraData.wholesalePrice as number" label="Wholesale price" /></v-col>
                <v-col cols="12" sm="3"><AppNumberField v-model="model.extraData.reorderLevel as number" label="Reorder level" /></v-col>
                <v-col cols="12"><AppTextField v-model="model.description" label="Description" /></v-col>
              </v-row>
            </section>
          </template>

          <section v-else-if="definition?.fields.length" class="dialog-form-section">
            <div class="dialog-section-heading">
              <span class="dialog-section-icon"><v-icon size="17">mdi-tune-variant</v-icon></span>
              <div>
                <h3>{{ definition.title }} details</h3>
                <p>Complete the fields needed for this master record.</p>
              </div>
            </div>
            <v-row dense>
              <v-col v-for="field in definition.fields" :key="field.key" cols="12" sm="6">
                <AppNumberField
                  v-if="field.type === 'number'"
                  v-model="model.extraData[field.key] as number"
                  :label="field.required ? `${field.label} *` : field.label"
                  :rules="field.required ? [required()] : []"
                />
                <v-switch
                  v-else-if="field.type === 'boolean'"
                  v-model="model.extraData[field.key]"
                  :label="field.label"
                  color="primary"
                  hide-details
                  inset
                />
                <AppTextField
                  v-else
                  v-model="model.extraData[field.key] as string"
                  :label="field.required ? `${field.label} *` : field.label"
                  :rules="field.required ? [required()] : []"
                />
              </v-col>
              <v-col v-if="definition.fields.length === 0" cols="12">
                <AppTextField v-model="model.description" label="Description" />
              </v-col>
            </v-row>
          </section>
          <section v-else class="dialog-form-section">
            <div class="dialog-section-heading">
              <span class="dialog-section-icon"><v-icon size="17">mdi-text-box-outline</v-icon></span>
              <div>
                <h3>Additional details</h3>
                <p>Add an optional description to help your team identify this record.</p>
              </div>
            </div>
            <AppTextField v-model="model.description" label="Description" />
          </section>
        </v-form>
      </div>

      <footer class="record-dialog-footer">
        <div class="record-dialog-footer-note">
          <v-icon size="15">mdi-shield-check-outline</v-icon>
          Changes are saved to your workspace
        </div>
        <div class="record-dialog-footer-actions">
          <v-btn variant="text" :disabled="loading" @click="reset">Reset</v-btn>
          <v-btn variant="outlined" :disabled="loading" @click="open = false">Cancel</v-btn>
          <v-btn color="primary" prepend-icon="mdi-content-save-outline" :loading="loading" @click="save">
            {{ props.recordId ? 'Save changes' : 'Create record' }}
          </v-btn>
        </div>
      </footer>
    </v-card>
  </v-dialog>
</template>
