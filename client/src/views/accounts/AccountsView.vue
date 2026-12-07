<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import AppPageHeader from '../../components/common/AppPageHeader.vue'
import { useUiStore } from '../../stores/ui'
import { accountingService, type Expense, type Outstanding, type Payment } from '../../services/api/accounting.service'
import { useMasterOptions } from '../../composables/useMasterOptions'

const ui = useUiStore()
const masters = useMasterOptions()
const tab = ref('payments')
const loading = ref(false)
const expenses = ref<Expense[]>([])
const payments = ref<Payment[]>([])
const customerOutstanding = ref<Outstanding[]>([])
const supplierOutstanding = ref<Outstanding[]>([])
const expenseDialog = ref(false)
const paymentDialog = ref(false)
const expenseForm = ref({
  expenseDate: new Date().toISOString().slice(0, 10),
  categoryId: undefined as number | undefined,
  amount: 0,
  paymentMode: 'Cash',
  description: '',
  referenceNumber: '',
})
const paymentForm = ref({
  partyType: 'Customer' as 'Customer' | 'Supplier',
  partyId: undefined as number | undefined,
  documentId: undefined as number | undefined,
  paymentDate: new Date().toISOString().slice(0, 10),
  paymentMode: 'Cash',
  transactionReference: '',
  amount: 0,
  remarks: '',
})
const partyOptions = computed(() => masters.get(paymentForm.value.partyType === 'Customer' ? 'customer' : 'supplier'))
const paymentModes = computed(() => {
  const configured = masters.get('payment-mode').map((item) => item.name)
  return configured.length ? configured : ['Cash', 'UPI', 'Bank Transfer', 'Card', 'Cheque']
})

async function load(): Promise<void> {
  loading.value = true
  try {
    await masters.load(['customer', 'supplier', 'expense-category', 'payment-mode'])
    const [expenseResult, paymentResult, customerResult, supplierResult] = await Promise.all([
      accountingService.expenses(), accountingService.payments(),
      accountingService.customerOutstanding(), accountingService.supplierOutstanding(),
    ])
    expenses.value = expenseResult.data.data?.items ?? []
    payments.value = paymentResult.data.data?.items ?? []
    customerOutstanding.value = customerResult.data.data ?? []
    supplierOutstanding.value = supplierResult.data.data ?? []
  } finally {
    loading.value = false
  }
}

async function saveExpense(): Promise<void> {
  const categoryId = expenseForm.value.categoryId
  if (!categoryId) return ui.notify('Select an expense category.', 'error')
  if (expenseForm.value.amount <= 0) return ui.notify('Expense amount must be greater than zero.', 'error')
  await accountingService.createExpense({ ...expenseForm.value, categoryId })
  expenseDialog.value = false
  ui.notify('Expense posted successfully.', 'success')
  await load()
}

async function savePayment(): Promise<void> {
  const partyId = paymentForm.value.partyId
  if (!partyId) return ui.notify('Select a customer or supplier.', 'error')
  if (paymentForm.value.amount <= 0) return ui.notify('Payment amount must be greater than zero.', 'error')
  await accountingService.createPayment({ ...paymentForm.value, partyId })
  paymentDialog.value = false
  ui.notify('Payment posted successfully.', 'success')
  await load()
}

onMounted(() => void load())
</script>

