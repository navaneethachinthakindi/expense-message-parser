import { useCallback, useState } from 'react'
import { ApiError, parseMessage } from '../api/messageParserClient'
import type { ParsedMessage } from '../types'

type Status = 'idle' | 'loading' | 'success' | 'error'

interface State {
  status: Status
  data: ParsedMessage | null
  error: string | null
}

const initialState: State = { status: 'idle', data: null, error: null }

export function useParseMessage() {
  const [state, setState] = useState<State>(initialState)

  const submit = useCallback(async (text: string) => {
    setState({ status: 'loading', data: null, error: null })
    try {
      const data = await parseMessage(text)
      setState({ status: 'success', data, error: null })
    } catch (err) {
      const message =
        err instanceof ApiError
          ? `${err.errorCode}: ${err.message}`
          : 'Unexpected error contacting the server.'
      setState({ status: 'error', data: null, error: message })
    }
  }, [])

  const reset = useCallback(() => setState(initialState), [])

  return { ...state, submit, reset }
}
