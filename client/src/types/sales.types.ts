export type SalesDocumentType =
  | 'SalesQuotation'
  | 'SalesOrder'
  | 'DeliveryChallan'
  | 'SalesInvoice'
  | 'SalesReturn'
  | 'CreditNote'
  | 'CustomerReceipt'

export interface SalesLine {
  productId: number
  warehouseId?: number
  orderedQuantity: number
  quantity: number
  unitPrice: number
  discountPercent: number
  taxPercent: number
}

export interface SalesDocumentRequest {
  documentType: SalesDocumentType
  documentDate: string
  customerId?: number
  referenceDocumentId?: number
  branchId?: number
  warehouseId?: number
  discountAmount: number
  additionalCharges: number
  receivedAmount: number
  paymentMode?: string
  notes?: string
  lines: SalesLine[]
}

export interface SalesDocument {
  id: number
  documentType: SalesDocumentType
  documentNumber: string
  documentDate: string
  customerId?: number
  status: string
  subtotal: number
  discountAmount: number
  taxAmount: number
  additionalCharges: number
  grandTotal: number
  receivedAmount: number
  outstandingAmount: number
  notes?: string
  isPosted: boolean
  lines: Array<SalesLine & {
    id: number
    deliveredQuantity: number
    invoicedQuantity: number
    returnedQuantity: number
    lineAmount: number
  }>
}

export const salesDocumentTypes: Array<{ key: SalesDocumentType; title: string; route: string }> = [
  { key: 'SalesQuotation', title: 'Sales Quotation', route: 'sales-quotation' },
  { key: 'SalesOrder', title: 'Sales Order', route: 'sales-order' },
  { key: 'DeliveryChallan', title: 'Delivery Challan', route: 'delivery-challan' },
  { key: 'SalesInvoice', title: 'Sales Invoice', route: 'sales-invoice' },
  { key: 'SalesReturn', title: 'Sales Return', route: 'sales-return' },
  { key: 'CreditNote', title: 'Credit Note', route: 'credit-note' },
  { key: 'CustomerReceipt', title: 'Customer Receipt', route: 'customer-receipt' },
]
