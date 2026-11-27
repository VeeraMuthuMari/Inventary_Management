import { apiClient } from './client'
import type { ApiResponse, PagedResponse } from '../../types/api'
import type { SalesDocument, SalesDocumentRequest } from '../../types/sales.types'

export const salesService = {
  list(documentType?: string, page = 1, pageSize = 20, search = '') {
    return apiClient.get<ApiResponse<PagedResponse<SalesDocument>>>('/sales/documents', {
      params: { documentType, pageNumber: page, pageSize, search },
    })
  },
  get(id: number) {
    return apiClient.get<ApiResponse<SalesDocument>>(`/sales/documents/${id}`)
  },
  create(payload: SalesDocumentRequest) {
    return apiClient.post<ApiResponse<SalesDocument>>('/sales/documents', payload)
  },
  update(id: number, payload: SalesDocumentRequest) {
    return apiClient.put<ApiResponse<null>>(`/sales/documents/${id}`, payload)
  },
  post(id: number) {
    return apiClient.post<ApiResponse<null>>(`/sales/documents/${id}/post`)
  },
  postDelivery(id: number, payload: SalesDocumentRequest) {
    return apiClient.post<ApiResponse<null>>(`/sales/documents/${id}/delivery-post`, payload)
  },
  postReturn(id: number, payload: SalesDocumentRequest) {
    return apiClient.post<ApiResponse<null>>(`/sales/documents/${id}/return-post`, payload)
  },
  cancel(id: number) {
    return apiClient.post<ApiResponse<null>>(`/sales/documents/${id}/cancel`)
  },
  register(documentType?: string, page = 1, pageSize = 20) {
    return apiClient.get<ApiResponse<PagedResponse<SalesDocument>>>('/sales/reports/register', {
      params: { documentType, pageNumber: page, pageSize },
    })
  },
}
