export interface ParsedMessage {
  costCentre: string
  total: number
  salesTax: number
  totalExcludingTax: number
  paymentMethod: string | null
  additionalFields: Record<string, string>
}

export interface ApiErrorBody {
  errorCode: string
  message: string
}
