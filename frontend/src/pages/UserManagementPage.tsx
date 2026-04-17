import { FormEvent, useEffect, useState } from "react";
import { userApi } from "../api/userApi";
import { useAuth } from "../auth/AuthContext";
import type { Role } from "../types/auth";
import type { UserListItem } from "../types/user";
import { getRoleLabel } from "../utils/localization";

const roles: Role[] = ["Administrator", "Employee", "Reviewer", "Accounting"];

export function UserManagementPage() {
  const { token } = useAuth();
  const [users, setUsers] = useState<UserListItem[]>([]);
  const [fullName, setFullName] = useState("");
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("Password123!");
  const [selectedRoles, setSelectedRoles] = useState<Role[]>(["Employee"]);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (!token) return;
    userApi.list(token).then(setUsers).catch((loadError) => setError(loadError instanceof Error ? loadError.message : "Benutzer konnten nicht geladen werden."));
  }, [token]);

  async function handleCreateUser(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    if (!token) return;

    try {
      const user = await userApi.create({ fullName, email, password, roles: selectedRoles }, token);
      setUsers((current) => [...current, user]);
      setFullName("");
      setEmail("");
    } catch (submissionError) {
      setError(submissionError instanceof Error ? submissionError.message : "Benutzer konnte nicht erstellt werden.");
    }
  }

  return (
    <section className="page-section">
      <div className="section-header">
        <div>
          <p className="eyebrow">Administrator</p>
          <h1>Benutzerverwaltung</h1>
        </div>
      </div>

      {error ? <div className="error-box">{error}</div> : null}

      <form className="card form-card" onSubmit={handleCreateUser}>
        <label>Vollstaendiger Name<input value={fullName} onChange={(event) => setFullName(event.target.value)} /></label>
        <label>E-Mail<input value={email} onChange={(event) => setEmail(event.target.value)} /></label>
        <label>Passwort<input value={password} onChange={(event) => setPassword(event.target.value)} /></label>
        <label>Rolle<select value={selectedRoles[0]} onChange={(event) => setSelectedRoles([event.target.value as Role])}>{roles.map((role) => <option key={role} value={role}>{getRoleLabel(role)}</option>)}</select></label>
        <button className="primary-button" type="submit">Benutzer erstellen</button>
      </form>

      <div className="card table-card">
        <table>
          <thead><tr><th>Name</th><th>E-Mail</th><th>Rollen</th></tr></thead>
          <tbody>
            {users.map((user) => (
              <tr key={user.id}><td>{user.fullName}</td><td>{user.email}</td><td>{user.roles.map(getRoleLabel).join(", ")}</td></tr>
            ))}
          </tbody>
        </table>
      </div>
    </section>
  );
}