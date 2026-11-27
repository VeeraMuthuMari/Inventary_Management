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
    defaultTheme: 'inventoryLight',
    themes: {
      inventoryLight: {
        dark: false,
        colors: {
          primary: '#1f4e78',
          secondary: '#64748b',
          surface: '#ffffff',
          background: '#f4f7fb',
          success: '#14805e',
          warning: '#b7791f',
          error: '#b42318',
          info: '#2563eb',
        },
      },
    },
  },
  defaults: {
    VBtn: { height: 40, class: 'text-none' },
    VTextField: { variant: 'outlined', density: 'comfortable' },
    VSelect: { variant: 'outlined', density: 'comfortable' },
  },
})