<template>
  <div class="pa-4 pa-md-7">
    <AppPageHeader title="Accounts & Finance" subtitle="Payments, expenses and outstanding balances">
      <template #actions>
        <v-btn prepend-icon="mdi-cash-plus" variant="outlined" class="mr-2" @click="paymentDialog = true">Add Payment</v-btn>
        <v-btn prepend-icon="mdi-plus" color="primary" @click="expenseDialog = true">Add Expense</v-btn>
      </template>
    </AppPageHeader>

    <v-row class="mb-2">
      <v-col cols="12" md="6">
        <v-card class="pa-5" elevation="0" border="sm">
          <div class="text-caption text-medium-emphasis">CUSTOMER OUTSTANDING</div>
          <div class="text-h5 font-weight-bold mt-2">{{ customerOutstanding.reduce((sum, item) => sum + item.outstandingAmount, 0).toLocaleString('en-IN') }}</div>
        </v-card>
      </v-col>
      <v-col cols="12" md="6">
        <v-card class="pa-5" elevation="0" border="sm">
          <div class="text-caption text-medium-emphasis">SUPPLIER OUTSTANDING</div>
          <div class="text-h5 font-weight-bold mt-2">{{ supplierOutstanding.reduce((sum, item) => sum + item.outstandingAmount, 0).toLocaleString('en-IN') }}</div>
        </v-card>
      </v-col>
    </v-row>

    <v-card elevation="0" border="sm">
      <v-tabs v-model="tab" color="primary">
        <v-tab value="payments">Payments</v-tab><v-tab value="expenses">Expenses</v-tab><v-tab value="outstanding">Outstanding</v-tab>
      </v-tabs>
      <v-card-text>
        <v-progress-linear v-if="loading" indeterminate />
        <v-table v-if="tab === 'payments'">
          <thead><tr><th>Payment</th><th>Party</th><th>Date</th><th>Mode</th><th class="text-right">Amount</th></tr></thead>
          <tbody>
            <tr v-for="item in payments" :key="item.id"><td>{{ item.paymentNumber }}</td><td>{{ item.partyType }} · {{ masters.find(item.partyType === 'Customer' ? 'customer' : 'supplier', item.partyId)?.name ?? `#${item.partyId}` }}</td><td>{{ item.paymentDate }}</td><td>{{ item.paymentMode }}</td><td class="text-right font-weight-bold">{{ item.amount.toLocaleString('en-IN') }}</td></tr>
            <tr v-if="payments.length === 0"><td colspan="5" class="text-center py-8 text-medium-emphasis">No payments recorded</td></tr>
          </tbody>
        </v-table>
        <v-table v-else-if="tab === 'expenses'">
          <thead><tr><th>Expense</th><th>Description</th><th>Date</th><th>Mode</th><th class="text-right">Amount</th></tr></thead>
          <tbody>
            <tr v-for="item in expenses" :key="item.id"><td>{{ item.expenseNumber }}</td><td>{{ item.description || '-' }}</td><td>{{ item.expenseDate }}</td><td>{{ item.paymentMode }}</td><td class="text-right font-weight-bold">{{ item.amount.toLocaleString('en-IN') }}</td></tr>
            <tr v-if="expenses.length === 0"><td colspan="5" class="text-center py-8 text-medium-emphasis">No expenses recorded</td></tr>
          </tbody>
        </v-table>
        <v-row v-else>
          <v-col cols="12" md="6"><div class="text-subtitle-1 font-weight-bold mb-3">Customers</div><v-list><v-list-item v-for="item in customerOutstanding" :key="item.partyId"><v-list-item-title>{{ item.partyName }}</v-list-item-title><v-list-item-subtitle>{{ item.partyCode }}</v-list-item-subtitle><template #append>{{ item.outstandingAmount.toLocaleString('en-IN') }}</template></v-list-item></v-list></v-col>
          <v-col cols="12" md="6"><div class="text-subtitle-1 font-weight-bold mb-3">Suppliers</div><v-list><v-list-item v-for="item in supplierOutstanding" :key="item.partyId"><v-list-item-title>{{ item.partyName }}</v-list-item-title><v-list-item-subtitle>{{ item.partyCode }}</v-list-item-subtitle><template #append>{{ item.outstandingAmount.toLocaleString('en-IN') }}</template></v-list-item></v-list></v-col>
        </v-row>
      </v-card-text>
    </v-card>

    <v-dialog v-model="expenseDialog" max-width="560">
      <v-card><v-card-title>Post Expense</v-card-title><v-card-text><v-row>
        <v-col cols="12" sm="6"><v-text-field v-model="expenseForm.expenseDate" type="date" label="Expense date" /></v-col>
        <v-col cols="12" sm="6"><v-autocomplete v-model="expenseForm.categoryId" :items="masters.get('expense-category')" item-title="title" item-value="id" label="Expense category" :loading="masters.loading.value" /></v-col>
        <v-col cols="12" sm="6"><v-text-field v-model.number="expenseForm.amount" type="number" label="Amount" /></v-col>
        <v-col cols="12" sm="6"><v-select v-model="expenseForm.paymentMode" :items="paymentModes" label="Payment mode" /></v-col>
        <v-col cols="12"><v-text-field v-model="expenseForm.description" label="Description" /></v-col><v-col cols="12"><v-text-field v-model="expenseForm.referenceNumber" label="Reference number" /></v-col>
      </v-row></v-card-text><v-card-actions><v-spacer /><v-btn variant="text" @click="expenseDialog=false">Cancel</v-btn><v-btn color="primary" @click="saveExpense">Post Expense</v-btn></v-card-actions></v-card>
    </v-dialog>

    <v-dialog v-model="paymentDialog" max-width="560">
      <v-card><v-card-title>Post Payment</v-card-title><v-card-text><v-row>
        <v-col cols="12" sm="6"><v-select v-model="paymentForm.partyType" :items="['Customer','Supplier']" label="Party type" /></v-col>
        <v-col cols="12" sm="6"><v-autocomplete v-model="paymentForm.partyId" :items="partyOptions" item-title="title" item-value="id" :label="paymentForm.partyType" :loading="masters.loading.value" /></v-col>
        <v-col cols="12" sm="6"><v-text-field v-model="paymentForm.paymentDate" type="date" label="Payment date" /></v-col>
        <v-col cols="12" sm="6"><v-text-field v-model.number="paymentForm.amount" type="number" label="Amount" /></v-col>
        <v-col cols="12" sm="6"><v-select v-model="paymentForm.paymentMode" :items="paymentModes" label="Payment mode" /></v-col>
        <v-col cols="12" sm="6"><v-text-field v-model="paymentForm.transactionReference" label="Transaction reference" /></v-col>
        <v-col cols="12"><v-text-field v-model="paymentForm.remarks" label="Remarks" /></v-col>
      </v-row></v-card-text><v-card-actions><v-spacer /><v-btn variant="text" @click="paymentDialog=false">Cancel</v-btn><v-btn color="primary" @click="savePayment">Post Payment</v-btn></v-card-actions></v-card>
    </v-dialog>
  </div>
</template>
