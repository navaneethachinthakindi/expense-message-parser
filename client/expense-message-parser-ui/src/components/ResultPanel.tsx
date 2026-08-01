import type { ParsedMessage } from '../types'

interface Props {
  data: ParsedMessage
}

export function ResultPanel({ data }: Props) {
  return (
    <div className="result-panel" role="status">
      <h2>Parsed output</h2>
      <pre>{JSON.stringify(data, null, 2)}</pre>
    </div>
  )
}
