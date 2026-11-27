<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import AppPageHeader from '../../components/common/AppPageHeader.vue'
import { masterService } from '../../services/api/master.service'
import { masterDefinitions, type MasterRecord } from '../../types/master.types'

const route = useRoute()
const router = useRouter()
const masterKey = computed(() => String(route.params.masterKey))
const id = computed(() => Number(route.params.id))
const definition = computed(() => masterDefinitions.find((item) => item.key === masterKey.value))
const record = ref<MasterRecord | null>(null)

async function load(): Promise<void> {
  const { data } = await masterService.get(masterKey.value, id.value)
  if (data.success && data.data) record.value = data.data
}

watch([masterKey, id], () => void load(), { immediate: true })
</script>

<template>
  <div class="pa-6 pa-md-8">
    <AppPageHeader :title="`${definition?.title ?? 'Master'} Details`">
      <template #actions>
        <v-btn variant="outlined" prepend-icon="mdi-arrow-left" @click="router.push({ name: 'master-list', params: { masterKey } })">
          Back
        </v-btn>
        <v-btn color="primary" prepend-icon="mdi-pencil" class="ml-2" @click="router.push({ name: 'master-edit', params: { masterKey, id } })">
          Edit
        </v-btn>
      </template>
    </AppPageHeader>

    <v-card v-if="record" border="sm" elevation="0" rounded="lg" class="pa-6">
      <v-row>
        <v-col cols="12" md="4"><span class="text-caption text-medium-emphasis">Code</span><div class="text-body-1 font-weight-medium">{{ record.code }}</div></v-col>
        <v-col cols="12" md="8"><span class="text-caption text-medium-emphasis">Name</span><div class="text-body-1 font-weight-medium">{{ record.name }}</div></v-col>
        <v-col cols="12"><span class="text-caption text-medium-emphasis">Description</span><div>{{ record.description || '-' }}</div></v-col>
        <v-col cols="12" md="6"><span class="text-caption text-medium-emphasis">Status</span><div>{{ record.isActive ? 'Active' : 'Inactive' }}</div></v-col>
        <v-col v-for="field in definition?.fields ?? []" :key="field.key" cols="12" md="6">
          <span class="text-caption text-medium-emphasis">{{ field.label }}</span>
          <div>{{ record.extraData[field.key] ?? '-' }}</div>
        </v-col>
      </v-row>
    </v-card>
  </div>
</template>
