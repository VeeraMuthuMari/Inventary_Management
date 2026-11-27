<script setup lang="ts">
import { reactive, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useAuthStore } from '../../stores/auth'
import { getAuthErrorMessage } from '../../services/auth/auth.service'
import { useUiStore } from '../../stores/ui'
import AppTextField from '../../components/inputs/AppTextField.vue'
import { required, minLength } from '../../validations/rules'

const route = useRoute()
const router = useRouter()
const auth = useAuthStore()
const ui = useUiStore()
const form = ref<{ validate: () => Promise<{ valid: boolean }> } | null>(null)
const credentials = reactive({ username: '', password: '' })
const rules = { required, password: [required(), minLength(6)] }

async function submit(): Promise<void> {
  const result = await form.value?.validate()
  if (!result?.valid) return
  try {
    await auth.login(credentials)
    await router.replace(typeof route.query.redirect === 'string' ? route.query.redirect : '/dashboard')
  } catch (error) {
    ui.notify(getAuthErrorMessage(error), 'error')
  }
}
</script>

<template>
  <div class="auth-page">
    <v-card width="420" elevation="8" rounded="lg" class="auth-card">
      <v-card-text class="pa-8">
        <div class="d-flex align-center mb-8">
          <v-avatar color="primary" size="48" rounded="lg">
            <v-icon color="white" size="28">mdi-package-variant</v-icon>
          </v-avatar>
          <div class="ml-3">
            <div class="text-h6 font-weight-bold">Inventory ERP</div>
            <div class="text-caption text-medium-emphasis">Sign in to your account</div>
          </div>
        </div>

        <v-form ref="form" @submit.prevent="submit">
          <AppTextField
            v-model="credentials.username"
            label="Username"
            prepend-icon="mdi-account-outline"
            :rules="[rules.required()]"
          />
          <AppTextField
            v-model="credentials.password"
            label="Password"
            type="password"
            prepend-icon="mdi-lock-outline"
            :rules="rules.password"
            class="mt-3"
          />
          <v-btn
            type="submit"
            block
            color="primary"
            size="large"
            class="mt-6"
            :loading="auth.isLoading"
          >
            Sign in
          </v-btn>
        </v-form>
      </v-card-text>
    </v-card>
  </div>
</template>
