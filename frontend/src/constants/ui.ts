export const DIFFICULTY_COLORS: Record<string, string> = {
  Easy: '#2E7D32', Medium: '#F9A825', Hard: '#C62828', Expert: '#4A148C'
}
export const UNKNOWN_COLOR = '#6B7280'
export function difficultyColor(colorCode: string | null | undefined, code?: string): string {
  if (colorCode) return colorCode
  if (code && DIFFICULTY_COLORS[code]) return DIFFICULTY_COLORS[code]
  return UNKNOWN_COLOR
}
export const PAYMENT_STATUS_LABELS: Record<string, string> = {
  Pending: 'Ожидает оплаты',
  Paid: 'Оплачено',
  Refunded: 'Возврат'
}
export const paymentStatusLabel = (code: string): string => PAYMENT_STATUS_LABELS[code] ?? code