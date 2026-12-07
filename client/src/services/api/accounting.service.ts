import { apiClient } from './client'
import type { ApiResponse, PagedResponse } from '../../types/api'

export interface Expense {
  id: number
  expenseNumber: string
  expenseDate: string
  categoryId: number
  branchId?: number
  description?: string
  amount: number
  paymentMode: string
  referenceNumber?: string
  status: string
}

export interface ExpenseRequest {
  expenseDate: string
  categoryId: number
  branchId?: number
  description?: string
  amount: number
  paymentMode: string
  referenceNumber?: string
  attachmentUrl?: string
}

export interface Payment {
  id: number
  paymentNumber: string
  partyType: string
  partyId: number
  documentId?: number
  paymentDate: string
  paymentMode: string
  transactionReference?: string
  amount: number
  status: string
}

export interface PaymentRequest {
  partyType: 'Customer' | 'Supplier'
  partyId: number
  documentId?: number
  paymentDate: string
  paymentMode: string
  transactionReference?: string
  amount: number
  remarks?: string
}

export interface Outstanding {
  partyId: number
  partyCode: string
  partyName: string
  outstandingAmount: number
}

export const accountingService = {
  expenses(page = 1, pageSize = 20, search = '') {
    return apiClient.get<ApiResponse<PagedResponse<Expense>>>('/accounting/expenses', {
      params: { pageNumber: page, pageSize, search },
    })
  },
  createExpense(payload: ExpenseRequest) {
    return apiClient.post<ApiResponse<Expense>>('/accounting/expenses', payload)
  },
  payments(page = 1, pageSize = 20, partyType?: 'Customer' | 'Supplier') {
    return apiClient.get<ApiResponse<PagedResponse<Payment>>>('/accounting/payments', {
      params: { pageNumber: page, pageSize, partyType },
    })
  },
  createPayment(payload: PaymentRequest) {
    return apiClient.post<ApiResponse<Payment>>('/accounting/payments', payload)
  },
  customerOutstanding() {
    return apiClient.get<ApiResponse<Outstanding[]>>('/accounting/customer-outstanding')
  },
  supplierOutstanding() {
    return apiClient.get<ApiResponse<Outstanding[]>>('/accounting/supplier-outstanding')
  },
}
