import type { ApiErrorBody, ParsedMessage } from '../types'

const API_BASE_URL = process.env.API_BASE_URL ?? 'http://localhost:5080'

export class ApiError extends Error {
  errorCode: string

  constructor(errorCode: string, message: string) {
    super(message)
    this.errorCode = errorCode
  }
}

export async function parseMessage(text: string): Promise<ParsedMessage> {
  const response = await fetch(`${API_BASE_URL}/api/messages/parse`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ text }),
  })

  if (!response.ok) {
    const body = (await response.json().catch(() => null)) as ApiErrorBody | null
    throw new ApiError(body?.errorCode ?? 'UNKNOWN_ERROR', body?.message ?? 'Failed to parse message.')
  }

  return (await response.json()) as ParsedMessage
}
