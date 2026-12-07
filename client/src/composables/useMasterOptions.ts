import { ref } from 'vue'
import { masterService } from '../services/api/master.service'
import type { MasterRecord } from '../types/master.types'

export interface MasterOption extends MasterRecord {
  title: string
}

const masterKeys = [
  'product',
  'customer',
  'supplier',
  'warehouse',
  'category',
  'sub-category',
  'brand',
  'unit',
  'expense-category',
  'payment-mode',
] as const

export type MasterKey = typeof masterKeys[number]

export function useMasterOptions() {
  const records = ref<Record<MasterKey, MasterOption[]>>({
    product: [],
    customer: [],
    supplier: [],
    warehouse: [],
    category: [],
    'sub-category': [],
    brand: [],
    unit: [],
    'expense-category': [],
    'payment-mode': [],
  })
  const loading = ref(false)

  async function load(keys: MasterKey[] = [...masterKeys]): Promise<void> {
    loading.value = true
    try {
      const entries = await Promise.all(keys.map(async (key) => {
        const response = await masterService.list(key, 1, 500)
        const items = response.data.data?.items ?? []
        return [key, items
          .filter((record) => record.isActive)
          .map((record) => ({ ...record, title: `${record.name} (${record.code})` }))] as const
      }))
      records.value = { ...records.value, ...Object.fromEntries(entries) }
    } finally {
      loading.value = false
    }
  }

  function get(key: MasterKey): MasterOption[] {
    return records.value[key]
  }

  function find(key: MasterKey, id?: number): MasterOption | undefined {
    return records.value[key].find((record) => record.id === id)
  }

  return { records, loading, load, get, find }
}
