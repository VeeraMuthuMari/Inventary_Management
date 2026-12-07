import { apiClient } from './client'
import type { ApiResponse, PagedResponse } from '../../types/api'
import type { MasterRecord, MasterRequest } from '../../types/master.types'

function resourcePath(masterKey: string): string {
  return masterKey === 'product' ? '/products' : `/masters/${masterKey}`
}

export const masterService = {
  list(masterKey: string, page = 1, pageSize = 20, search = '', sortBy = 'name', sortDirection = 'ASC', isActive?: boolean) {
    return apiClient.get<ApiResponse<PagedResponse<MasterRecord>>>(resourcePath(masterKey), {
      params: { pageNumber: page, pageSize, search, sortBy, sortDirection, isActive },
    })
  },
  get(masterKey: string, id: number) {
    return apiClient.get<ApiResponse<MasterRecord>>(`${resourcePath(masterKey)}/${id}`)
  },
  create(masterKey: string, payload: MasterRequest) {
    return apiClient.post<ApiResponse<MasterRecord>>(resourcePath(masterKey), payload)
  },
  update(masterKey: string, id: number, payload: MasterRequest) {
    return apiClient.put<ApiResponse<MasterRecord>>(`${resourcePath(masterKey)}/${id}`, payload)
  },
  remove(masterKey: string, id: number) {
    return apiClient.delete<ApiResponse<null>>(`${resourcePath(masterKey)}/${id}`)
  },
}
