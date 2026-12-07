import 'vuetify/styles'
import '@mdi/font/css/materialdesignicons.css'
import * as components from 'vuetify/components'
import * as directives from 'vuetify/directives'
import { createVuetify } from 'vuetify'
import { aliases, mdi } from 'vuetify/iconsets/mdi'

export default createVuetify({
  components,
  directives,
  icons: {
    defaultSet: 'mdi',
    aliases,
    sets: { mdi },
  },
  theme: {
    defaultTheme: localStorage.getItem('inventory-theme') === 'inventoryDark'
      ? 'inventoryDark'
      : 'inventoryLight',
    themes: {
      inventoryLight: {
        dark: false,
        colors: {
          primary: '#ff385c',
          secondary: '#646464',
          surface: '#ffffff',
          background: '#f7f7f7',
          'surface-variant': '#f1f1f1',
          'on-surface': '#222222',
          success: '#178a5b',
          warning: '#b7791f',
          error: '#c62845',
          info: '#397a9e',
        },
      },
      inventoryDark: {
        dark: true,
        colors: {
          primary: '#ff6b81',
          secondary: '#b7b7b7',
          surface: '#202020',
          background: '#141414',
          'surface-variant': '#2b2b2b',
          'on-surface': '#f7f7f7',
          success: '#54c99a',
          warning: '#f1bd72',
          error: '#ff8498',
          info: '#72b4d6',
        },
      },
    },
  },
  defaults: {
    VBtn: { height: 40, class: 'text-none' },
    VTextField: { variant: 'outlined', density: 'comfortable' },
    VSelect: { variant: 'outlined', density: 'comfortable' },
    VAutocomplete: { variant: 'outlined', density: 'comfortable' },
    VCombobox: { variant: 'outlined', density: 'comfortable' },
    VTextarea: { variant: 'outlined', density: 'comfortable' },
    VFileInput: { variant: 'outlined', density: 'comfortable' },
    VCheckbox: { color: 'primary', density: 'comfortable' },
    VRadio: { color: 'primary' },
    VSwitch: { color: 'primary' },
  },
})
