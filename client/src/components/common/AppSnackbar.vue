<script setup lang="ts">
import { useUiStore } from '../../stores/ui'

const ui = useUiStore()
</script>

<template>
  <v-snackbar v-model="ui.snackbar" :color="ui.snackbarColor" location="bottom right" timeout="4000">
    {{ ui.snackbarText }}
  </v-snackbar>
</template>
