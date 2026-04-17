import { Link, Outlet } from "react-router-dom";
import { useAuth } from "../../auth/AuthContext";
import { getRoleLabel } from "../../utils/localization";

export function AppLayout() {
  const { user, signOut, hasRole } = useAuth();

  return (
    <div className="app-shell">
      <aside className="sidebar">
        <div>
          <div className="brand-mark">REMIRA</div>
          <h1>Auslagenerstattung</h1>
        </div>

        <nav className="nav-links">
          <Link to="/">Uebersicht</Link>
          {hasRole("Employee") ? <Link to="/requests/new">Antrag erstellen</Link> : null}
          {hasRole("Employee") ? <Link to="/requests">Meine Antraege</Link> : null}
          {hasRole("Reviewer") ? <Link to="/review-queue">Pruefwarteschlange</Link> : null}
          {hasRole("Accounting") ? <Link to="/approved-requests">Genehmigte Antraege</Link> : null}
          {hasRole("Administrator") ? <Link to="/users">Benutzer</Link> : null}
          {(hasRole("Administrator") || hasRole("Accounting")) ? <Link to="/reports">Auswertungen</Link> : null}
        </nav>

        <button className="secondary-button" type="button" onClick={signOut}>
          Abmelden
        </button>
      </aside>

      <main className="content-shell">
        <header className="topbar">
          <div>
            <h2>{user?.fullName}</h2>
            <p>{user?.roles.map(getRoleLabel).join(", ")}</p>
          </div>
        </header>
        <Outlet />
      </main>
    </div>
  );
}