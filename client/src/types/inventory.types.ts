export type InventoryMovementType =
  | 'OpeningStock'
  | 'StockInward'
  | 'StockOutward'
  | 'StockAdjustment'
  | 'StockTransfer'
  | 'WarehouseTransfer'
  | 'BranchTransfer'
  | 'StockReservation'
  | 'StockRelease'
  | 'StockReconciliation'
  | 'PhysicalStockVerification'

export interface InventoryMovementLine {
  productId: number
  warehouseId?: number
  quantity: number
  unitCost: number
}

export interface InventoryMovementRequest {
  movementType: InventoryMovementType
  movementDate: string
  sourceWarehouseId?: number
  destinationWarehouseId?: number
  branchId?: number
  notes?: string
  lines: InventoryMovementLine[]
}

export interface InventoryMovement {
  id: number
  documentNumber: string
  movementType: InventoryMovementType
  movementDate: string
  sourceWarehouseId?: number
  destinationWarehouseId?: number
  branchId?: number
  status: string
  notes?: string
  isPosted: boolean
  lines: Array<InventoryMovementLine & { id: number }>
}

export interface StockBalance {
  productId: number
  warehouseId: number
  quantity: number
  weightedAverageCost: number
  stockValue: number
}

export interface StockLedgerEntry {
  id: number
  productId: number
  warehouseId?: number
  movementType: string
  quantity: number
  unitCost: number
  referenceType: string
  referenceId: number
  createdDate: string
}

export const inventoryMovementTypes: Array<{ key: InventoryMovementType; title: string }> = [
  { key: 'OpeningStock', title: 'Opening Stock' },
  { key: 'StockInward', title: 'Stock Inward' },
  { key: 'StockOutward', title: 'Stock Outward' },
  { key: 'StockAdjustment', title: 'Stock Adjustment' },
  { key: 'StockTransfer', title: 'Stock Transfer' },
  { key: 'WarehouseTransfer', title: 'Warehouse Transfer' },
  { key: 'BranchTransfer', title: 'Branch Transfer' },
  { key: 'StockReservation', title: 'Stock Reservation' },
  { key: 'StockRelease', title: 'Stock Release' },
  { key: 'StockReconciliation', title: 'Stock Reconciliation' },
  { key: 'PhysicalStockVerification', title: 'Physical Stock Verification' },
]
