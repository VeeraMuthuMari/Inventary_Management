<script setup lang="ts">
import { computed } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useAuthStore } from '../stores/auth'

defineEmits<{ 'toggle-sidebar': [] }>()

const route = useRoute()
const router = useRouter()
const auth = useAuthStore()

const breadcrumbs = computed(() =>
  String(route.meta.breadcrumb ?? route.name ?? 'Dashboard')
    .split('/')
    .filter(Boolean),
)

async function logout(): Promise<void> {
  await auth.logout()
  await router.replace({ name: 'login' })
}
</script>

<template>
  <div class="d-flex align-center px-4 app-header">
    <v-btn
      icon="mdi-menu"
      variant="text"
      class="mr-2"
      @click="$emit('toggle-sidebar')"
    />
    <v-breadcrumbs :items="breadcrumbs" class="pa-0" />
    <v-spacer />
    <v-btn icon="mdi-bell-outline" variant="text" />
    <v-menu>
      <template #activator="{ props }">
        <v-btn v-bind="props" variant="text" class="text-none">
          <v-avatar size="32" color="primary" class="mr-2">
            <span class="text-caption text-white">{{ auth.user?.displayName?.charAt(0) ?? 'U' }}</span>
          </v-avatar>
          {{ auth.user?.displayName ?? 'User' }}
          <v-icon end>mdi-chevron-down</v-icon>
        </v-btn>
      </template>
      <v-list density="compact">
        <v-list-item prepend-icon="mdi-account-outline" title="Profile" />
        <v-list-item prepend-icon="mdi-cog-outline" title="Settings" />
        <v-divider />
        <v-list-item prepend-icon="mdi-logout" title="Sign out" @click="logout" />
      </v-list>
    </v-menu>
  </div>
</template>
