<script setup lang="ts">
import { useAuthStore } from '../../stores/auth'

const auth = useAuthStore()
</script>

<template>
  <div class="pa-6 pa-md-8">
    <div class="d-flex align-center justify-space-between mb-6">
      <div>
        <h1 class="text-h5 font-weight-bold">Dashboard</h1>
        <p class="text-body-2 text-medium-emphasis mt-1">Welcome back, {{ auth.user?.displayName ?? 'User' }}</p>
      </div>
    </div>

    <v-row>
      <v-col v-for="label in ['Purchase', 'Sales', 'Inventory', 'Receivables']" :key="label" cols="12" sm="6" lg="3">
        <v-card border="sm" elevation="0" rounded="lg" class="pa-5">
          <div class="d-flex align-center justify-space-between">
            <span class="text-body-2 text-medium-emphasis">{{ label }}</span>
            <v-avatar size="40" color="primary" variant="tonal">
              <v-icon>mdi-chart-box-outline</v-icon>
            </v-avatar>
          </div>
          <div class="text-h6 font-weight-bold mt-4">Available after module setup</div>
        </v-card>
      </v-col>
    </v-row>

    <v-row class="mt-2">
      <v-col cols="12" lg="8">
        <v-card border="sm" elevation="0" rounded="lg" min-height="320">
          <v-card-title>Recent activity</v-card-title>
          <v-card-text class="text-medium-emphasis">
            Activity will appear here after the business modules are connected.
          </v-card-text>
        </v-card>
      </v-col>
      <v-col cols="12" lg="4">
        <v-card border="sm" elevation="0" rounded="lg" min-height="320">
          <v-card-title>Alerts</v-card-title>
          <v-card-text class="text-medium-emphasis">
            System alerts and stock notifications will appear here.
          </v-card-text>
        </v-card>
      </v-col>
    </v-row>
  </div>
</template>
