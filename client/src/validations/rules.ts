export type ValidationRule = (value: unknown) => boolean | string

export const required = (message = 'This field is required.'): ValidationRule =>
  (value) => (value !== null && value !== undefined && String(value).trim().length > 0) || message

export const email = (message = 'Enter a valid email address.'): ValidationRule =>
  (value) => !value || /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(String(value)) || message

export const minLength = (length: number, message?: string): ValidationRule =>
  (value) => !value || String(value).length >= length || message || `Minimum ${length} characters required.`

export const maxLength = (length: number, message?: string): ValidationRule =>
  (value) => !value || String(value).length <= length || message || `Maximum ${length} characters allowed.`
