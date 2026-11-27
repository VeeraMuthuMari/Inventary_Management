export type PurchaseDocumentType =
  | 'PurchaseRequisition'
  | 'PurchaseOrder'
  | 'GoodsReceiptNote'
  | 'PurchaseInvoice'
  | 'PurchaseReturn'
  | 'DebitNote'
  | 'SupplierPayment'

export interface PurchaseLine {
  productId: number
  warehouseId?: number
  orderedQuantity: number
  quantity: number
  unitPrice: number
  discountPercent: number
  taxPercent: number
}

export interface PurchaseDocumentRequest {
  documentType: PurchaseDocumentType
  documentDate: string
  supplierId?: number
  referenceDocumentId?: number
  branchId?: number
  warehouseId?: number
  discountAmount: number
  additionalCharges: number
  paidAmount: number
  notes?: string
  lines: PurchaseLine[]
}

export interface PurchaseDocument {
  id: number
  documentType: PurchaseDocumentType
  documentNumber: string
  documentDate: string
  supplierId?: number
  status: string
  subtotal: number
  discountAmount: number
  taxAmount: number
  additionalCharges: number
  grandTotal: number
  paidAmount: number
  notes?: string
  isPosted: boolean
  lines: Array<PurchaseLine & { id: number; receivedQuantity: number; invoicedQuantity: number; lineAmount: number }>
}

export const purchaseDocumentTypes: Array<{ key: PurchaseDocumentType; title: string; route: string }> = [
  { key: 'PurchaseRequisition', title: 'Purchase Requisition', route: 'purchase-requisition' },
  { key: 'PurchaseOrder', title: 'Purchase Order', route: 'purchase-order' },
  { key: 'GoodsReceiptNote', title: 'Goods Receipt Note', route: 'grn' },
  { key: 'PurchaseInvoice', title: 'Purchase Invoice', route: 'purchase-invoice' },
  { key: 'PurchaseReturn', title: 'Purchase Return', route: 'purchase-return' },
  { key: 'DebitNote', title: 'Debit Note', route: 'debit-note' },
  { key: 'SupplierPayment', title: 'Supplier Payment', route: 'supplier-payment' },
]
