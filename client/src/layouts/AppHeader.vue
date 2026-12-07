<script setup lang="ts">
import { computed, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useAuthStore } from '../stores/auth'
import { useUiStore } from '../stores/ui'
import { useTheme } from 'vuetify'

defineEmits<{ 'toggle-sidebar': [] }>()

const router = useRouter()
const route = useRoute()
const auth = useAuthStore()
const ui = useUiStore()
const theme = useTheme()
const searchTerm = ref('')
const searchItems = computed(() => [
  { title: 'Dashboard', value: '/dashboard' },
  ...auth.menus.flatMap((item) => [
    ...(item.route ? [{ title: item.title, value: item.route }] : []),
    ...(item.children ?? [])
      .filter((child) => child.route)
      .flatMap((child) => child.route
        ? [{ title: `${item.title} / ${child.title}`, value: child.route }]
        : []),
  ]),
])
const currentBreadcrumb = computed(() =>
  String(route.meta.breadcrumb ?? 'Business workspace')
    .split('/')
    .map((part) => part.replaceAll('-', ' ').replace(/\b\w/g, (letter) => letter.toUpperCase()))
    .join('  /  '),
)
const currentMenu = computed(() => auth.menus.find((item) =>
  currentBreadcrumb.value.startsWith(`${item.title.toLowerCase()}/`) ||
  item.children?.some((child) => child.route && route.path.startsWith(child.route)),
))
function toggleTheme(): void {
  ui.toggleTheme()
  theme.change(ui.theme)
}

function navigateToSearchResult(path: string | null): void {
  if (!path) return
  searchTerm.value = ''
  void router.push(path)
}

async function logout(): Promise<void> {
  await auth.logout()
  await router.replace({ name: 'login' })
}

</script>

<template>
  <div class="app-header">
    <div class="header-primary d-flex align-center px-5">
      <v-btn icon="mdi-menu" variant="text" class="header-menu-button mr-3" aria-label="Toggle navigation" @click="$emit('toggle-sidebar')" />
      <div class="header-context">
        <div class="header-context-title">{{ currentMenu?.title ?? 'Dashboard' }}</div>
        <div class="header-context-subtitle">{{ currentBreadcrumb }}</div>
      </div>
      <v-spacer />
      <v-autocomplete
        class="header-search"
        prepend-inner-icon="mdi-magnify"
        placeholder="Search pages and modules"
        v-model:search="searchTerm"
        :items="searchItems"
        item-title="title"
        item-value="value"
        variant="outlined"
        density="compact"
        hide-details
        clearable
        @update:model-value="navigateToSearchResult"
      />
      <v-btn
        :icon="ui.theme === 'inventoryLight' ? 'mdi-weather-night' : 'mdi-white-balance-sunny'"
        variant="text"
        class="header-utility-button ml-3"
        aria-label="Toggle color theme"
        @click="toggleTheme"
      />
      <v-menu>
        <template #activator="{ props }">
          <v-btn v-bind="props" variant="text" class="text-none user-menu-button ml-3">
            <v-avatar size="36" class="header-user-avatar mr-2">
              <span class="text-caption font-weight-bold">{{ auth.user?.displayName?.charAt(0) ?? 'U' }}</span>
            </v-avatar>
            <span class="user-display-name">{{ auth.user?.displayName ?? 'User' }}</span>
            <v-icon size="14">mdi-chevron-down</v-icon>
          </v-btn>
        </template>
        <v-list density="compact">
          <v-list-item :title="auth.user?.displayName ?? 'Signed in user'" subtitle="Workspace account" prepend-icon="mdi-account-circle-outline" />
          <v-divider class="my-1" />
          <v-list-item prepend-icon="mdi-logout" title="Sign out" @click="logout" />
        </v-list>
      </v-menu>
    </div>
  </div>
</template>
