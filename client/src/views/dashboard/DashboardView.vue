<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '../../stores/auth'
import { purchaseService } from '../../services/api/purchase.service'
import { salesService } from '../../services/api/sales.service'
import { inventoryService } from '../../services/api/inventory.service'
import { dashboardService, type DashboardData } from '../../services/api/dashboard.service'

const auth = useAuthStore()
const router = useRouter()
const today = new Intl.DateTimeFormat('en-IN', {
  weekday: 'long',
  day: 'numeric',
  month: 'long',
  year: 'numeric',
}).format(new Date())
const loading = ref(true)
const purchaseDocs = ref<any[]>([])
const salesDocs = ref<any[]>([])
const stockItems = ref<any[]>([])
const lowStockCount = ref(0)
const dashboardSummary = ref<DashboardData | null>(null)
const currency = new Intl.NumberFormat('en-IN', { style: 'currency', currency: 'INR', maximumFractionDigits: 0 })

const metrics = computed(() => {
  if (dashboardSummary.value) {
    const summary = dashboardSummary.value
    return {
      sales: summary.totalSales,
      purchases: summary.totalPurchases,
      stockValue: summary.stockValue,
      profit: summary.netProfit,
      receivables: summary.customerOutstanding,
      payables: summary.supplierOutstanding,
    }
  }
  const sales = salesDocs.value
    .filter((item) => item.documentType === 'SalesInvoice')
    .reduce((sum, item) => sum + Number(item.grandTotal ?? 0), 0)
  const purchases = purchaseDocs.value
    .filter((item) => item.documentType === 'PurchaseInvoice')
    .reduce((sum, item) => sum + Number(item.grandTotal ?? 0), 0)
  const stockValue = stockItems.value.reduce(
    (sum, item) => sum + Number(item.quantity ?? 0) * Number(item.weightedAverageCost ?? 0),
    0,
  )
  const receivables = salesDocs.value
    .filter((item) => item.documentType === 'SalesInvoice')
    .reduce((sum, item) => sum + Math.max(
      0,
      Number(item.outstandingAmount ?? (Number(item.grandTotal ?? 0) - Number(item.receivedAmount ?? 0))),
    ), 0)
  const payables = purchaseDocs.value
    .filter((item) => item.documentType === 'PurchaseInvoice')
    .reduce((sum, item) => sum + Math.max(0, Number(item.grandTotal ?? 0) - Number(item.paidAmount ?? 0)), 0)
  return { sales, purchases, stockValue, profit: sales - purchases, receivables, payables }
})

const metricCards = computed(() => [
  { label: 'Total Sales', value: currency.format(metrics.value.sales), icon: 'mdi-trending-up', color: 'primary', trend: 'Live posted data', positive: true },
  { label: 'Total Purchase', value: currency.format(metrics.value.purchases), icon: 'mdi-truck-outline', color: 'info', trend: 'Live posted data', positive: true },
  { label: 'Stock Value', value: currency.format(metrics.value.stockValue), icon: 'mdi-package-variant-closed', color: 'success', trend: 'Weighted average', positive: true },
  { label: 'Net Profit', value: currency.format(metrics.value.profit), icon: 'mdi-finance', color: 'warning', trend: 'Sales minus purchases', positive: metrics.value.profit >= 0 },
  { label: 'Customer Outstanding', value: currency.format(metrics.value.receivables), icon: 'mdi-account-arrow-right-outline', color: 'error', trend: 'Unsettled invoices', positive: false },
  { label: 'Supplier Outstanding', value: currency.format(metrics.value.payables), icon: 'mdi-account-arrow-left-outline', color: 'secondary', trend: 'Unsettled invoices', positive: false },
])

const monthlySales = computed(() => dashboardSummary.value
  ? normalizeMonthlySeries(dashboardSummary.value.monthlySales)
  : buildMonthlySeries(salesDocs.value, 'SalesInvoice'))
const monthlyPurchases = computed(() => dashboardSummary.value
  ? normalizeMonthlySeries(dashboardSummary.value.monthlyPurchases)
  : buildMonthlySeries(purchaseDocs.value, 'PurchaseInvoice'))
const chartMax = computed(() => Math.max(
  ...monthlySales.value.map((item) => item.value),
  ...monthlyPurchases.value.map((item) => item.value),
  1,
))

const topItems = computed(() => {
  if (dashboardSummary.value?.topSellingItems.length) {
    return dashboardSummary.value.topSellingItems.map((item) => ({
      name: item.productName,
      quantity: item.quantity,
    }))
  }
  const totals = new Map<number, number>()
  for (const document of salesDocs.value.filter((item) => item.documentType === 'SalesInvoice')) {
    for (const line of document.lines ?? []) {
      totals.set(line.productId, (totals.get(line.productId) ?? 0) + Number(line.quantity ?? 0))
    }
  }
  return [...totals.entries()]
    .sort((a, b) => b[1] - a[1])
    .slice(0, 5)
    .map(([productId, quantity]) => ({ name: `Item #${productId}`, quantity }))
})

