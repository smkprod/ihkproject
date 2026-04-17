import { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import { dashboardApi } from "../api/dashboardApi";
import { expenseApi } from "../api/expenseApi";
import { useAuth } from "../auth/AuthContext";
import { StatusBadge } from "../components/ui/StatusBadge";
import type { DashboardOverview } from "../types/dashboard";
import type { ExpenseRequestListItem } from "../types/expense";

export function DashboardPage() {
  const { token, hasRole } = useAuth();
  const [items, setItems] = useState<ExpenseRequestListItem[]>([]);
  const [overview, setOverview] = useState<DashboardOverview | null>(null);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (!token) {
      return;
    }

    Promise.all([dashboardApi.overview(token), expenseApi.list(token)])
      .then(([overviewResponse, listResponse]) => {
        setOverview(overviewResponse);
        setItems(listResponse);
      })
      .catch((loadError) => setError(loadError instanceof Error ? loadError.message : "Uebersicht konnte nicht geladen werden."));
  }, [token]);

  const title = hasRole("Administrator")
    ? "Systemuebersicht"
    : hasRole("Reviewer")
      ? "Pruefuebersicht"
      : hasRole("Accounting")
        ? "Uebersicht Buchhaltung"
        : "Mitarbeiteruebersicht";

  return (
    <section className="page-section">
      <div className="section-header">
        <div>
          <p className="eyebrow">Uebersicht</p>
          <h1>{title}</h1>
        </div>
        {hasRole("Employee") ? <Link className="primary-button" to="/requests/new">Antrag erstellen</Link> : null}
      </div>

      {error ? <div className="error-box">{error}</div> : null}

      {overview ? (
        <div className="metric-grid-overview">
          <article className="card metric-card"><span>Gesamte Antraege</span><strong>{overview.totalRequests}</strong></article>
          <article className="card metric-card"><span>Warten auf Pruefung</span><strong>{overview.waitingForReviewRequests}</strong></article>
          <article className="card metric-card"><span>Genehmigt</span><strong>{overview.approvedRequests}</strong></article>
          <article className="card metric-card"><span>Gesamt ausgezahlt</span><strong>{overview.totalPaidAmount.toFixed(2)} EUR</strong></article>
        </div>
      ) : null}

      <div className="card table-card">
        <table>
          <thead>
            <tr>
              <th>Titel</th>
              <th>Datum</th>
              <th>Betrag</th>
              <th>Status</th>
            </tr>
          </thead>
          <tbody>
            {items.map((item) => (
              <tr key={item.id}>
                <td><Link to={`/requests/${item.id}`}>{item.title}</Link></td>
                <td>{new Date(item.expenseDate).toLocaleDateString("de-DE")}</td>
                <td>{item.amount.toFixed(2)} {item.currency}</td>
                <td><StatusBadge status={item.status} /></td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </section>
  );
}