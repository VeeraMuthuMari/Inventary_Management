export interface MasterRequest {
  code: string
  name: string
  description?: string
  extraData: Record<string, unknown>
  isActive: boolean
}

export interface MasterRecord {
  id: number
  code: string
  name: string
  description?: string
  extraData: Record<string, unknown>
  createdDate: string
  updatedDate?: string
  isActive: boolean
}

export interface MasterDefinition {
  key: string
  title: string
  fields: MasterField[]
}

export interface MasterField {
  key: string
  label: string
  type: 'text' | 'number' | 'boolean'
  required?: boolean
}

export const masterDefinitions: MasterDefinition[] = [
  { key: 'company', title: 'Company', fields: [
    { key: 'address', label: 'Address', type: 'text' },
    { key: 'phoneNumber', label: 'Phone Number', type: 'text' },
    { key: 'email', label: 'Email', type: 'text' },
    { key: 'gstin', label: 'GSTIN', type: 'text' },
    { key: 'pan', label: 'PAN', type: 'text' },
    { key: 'financialYear', label: 'Financial Year', type: 'text' },
    { key: 'currency', label: 'Currency', type: 'text' },
  ] },
  { key: 'branch', title: 'Branch', fields: [
    { key: 'address', label: 'Address', type: 'text' },
    { key: 'phoneNumber', label: 'Phone Number', type: 'text' },
    { key: 'email', label: 'Email', type: 'text' },
  ] },
  { key: 'customer', title: 'Customer', fields: [
    { key: 'customerType', label: 'Customer Type', type: 'text', required: true },
    { key: 'mobileNumber', label: 'Mobile Number', type: 'text' },
    { key: 'email', label: 'Email', type: 'text' },
    { key: 'address', label: 'Address', type: 'text' },
    { key: 'gstin', label: 'GSTIN', type: 'text' },
    { key: 'creditLimit', label: 'Credit Limit', type: 'number' },
    { key: 'openingBalance', label: 'Opening Balance', type: 'number' },
    { key: 'paymentTerms', label: 'Payment Terms', type: 'text' },
  ] },
  { key: 'supplier', title: 'Supplier', fields: [
    { key: 'contactPerson', label: 'Contact Person', type: 'text' },
    { key: 'mobileNumber', label: 'Mobile Number', type: 'text' },
    { key: 'email', label: 'Email', type: 'text' },
    { key: 'address', label: 'Address', type: 'text' },
    { key: 'gstin', label: 'GSTIN', type: 'text' },
    { key: 'openingBalance', label: 'Opening Balance', type: 'number' },
    { key: 'paymentTerms', label: 'Payment Terms', type: 'text' },
  ] },
  { key: 'expense-category', title: 'Expense Category', fields: [] },
  { key: 'role', title: 'Role', fields: [{ key: 'permissions', label: 'Permissions', type: 'text' }] },
  { key: 'category', title: 'Category', fields: [{ key: 'color', label: 'Color', type: 'text' }] },
  { key: 'sub-category', title: 'Sub Category', fields: [{ key: 'categoryId', label: 'Category', type: 'number' }] },
  { key: 'product', title: 'Product', fields: [
    { key: 'sku', label: 'SKU', type: 'text', required: true },
    { key: 'categoryId', label: 'Category', type: 'number' },
    { key: 'unitId', label: 'Unit', type: 'number' },
  ] },
  { key: 'product-group', title: 'Product Group', fields: [{ key: 'groupCode', label: 'Group Code', type: 'text' }] },
  { key: 'brand', title: 'Brand', fields: [{ key: 'website', label: 'Website', type: 'text' }] },
  { key: 'unit', title: 'Unit', fields: [{ key: 'symbol', label: 'Symbol', type: 'text', required: true }] },
  { key: 'unit-conversion', title: 'Unit Conversion', fields: [
    { key: 'fromUnitId', label: 'From Unit', type: 'number', required: true },
    { key: 'toUnitId', label: 'To Unit', type: 'number', required: true },
    { key: 'factor', label: 'Factor', type: 'number', required: true },
  ] },
  { key: 'hsn-sac', title: 'HSN/SAC', fields: [{ key: 'chapter', label: 'Chapter', type: 'text', required: true }] },
  { key: 'tax', title: 'Tax', fields: [{ key: 'rate', label: 'Rate', type: 'number', required: true }] },
  { key: 'price-list', title: 'Price List', fields: [{ key: 'currencyId', label: 'Currency', type: 'number' }] },
  { key: 'discount', title: 'Discount', fields: [{ key: 'percentage', label: 'Percentage', type: 'number', required: true }] },
  { key: 'warehouse', title: 'Warehouse', fields: [{ key: 'address', label: 'Address', type: 'text' }] },
  { key: 'location', title: 'Location', fields: [{ key: 'warehouseId', label: 'Warehouse', type: 'number', required: true }] },
  { key: 'rack', title: 'Rack', fields: [{ key: 'locationId', label: 'Location', type: 'number', required: true }] },
  { key: 'bin', title: 'Bin', fields: [{ key: 'rackId', label: 'Rack', type: 'number', required: true }] },
  { key: 'stock-category', title: 'Stock Category', fields: [{ key: 'valuationMethod', label: 'Valuation Method', type: 'text' }] },
  { key: 'stock-type', title: 'Stock Type', fields: [] },
  { key: 'country', title: 'Country', fields: [{ key: 'isoCode', label: 'ISO Code', type: 'text', required: true }] },
  { key: 'state', title: 'State', fields: [{ key: 'countryId', label: 'Country', type: 'number', required: true }] },
  { key: 'city', title: 'City', fields: [{ key: 'stateId', label: 'State', type: 'number', required: true }] },
  { key: 'currency', title: 'Currency', fields: [
    { key: 'symbol', label: 'Symbol', type: 'text', required: true },
    { key: 'decimalPlaces', label: 'Decimal Places', type: 'number' },
  ] },
  { key: 'payment-mode', title: 'Payment Mode', fields: [{ key: 'requiresReference', label: 'Requires Reference', type: 'boolean' }] },
  { key: 'tax-configuration', title: 'Tax Configuration', fields: [{ key: 'taxType', label: 'Tax Type', type: 'text', required: true }] },
  { key: 'document-type', title: 'Document Type', fields: [{ key: 'prefix', label: 'Prefix', type: 'text', required: true }] },
]
