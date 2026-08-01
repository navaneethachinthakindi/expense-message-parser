import { useState } from 'react'
import { MessageInput } from './components/MessageInput'
import { ResultPanel } from './components/ResultPanel'
import { ErrorPanel } from './components/ErrorPanel'
import { useParseMessage } from './hooks/useParseMessage'

function App() {
  const [text, setText] = useState('')
  const { status, data, error, submit, reset } = useParseMessage()

  const handleClear = () => {
    setText('')
    reset()
  }

  return (
    <main className="app">
      <h1>Expense Message Parser</h1>
      <p className="subtitle">
        Paste an email or text block containing XML islands or tag-marked fields, then submit it.
      </p>
      <MessageInput
        value={text}
        onChange={setText}
        onSubmit={() => submit(text)}
        onClear={handleClear}
        disabled={status === 'loading'}
      />
      {status === 'success' && data && <ResultPanel data={data} />}
      {status === 'error' && error && <ErrorPanel message={error} />}
    </main>
  )
}

export default App
