<script setup lang="ts">
import { computed } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '../stores/auth'
import type { MenuItem } from '../types/menu'

const auth = useAuthStore()
const router = useRouter()
const menuItems = computed(() => [...auth.menus].sort((a, b) => a.order - b.order))

function navigate(item: MenuItem): void {
  if (item.route) void router.push(item.route)
}
</script>

<template>
  <div class="sidebar-brand">
    <v-avatar color="#2f75b5" size="38" rounded="lg">
      <v-icon color="white">mdi-package-variant</v-icon>
    </v-avatar>
    <div>
      <div class="text-white text-subtitle-1 font-weight-bold">Inventory</div>
      <div class="text-caption text-medium-emphasis">ERP</div>
    </div>
  </div>

  <v-divider color="white" opacity="0.08" />

  <v-list nav density="comfortable" class="sidebar-menu px-2" bg-color="transparent">
    <v-list-item
      to="/dashboard"
      prepend-icon="mdi-view-dashboard-outline"
      title="Dashboard"
      rounded="lg"
      active-class="menu-active"
    />

    <template v-for="item in menuItems" :key="item.id">
      <v-list-group v-if="item.children?.length" :value="item.id">
        <template #activator="{ props }">
          <v-list-item
            v-bind="props"
            :prepend-icon="item.icon"
            :title="item.title"
            rounded="lg"
            class="text-white"
          />
        </template>
        <v-list-item
          v-for="child in item.children"
          :key="child.id"
          :prepend-icon="child.icon"
          :title="child.title"
          :to="child.route"
          rounded="lg"
          class="text-white"
          active-class="menu-active"
          @click="navigate(child)"
        />
      </v-list-group>

      <v-list-item
        v-else
        :prepend-icon="item.icon"
        :title="item.title"
        :to="item.route"
        rounded="lg"
        class="text-white"
        active-class="menu-active"
        @click="navigate(item)"
      />
    </template>
  </v-list>
</template>
