interface Props {
  value: string
  onChange: (value: string) => void
  onSubmit: () => void
  onClear: () => void
  disabled: boolean
}

export function MessageInput({ value, onChange, onSubmit, onClear, disabled }: Props) {
  return (
    <div className="message-input">
      <label htmlFor="message-text">Paste email / text block</label>
      <textarea
        id="message-text"
        rows={14}
        value={value}
        onChange={(e) => onChange(e.target.value)}
        placeholder="Paste the sample email or text block here..."
      />
      <div className="button-row">
        <button type="button" onClick={onSubmit} disabled={disabled || value.trim().length === 0}>
          {disabled ? 'Submitting...' : 'Submit'}
        </button>
        <button type="button" onClick={onClear} disabled={disabled}>
          Clear
        </button>
      </div>
    </div>
  )
}
