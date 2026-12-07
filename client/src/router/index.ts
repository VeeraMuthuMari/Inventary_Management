import { createRouter, createWebHistory } from 'vue-router'
import { useAuthStore } from '../stores/auth'
import AuthLayout from '../layouts/AuthLayout.vue'
import DashboardLayout from '../layouts/DashboardLayout.vue'
import LoginView from '../views/auth/LoginView.vue'
import DashboardView from '../views/dashboard/DashboardView.vue'
import MasterList from '../views/masters/MasterList.vue'
import MasterForm from '../views/masters/MasterForm.vue'
import MasterView from '../views/masters/MasterView.vue'
import ProductForm from '../views/masters/ProductForm.vue'
import PurchaseList from '../views/purchase/PurchaseList.vue'
import PurchaseForm from '../views/purchase/PurchaseForm.vue'
import PurchaseView from '../views/purchase/PurchaseView.vue'
import PurchaseReportView from '../views/purchase/PurchaseReportView.vue'
import SalesList from '../views/sales/SalesList.vue'
import SalesForm from '../views/sales/SalesForm.vue'
import SalesView from '../views/sales/SalesView.vue'
import SalesReportView from '../views/sales/SalesReportView.vue'
import InventoryDashboard from '../views/inventory/InventoryDashboard.vue'
import InventoryMovementsList from '../views/inventory/InventoryMovementsList.vue'
import InventoryMovementView from '../views/inventory/InventoryMovementView.vue'
import AccountsView from '../views/accounts/AccountsView.vue'
import PosView from '../views/sales/PosView.vue'

const router = createRouter({
  history: createWebHistory(),
  routes: [
    {
      path: '/auth',
      component: AuthLayout,
      meta: { public: true },
      children: [
        { path: 'login', name: 'login', component: LoginView },
      ],
    },
    {
      path: '/',
      component: DashboardLayout,
      children: [
        { path: '', redirect: '/dashboard' },
        {
          path: 'dashboard',
          name: 'dashboard',
          component: DashboardView,
          meta: { breadcrumb: 'Dashboard' },
        },
        { path: 'masters/product/create', name: 'product-create', component: ProductForm, meta: { breadcrumb: 'Masters/Product/Create' } },
        { path: 'masters/product/:id/edit', name: 'product-edit', component: ProductForm, meta: { breadcrumb: 'Masters/Product/Edit' } },
        { path: 'masters/:masterKey', name: 'master-list', component: MasterList, meta: { breadcrumb: 'Masters' } },
        { path: 'masters/:masterKey/create', name: 'master-create', component: MasterForm, meta: { breadcrumb: 'Masters/Create' } },
        { path: 'masters/:masterKey/:id/edit', name: 'master-edit', component: MasterForm, meta: { breadcrumb: 'Masters/Edit' } },
        { path: 'masters/:masterKey/:id', name: 'master-view', component: MasterView, meta: { breadcrumb: 'Masters/View' } },
        { path: 'purchase/requisition', name: 'purchase-requisition', component: PurchaseList, meta: { breadcrumb: 'Purchase/Requisition' } },
        { path: 'purchase/order', name: 'purchase-order', component: PurchaseList, meta: { breadcrumb: 'Purchase/Order' } },
        { path: 'purchase/grn', name: 'grn', component: PurchaseList, meta: { breadcrumb: 'Purchase/GRN' } },
        { path: 'purchase/invoice', name: 'purchase-invoice', component: PurchaseList, meta: { breadcrumb: 'Purchase/Invoice' } },
        { path: 'purchase/return', name: 'purchase-return', component: PurchaseList, meta: { breadcrumb: 'Purchase/Return' } },
        { path: 'purchase/debit-note', name: 'debit-note', component: PurchaseList, meta: { breadcrumb: 'Purchase/Debit Note' } },
        { path: 'purchase/payment', name: 'supplier-payment', component: PurchaseList, meta: { breadcrumb: 'Purchase/Payment' } },
        { path: 'purchase/:documentType/create', name: 'purchase-create', component: PurchaseForm, meta: { breadcrumb: 'Purchase/Create' } },
        { path: 'purchase/:documentType/:id/edit', name: 'purchase-edit', component: PurchaseForm, meta: { breadcrumb: 'Purchase/Edit' } },
        { path: 'purchase/document/:id', name: 'purchase-view', component: PurchaseView, meta: { breadcrumb: 'Purchase/View' } },
        { path: 'purchase/reports/register', name: 'purchase-register-report', component: PurchaseReportView, meta: { breadcrumb: 'Purchase/Reports/Register' } },
        { path: 'sales/quotation', name: 'sales-quotation', component: SalesList, meta: { breadcrumb: 'Sales/Quotation' } },
        { path: 'sales/order', name: 'sales-order', component: SalesList, meta: { breadcrumb: 'Sales/Order' } },
        { path: 'sales/delivery', name: 'delivery-challan', component: SalesList, meta: { breadcrumb: 'Sales/Delivery' } },
        { path: 'sales/invoice', name: 'sales-invoice', component: SalesList, meta: { breadcrumb: 'Sales/Invoice' } },
        { path: 'sales/return', name: 'sales-return', component: SalesList, meta: { breadcrumb: 'Sales/Return' } },
        { path: 'sales/credit-note', name: 'credit-note', component: SalesList, meta: { breadcrumb: 'Sales/Credit Note' } },
        { path: 'sales/receipt', name: 'customer-receipt', component: SalesList, meta: { breadcrumb: 'Sales/Receipt' } },
        { path: 'sales/pos', name: 'sales-pos', component: PosView, meta: { breadcrumb: 'Sales/POS' } },
        { path: 'sales/:documentType/create', name: 'sales-create', component: SalesForm, meta: { breadcrumb: 'Sales/Create' } },
        { path: 'sales/:documentType/:id/edit', name: 'sales-edit', component: SalesForm, meta: { breadcrumb: 'Sales/Edit' } },
        { path: 'sales/document/:id', name: 'sales-view', component: SalesView, meta: { breadcrumb: 'Sales/View' } },
        { path: 'sales/reports/register', name: 'sales-register-report', component: SalesReportView, meta: { breadcrumb: 'Sales/Reports/Register' } },
        { path: 'inventory', name: 'inventory-dashboard', component: InventoryDashboard, meta: { breadcrumb: 'Inventory' } },
        { path: 'inventory/movements', name: 'inventory-movements', component: InventoryMovementsList, meta: { breadcrumb: 'Inventory/Movements' } },
        { path: 'inventory/movement/create', name: 'inventory-movement-create', component: InventoryMovementView, meta: { breadcrumb: 'Inventory/Movement/Create' } },
        { path: 'accounts', name: 'accounts', component: AccountsView, meta: { breadcrumb: 'Accounts' } },
      ],
    },
    { path: '/:pathMatch(.*)*', redirect: '/dashboard' },
  ],
})

router.beforeEach(async (to) => {
  const auth = useAuthStore()
  if (to.meta.public) return auth.isAuthenticated ? { name: 'dashboard' } : true
  if (!auth.isAuthenticated) return { name: 'login', query: { redirect: to.fullPath } }
  if (auth.menus.length === 0) {
    try {
      await auth.loadMenus()
    } catch {
      if (!auth.isAuthenticated)
        return { name: 'login', query: { redirect: to.fullPath } }
    }
  }
  return true
})

export default router
