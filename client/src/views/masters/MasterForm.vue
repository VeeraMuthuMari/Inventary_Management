<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import AppPageHeader from '../../components/common/AppPageHeader.vue'
import AppTextField from '../../components/inputs/AppTextField.vue'
import AppNumberField from '../../components/inputs/AppNumberField.vue'
import AppFormActions from '../../components/common/AppFormActions.vue'
import { useUiStore } from '../../stores/ui'
import { masterService } from '../../services/api/master.service'
import { masterDefinitions, type MasterRequest } from '../../types/master.types'
import { required } from '../../validations/rules'

const route = useRoute()
const router = useRouter()
const ui = useUiStore()
const masterKey = computed(() => String(route.params.masterKey))
const id = computed(() => route.params.id ? Number(route.params.id) : null)
const definition = computed(() => masterDefinitions.find((item) => item.key === masterKey.value))
const form = ref<{ validate: () => Promise<{ valid: boolean }> } | null>(null)
const loading = ref(false)
const model = reactive<MasterRequest>({
  code: '',
  name: '',
  description: '',
  extraData: {},
  isActive: true,
})

async function load(): Promise<void> {
  if (!id.value) return
  loading.value = true
  try {
    const { data } = await masterService.get(masterKey.value, id.value)
    if (data.success && data.data) {
      model.code = data.data.code
      model.name = data.data.name
      model.description = data.data.description ?? ''
      model.extraData = data.data.extraData ?? {}
      model.isActive = data.data.isActive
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
    if (id.value) {
      await masterService.update(masterKey.value, id.value, model)
      ui.notify('Master record updated.', 'success')
    } else {
      await masterService.create(masterKey.value, model)
      ui.notify('Master record created.', 'success')
    }
    await router.push({ name: 'master-list', params: { masterKey: masterKey.value } })
  } finally {
    loading.value = false
  }
}

watch([masterKey, id], () => void load(), { immediate: true })
</script>

<template>
  <div class="pa-6 pa-md-8">
    <AppPageHeader
      :title="`${id ? 'Edit' : 'Create'} ${definition?.title ?? 'Master'}`"
      subtitle="Maintain code, name, status, and master-specific fields"
    />

    <v-card border="sm" elevation="0" rounded="lg" class="pa-6">
      <v-form ref="form" @submit.prevent="submit">
        <v-row>
          <v-col cols="12" md="4">
            <AppTextField v-model="model.code" label="Code" :rules="[required()]" />
          </v-col>
          <v-col cols="12" md="8">
            <AppTextField v-model="model.name" label="Name" :rules="[required()]" />
          </v-col>
          <v-col cols="12">
            <AppTextField v-model="model.description" label="Description" />
          </v-col>
        </v-row>

        <v-divider class="my-4" />

        <v-row>
          <v-col
            v-for="field in definition?.fields ?? []"
            :key="field.key"
            cols="12"
            md="6"
          >
            <AppNumberField
              v-if="field.type === 'number'"
              v-model="model.extraData[field.key] as number"
              :label="field.label"
            />
            <v-checkbox
              v-else-if="field.type === 'boolean'"
              v-model="model.extraData[field.key]"
              :label="field.label"
              hide-details
            />
            <AppTextField
              v-else
              v-model="model.extraData[field.key] as string"
              :label="field.label"
              :rules="field.required ? [required()] : []"
            />
          </v-col>
        </v-row>

        <v-switch v-model="model.isActive" label="Active" color="primary" inset />
        <AppFormActions :loading="loading" @cancel="router.push({ name: 'master-list', params: { masterKey } })" @submit="submit" />
      </v-form>
    </v-card>
  </div>
</template>
