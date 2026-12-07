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
    <section class="auth-showcase">
      <div class="auth-brand">
        <span class="auth-brand-mark"><v-icon size="22">mdi-cube-scan</v-icon></span>
        <span class="auth-brand-copy">
          <strong>INVENTORY</strong>
          <span>BUSINESS MANAGEMENT</span>
        </span>
      </div>

      <div class="auth-showcase-content">
        <div class="auth-kicker"><span /> ONE CLEAR VIEW OF YOUR BUSINESS</div>
        <h1>Make every movement count.</h1>
        <p>
          Bring purchasing, sales, stock and accounts together in a calmer,
          more connected workspace.
        </p>
      </div>

      <div class="auth-capability-row">
        <span class="auth-capability"><v-icon size="15">mdi-package-variant-closed</v-icon> Inventory</span>
        <span class="auth-capability"><v-icon size="15">mdi-swap-horizontal</v-icon> Operations</span>
        <span class="auth-capability"><v-icon size="15">mdi-chart-box-outline</v-icon> Business insights</span>
      </div>
    </section>

    <section class="auth-panel">
      <div class="auth-form-card">
        <div class="auth-form-eyebrow">Your business workspace</div>
        <h2>Welcome back</h2>
        <p>Sign in with your account details to continue.</p>

        <v-form ref="form" class="auth-login-form" @submit.prevent="submit">
          <div class="auth-form-label">Username</div>
          <AppTextField
            v-model="credentials.username"
            label="Enter your username"
            prepend-icon="mdi-account-outline"
            :rules="[rules.required()]"
          />
          <div class="auth-form-label mt-2">Password</div>
          <AppTextField
            v-model="credentials.password"
            label="Enter your password"
            type="password"
            prepend-icon="mdi-lock-outline"
            :rules="rules.password"
          />
          <v-btn
            type="submit"
            block
            color="primary"
            size="large"
            class="auth-submit mt-3"
            :loading="auth.isLoading"
          >
            Sign in
            <v-icon end size="17">mdi-arrow-right</v-icon>
          </v-btn>
        </v-form>

        <div class="auth-secure-note">
          <v-icon size="15">mdi-shield-lock-outline</v-icon>
          Your workspace is protected by secure sign-in
        </div>
      </div>
    </section>
  </div>
</template>
