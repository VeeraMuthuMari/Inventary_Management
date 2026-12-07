<script setup lang="ts">
import { computed } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useAuthStore } from '../stores/auth'
import type { MenuItem } from '../types/menu'

const props = defineProps<{ collapsed?: boolean }>()
defineEmits<{ toggle: [] }>()

const auth = useAuthStore()
const router = useRouter()
const route = useRoute()
const menuItems = computed(() => [...auth.menus].sort((a, b) => a.order - b.order))
const operationItems = computed(() => menuItems.value.filter((item) => item.title !== 'Masters'))
const setupItems = computed(() => menuItems.value.filter((item) => item.title === 'Masters'))
const activeMenuId = computed(() =>
  menuItems.value.find((item) =>
    item.children?.some((child) =>
      child.route && (route.path === child.route || route.path.startsWith(`${child.route}/`)),
    ),
  )?.id,
)

function isActive(item: MenuItem): boolean {
  return activeMenuId.value === item.id
}

function navigate(item: MenuItem): void {
  const destination = item.route ?? item.children?.[0]?.route
  if (destination) void router.push(destination)
}
</script>

<template>
  <div class="sidebar-shell" :class="{ 'sidebar-shell-collapsed': props.collapsed }">
    <div class="sidebar-brand">
      <div class="brand-mark"><v-icon size="21">mdi-asterisk</v-icon></div>
      <div v-if="!props.collapsed" class="brand-lockup">
        <div class="brand-name">NORTHSTAR</div>
        <div class="brand-caption">INVENTORY SUITE</div>
      </div>
      <v-spacer />
      <v-icon v-if="!props.collapsed" class="sidebar-online-icon" size="12">mdi-circle</v-icon>
    </div>

    <div v-if="!props.collapsed" class="sidebar-workspace">
      <div class="workspace-avatar"><v-icon size="17">mdi-office-building-outline</v-icon></div>
      <div class="sidebar-workspace-copy">
        <span>ACTIVE WORKSPACE</span>
        <strong>Inventory Operations</strong>
      </div>
      <v-icon size="15" class="sidebar-workspace-chevron">mdi-chevron-down</v-icon>
    </div>

    <div class="sidebar-menu-scroll">
      <div v-if="!props.collapsed" class="sidebar-section">Workspace</div>
      <v-list nav density="comfortable" class="sidebar-menu" bg-color="transparent">
        <v-tooltip :text="props.collapsed ? 'Dashboard' : ''" location="right">
          <template #activator="{ props: tipProps }">
            <v-list-item
              v-bind="props.collapsed ? tipProps : {}"
              to="/dashboard"
              prepend-icon="mdi-view-dashboard-outline"
              title="Dashboard"
              rounded="lg"
              active-class="sidebar-link-active"
            />
          </template>
        </v-tooltip>

        <div v-if="!props.collapsed" class="sidebar-section sidebar-section-spaced">Operations</div>
        <template v-for="item in operationItems" :key="item.id">
          <v-tooltip v-if="props.collapsed" :text="item.title" location="right">
            <template #activator="{ props: tipProps }">
              <v-list-item
                v-bind="tipProps"
                :prepend-icon="item.icon"
                :title="item.title"
                :active="isActive(item)"
                rounded="lg"
                active-class="sidebar-link-active"
                @click="navigate(item)"
              />
            </template>
          </v-tooltip>

          <v-list-group v-else-if="item.children?.length" :value="item.id">
            <template #activator="{ props: groupProps }">
              <v-list-item
                v-bind="groupProps"
                :prepend-icon="item.icon"
                :title="item.title"
                :active="isActive(item)"
                rounded="lg"
                class="sidebar-group-title"
                active-class="sidebar-link-active"
              />
            </template>
            <v-list-item
              v-for="child in item.children"
              :key="child.id"
              :prepend-icon="child.icon"
              :title="child.title"
              :to="child.route"
              rounded="lg"
              class="sidebar-child"
              active-class="sidebar-link-active"
            />
          </v-list-group>

          <v-list-item
            v-else
            :prepend-icon="item.icon"
            :title="item.title"
            :to="item.route"
            rounded="lg"
            class="sidebar-group-title"
            active-class="sidebar-link-active"
            @click="navigate(item)"
          />
        </template>

        <template v-if="setupItems.length">
          <div v-if="!props.collapsed" class="sidebar-section sidebar-section-spaced">Setup</div>
          <template v-for="item in setupItems" :key="item.id">
            <v-tooltip v-if="props.collapsed" :text="item.title" location="right">
              <template #activator="{ props: tipProps }">
                <v-list-item
                  v-bind="tipProps"
                  :prepend-icon="item.icon"
                  :title="item.title"
                  :active="isActive(item)"
                  rounded="lg"
                  active-class="sidebar-link-active"
                  @click="navigate(item)"
                />
              </template>
            </v-tooltip>
            <v-list-group v-else :value="item.id">
              <template #activator="{ props: groupProps }">
                <v-list-item
                  v-bind="groupProps"
                  :prepend-icon="item.icon"
                  :title="item.title"
                  :active="isActive(item)"
                  rounded="lg"
                  class="sidebar-group-title"
                  active-class="sidebar-link-active"
                />
              </template>
              <v-list-item
                v-for="child in item.children ?? []"
                :key="child.id"
                :prepend-icon="child.icon"
                :title="child.title"
                :to="child.route"
                rounded="lg"
                class="sidebar-child"
                active-class="sidebar-link-active"
              />
            </v-list-group>
          </template>
        </template>
      </v-list>
    </div>

    <div class="sidebar-footer">
      <v-avatar size="38" class="sidebar-profile-avatar">
        <span>{{ auth.user?.displayName?.charAt(0) ?? 'U' }}</span>
      </v-avatar>
      <div v-if="!props.collapsed" class="sidebar-profile-copy">
        <strong>{{ auth.user?.displayName ?? 'Workspace user' }}</strong>
        <span>Signed in securely</span>
      </div>
      <v-icon v-if="!props.collapsed" size="17" class="sidebar-footer-menu">mdi-dots-horizontal</v-icon>
    </div>
  </div>
</template>
