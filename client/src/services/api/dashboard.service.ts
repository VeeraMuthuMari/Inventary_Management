import { apiClient } from './client'
import type { ApiResponse } from '../../types/api'

export interface DashboardData {
  totalSales: number
  totalPurchases: number
  stockValue: number
  netProfit: number
  customerOutstanding: number
  supplierOutstanding: number
  todaySales: number
  todayPurchases: number
  totalItems: number
  lowStockItems: number
  outOfStockItems: number
  monthlySales: Array<{ month: string; amount: number }>
  monthlyPurchases: Array<{ month: string; amount: number }>
  topSellingItems: Array<{ productId: number; productName: string; quantity: number; amount: number }>
  stockCategories: Array<{ categoryName: string; stockValue: number }>
}

export const dashboardService = {
  get() {
    return apiClient.get<ApiResponse<DashboardData>>('/dashboard')
  },
}
