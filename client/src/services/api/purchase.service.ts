import { apiClient } from './client'
import type { ApiResponse, PagedResponse } from '../../types/api'
import type { PurchaseDocument, PurchaseDocumentRequest } from '../../types/purchase.types'

export const purchaseService = {
  list(documentType?: string, page = 1, pageSize = 20, search = '') {
    return apiClient.get<ApiResponse<PagedResponse<PurchaseDocument>>>('/purchase/documents', {
      params: { documentType, pageNumber: page, pageSize, search },
    })
  },
  get(id: number) {
    return apiClient.get<ApiResponse<PurchaseDocument>>(`/purchase/documents/${id}`)
  },
  create(payload: PurchaseDocumentRequest) {
    return apiClient.post<ApiResponse<PurchaseDocument>>('/purchase/documents', payload)
  },
  update(id: number, payload: PurchaseDocumentRequest) {
    return apiClient.put<ApiResponse<null>>(`/purchase/documents/${id}`, payload)
  },
  post(id: number) {
    return apiClient.post<ApiResponse<null>>(`/purchase/documents/${id}/post`)
  },
  postGrn(id: number, payload: PurchaseDocumentRequest) {
    return apiClient.post<ApiResponse<null>>(`/purchase/documents/${id}/grn-post`, payload)
  },
  cancel(id: number) {
    return apiClient.post<ApiResponse<null>>(`/purchase/documents/${id}/cancel`)
  },
  register(documentType?: string, page = 1, pageSize = 20) {
    return apiClient.get<ApiResponse<PagedResponse<PurchaseDocument>>>('/purchase/reports/register', {
      params: { documentType, pageNumber: page, pageSize },
    })
  },
}
