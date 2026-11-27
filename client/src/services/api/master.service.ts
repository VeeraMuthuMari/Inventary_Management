import { apiClient } from './client'
import type { ApiResponse, PagedResponse } from '../../types/api'
import type { MasterRecord, MasterRequest } from '../../types/master.types'

export const masterService = {
  list(masterKey: string, page = 1, pageSize = 20, search = '', sortBy = 'name', sortDirection = 'ASC') {
    return apiClient.get<ApiResponse<PagedResponse<MasterRecord>>>(`/masters/${masterKey}`, {
      params: { pageNumber: page, pageSize, search, sortBy, sortDirection },
    })
  },
  get(masterKey: string, id: number) {
    return apiClient.get<ApiResponse<MasterRecord>>(`/masters/${masterKey}/${id}`)
  },
  create(masterKey: string, payload: MasterRequest) {
    return apiClient.post<ApiResponse<MasterRecord>>(`/masters/${masterKey}`, payload)
  },
  update(masterKey: string, id: number, payload: MasterRequest) {
    return apiClient.put<ApiResponse<MasterRecord>>(`/masters/${masterKey}/${id}`, payload)
  },
  remove(masterKey: string, id: number) {
    return apiClient.delete<ApiResponse<null>>(`/masters/${masterKey}/${id}`)
  },
}