const recentActivity = computed(() =>
  [
    ...salesDocs.value.map((item) => ({ ...item, activityType: 'Sales', date: item.documentDate })),
    ...purchaseDocs.value.map((item) => ({ ...item, activityType: 'Purchase', date: item.documentDate })),
  ].sort((a, b) => String(b.date).localeCompare(String(a.date))).slice(0, 7),
)

function buildMonthlySeries(docs: any[], documentType: string) {
  const months = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec']
  const totals = Array(12).fill(0)
  for (const item of docs) {
    if (item.documentType !== documentType) continue
    const date = new Date(item.documentDate)
    if (!Number.isNaN(date.getTime())) totals[date.getMonth()] += Number(item.grandTotal ?? 0)
  }
  return months.map((label, index) => ({ label, value: totals[index] }))
}

function normalizeMonthlySeries(rows: Array<{ month: string; amount: number }>) {
  const months = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec']
  return months.map((label) => ({
    label,
    value: rows
      .filter((row) => row.month?.startsWith(label))
      .reduce((sum, row) => sum + Number(row.amount ?? 0), 0),
  }))
}

async function loadDashboard(): Promise<void> {
  loading.value = true
  try {
    const [purchase, sales, stock, lowStock, summary] = await Promise.all([
      purchaseService.list(undefined, 1, 1000),
      salesService.list(undefined, 1, 1000),
      inventoryService.stock(1, 1000),
      inventoryService.lowStock(1, 1),
      dashboardService.get(),
    ])
    purchaseDocs.value = purchase.data.data?.items ?? []
    salesDocs.value = sales.data.data?.items ?? []
    stockItems.value = stock.data.data?.items ?? []
    dashboardSummary.value = summary.data.data ?? null
    lowStockCount.value = summary.data.data?.lowStockItems ?? lowStock.data.data?.totalCount ?? 0
  } finally {
    loading.value = false
  }
}

function createSalesInvoice(): void {
  void router.push({ name: 'sales-create', params: { documentType: 'SalesInvoice' } })
}

function createPurchaseInvoice(): void {
  void router.push({ name: 'purchase-create', params: { documentType: 'PurchaseInvoice' } })
}

function createProduct(): void {
  void router.push({
    name: 'master-list',
    params: { masterKey: 'product' },
    query: { create: 'new' },
  })
}

onMounted(() => void loadDashboard())
</script>

