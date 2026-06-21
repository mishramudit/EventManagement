export function LoadingSpinner() {
  return (
    <div className="loading" role="status" aria-live="polite">
      <div className="spinner" />
      <span>Loading...</span>
    </div>
  );
}
