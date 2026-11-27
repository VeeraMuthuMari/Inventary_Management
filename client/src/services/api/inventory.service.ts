import { apiClient } from './client'
import type { ApiResponse, PagedResponse } from '../../types/api'
import type {
  InventoryMovement,
  InventoryMovementRequest,
  StockBalance,
  StockLedgerEntry,
} from '../../types/inventory.types'

export const inventoryService = {
  stock(page = 1, pageSize = 20, warehouseId?: number) {
    return apiClient.get<ApiResponse<PagedResponse<StockBalance>>>('/inventory/stock', {
      params: { pageNumber: page, pageSize, warehouseId },
    })
  },
  ledger(page = 1, pageSize = 20, productId?: number, warehouseId?: number) {
    return apiClient.get<ApiResponse<PagedResponse<StockLedgerEntry>>>('/inventory/ledger', {
      params: { pageNumber: page, pageSize, productId, warehouseId },
    })
  },
  lowStock(page = 1, pageSize = 20, warehouseId?: number) {
    return apiClient.get<ApiResponse<PagedResponse<StockBalance>>>('/inventory/low-stock', {
      params: { pageNumber: page, pageSize, warehouseId },
    })
  },
  movements(movementType?: string, page = 1, pageSize = 20) {
    return apiClient.get<ApiResponse<PagedResponse<InventoryMovement>>>('/inventory/movements', {
      params: { movementType, pageNumber: page, pageSize },
    })
  },
  getMovement(id: number) {
    return apiClient.get<ApiResponse<InventoryMovement>>(`/inventory/movements/${id}`)
  },
  createMovement(payload: InventoryMovementRequest) {
    return apiClient.post<ApiResponse<InventoryMovement>>('/inventory/movements', payload)
  },
  postMovement(id: number) {
    return apiClient.post<ApiResponse<null>>(`/inventory/movements/${id}/post`)
  },
  cancelMovement(id: number) {
    return apiClient.post<ApiResponse<null>>(`/inventory/movements/${id}/cancel`)
  },
  reserve(productId: number, warehouseId: number, quantity: number, referenceType: string, referenceId: number) {
    return apiClient.post<ApiResponse<null>>('/inventory/reservations', null, {
      params: { productId, warehouseId, quantity, referenceType, referenceId },
    })
  },
  release(referenceType: string, referenceId: number) {
    return apiClient.post<ApiResponse<null>>('/inventory/reservations/release', null, {
      params: { referenceType, referenceId },
    })
  },
}
