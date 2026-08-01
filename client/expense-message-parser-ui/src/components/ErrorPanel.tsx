interface Props {
  message: string
}

export function ErrorPanel({ message }: Props) {
  return (
    <div className="error-panel" role="alert">
      <strong>Could not parse message:</strong> {message}
    </div>
  )
}