<template>
  <div class="pa-4 pa-md-7 dashboard-page">
    <div class="dashboard-hero mb-5">
      <div>
        <div class="text-caption text-medium-emphasis mb-2">BUSINESS WORKSPACE <span class="dashboard-hero-dot">/</span> TODAY</div>
        <h1 class="text-h4 font-weight-bold">Good to see you, {{ auth.user?.displayName ?? 'User' }}</h1>
        <p class="text-body-2 text-medium-emphasis mt-2 mb-0">{{ today }} <span class="dashboard-hero-dot">·</span> Your live operations at a glance.</p>
      </div>
      <div class="dashboard-quick-actions">
        <v-btn variant="outlined" prepend-icon="mdi-package-variant" @click="createProduct">New product</v-btn>
        <v-btn variant="outlined" prepend-icon="mdi-truck-outline" @click="createPurchaseInvoice">New purchase</v-btn>
        <v-btn color="primary" prepend-icon="mdi-receipt-text-plus-outline" @click="createSalesInvoice">New sale</v-btn>
        <v-btn icon="mdi-refresh" variant="outlined" :loading="loading" @click="loadDashboard" />
      </div>
    </div>

    <v-row>
      <v-col v-for="card in metricCards" :key="card.label" cols="12" sm="6" lg="4" xl="2">
        <v-card class="metric-card pa-5" elevation="0">
          <div class="d-flex align-center justify-space-between">
            <span class="text-body-2 text-medium-emphasis">{{ card.label }}</span>
            <v-avatar size="40" :color="card.color" variant="tonal" rounded="lg">
              <v-icon size="20">{{ card.icon }}</v-icon>
            </v-avatar>
          </div>
          <div class="text-h5 font-weight-bold mt-4" :class="{ 'trend-negative': !card.positive }">
            {{ card.value }}
          </div>
          <div class="d-flex align-center text-caption mt-3" :class="card.positive ? 'trend-positive' : 'trend-negative'">
            <v-icon size="14" class="mr-1">{{ card.positive ? 'mdi-arrow-up-right' : 'mdi-arrow-down-right' }}</v-icon>
            {{ card.trend }}
          </div>
        </v-card>
      </v-col>
    </v-row>

    <v-row class="mt-1">
      <v-col cols="12" lg="8">
        <v-card class="chart-card pa-5" elevation="0">
          <div class="d-flex align-center justify-space-between mb-2">
            <div>
              <div class="text-subtitle-1 font-weight-bold">Sales overview</div>
              <div class="text-caption text-medium-emphasis">Monthly performance</div>
            </div>
            <div class="d-flex ga-4 text-caption">
              <span><v-icon size="10" color="primary">mdi-circle</v-icon> Sales</span>
              <span><v-icon size="10" color="info">mdi-circle</v-icon> Purchases</span>
            </div>
          </div>
          <div class="chart-bars chart-grid">
            <div
              v-for="(month, index) in monthlySales"
              :key="month.label"
              class="d-flex flex-column align-center justify-end flex-grow-1"
              style="height: 100%"
            >
              <div class="d-flex align-end justify-center ga-1" style="height: 190px">
                <div class="chart-bar" :title="month.label" :style="{ height: `${Math.max(4, month.value / chartMax * 180)}px` }" />
                <div
                  class="chart-bar"
                  :style="{
                    height: `${Math.max(4, monthlyPurchases[index].value / chartMax * 180)}px`,
                    background: 'linear-gradient(180deg, rgb(var(--v-theme-info)), rgba(var(--v-theme-info), 0.38))',
                  }"
                />
              </div>
              <span class="text-caption text-medium-emphasis mt-2">{{ month.label }}</span>
            </div>
          </div>
        </v-card>
      </v-col>

      <v-col cols="12" lg="4">
        <v-card class="chart-card pa-5" elevation="0">
          <div class="text-subtitle-1 font-weight-bold">Top selling items</div>
          <div class="text-caption text-medium-emphasis mb-5">From posted sales invoices</div>
          <v-skeleton-loader v-if="loading" type="list-item-two-line@5" />
          <div v-else-if="topItems.length === 0" class="text-body-2 text-medium-emphasis py-10 text-center">
            No posted sales yet
          </div>
          <div v-else>
            <div v-for="(item, index) in topItems" :key="item.name" class="mini-table-row d-flex align-center">
              <v-avatar size="34" color="primary" variant="tonal" class="mr-3">{{ index + 1 }}</v-avatar>
              <div class="flex-grow-1">
                <div class="text-body-2 font-weight-medium">{{ item.name }}</div>
                <div class="progress-track mt-2">
                  <div class="progress-fill" :style="{ width: `${topItems[0].quantity ? item.quantity / topItems[0].quantity * 100 : 0}%` }" />
                </div>
              </div>
              <div class="text-body-2 font-weight-bold ml-4">{{ item.quantity }}</div>
            </div>
          </div>
        </v-card>
      </v-col>
    </v-row>

    <v-row>
      <v-col cols="12" lg="8">
        <v-card class="premium-card" elevation="0">
          <v-card-title class="d-flex align-center justify-space-between">
            <span>Recent activity</span>
            <v-chip size="small" variant="tonal" color="primary">{{ recentActivity.length }} records</v-chip>
          </v-card-title>
          <v-list class="px-2">
            <v-list-item v-for="item in recentActivity" :key="`${item.activityType}-${item.id}`">
              <template #prepend>
                <v-avatar size="38" :color="item.activityType === 'Sales' ? 'success' : 'info'" variant="tonal">
                  <v-icon>{{ item.activityType === 'Sales' ? 'mdi-cart-outline' : 'mdi-truck-outline' }}</v-icon>
                </v-avatar>
              </template>
              <v-list-item-title>{{ item.documentNumber }}</v-list-item-title>
              <v-list-item-subtitle>{{ item.activityType }} · {{ item.status }}</v-list-item-subtitle>
              <template #append>
                <span class="text-body-2 font-weight-bold">{{ currency.format(item.grandTotal ?? 0) }}</span>
              </template>
            </v-list-item>
            <v-list-item v-if="recentActivity.length === 0" title="No recent transactions" subtitle="Posted sales and purchase records will appear here" />
          </v-list>
        </v-card>
      </v-col>
      <v-col cols="12" lg="4">
        <v-card class="premium-card pa-5" elevation="0" min-height="260">
          <div class="d-flex align-center justify-space-between">
            <div>
              <div class="text-subtitle-1 font-weight-bold">Inventory health</div>
              <div class="text-caption text-medium-emphasis">Stock attention needed</div>
            </div>
            <v-avatar color="warning" variant="tonal"><v-icon>mdi-alert-outline</v-icon></v-avatar>
          </div>
          <div class="d-flex align-end justify-space-between mt-8">
            <div>
              <div class="text-h3 font-weight-bold">{{ lowStockCount }}</div>
              <div class="text-caption text-medium-emphasis">Low stock items</div>
            </div>
            <v-chip color="warning" variant="tonal">{{ stockItems.length }} balances tracked</v-chip>
          </div>
        </v-card>
      </v-col>
    </v-row>
  </div>
</template>
