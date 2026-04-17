import { FormEvent, useState } from "react";
import { reportApi } from "../api/reportApi";
import { useAuth } from "../auth/AuthContext";
import type { PayoutSummary } from "../types/report";

export function ReportsPage() {
  const { token } = useAuth();
  const [from, setFrom] = useState(new Date(new Date().getFullYear(), new Date().getMonth(), 1).toISOString().slice(0, 10));
  const [to, setTo] = useState(new Date().toISOString().slice(0, 10));
  const [summary, setSummary] = useState<PayoutSummary | null>(null);
  const [error, setError] = useState<string | null>(null);

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    if (!token) return;

    try {
      const response = await reportApi.payoutSummary(from, to, token);
      setSummary(response);
    } catch (reportError) {
      setError(reportError instanceof Error ? reportError.message : "Auswertung konnte nicht geladen werden.");
    }
  }

  return (
    <section className="page-section">
      <div className="section-header">
        <div>
          <p className="eyebrow">Auswertung</p>
          <h1>Auszahlungsauswertung</h1>
        </div>
      </div>

      <form className="card form-card form-grid" onSubmit={handleSubmit}>
        <label>Von<input type="date" value={from} onChange={(event) => setFrom(event.target.value)} /></label>
        <label>Bis<input type="date" value={to} onChange={(event) => setTo(event.target.value)} /></label>
        <button className="primary-button" type="submit">Auswertung laden</button>
      </form>

      {error ? <div className="error-box">{error}</div> : null}

      {summary ? (
        <div className="card metric-grid metric-grid-report">
          <div><span>Gesamtsumme Auszahlungen</span><strong>{summary.totalPaidAmount.toFixed(2)} EUR</strong></div>
          <div><span>Anzahl Antraege</span><strong>{summary.requestCount}</strong></div>
        </div>
      ) : null}
    </section>
  );
}