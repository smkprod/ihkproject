import { FormEvent, useState } from "react";
import { Navigate, useNavigate } from "react-router-dom";
import { useAuth } from "../auth/AuthContext";

export function LoginPage() {
  const navigate = useNavigate();
  const { signIn, isAuthenticated } = useAuth();
  const [email, setEmail] = useState("employee@remira.local");
  const [password, setPassword] = useState("Employee123!");
  const [error, setError] = useState<string | null>(null);
  const [isSubmitting, setIsSubmitting] = useState(false);

  if (isAuthenticated) {
    return <Navigate to="/" replace />;
  }

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setError(null);
    setIsSubmitting(true);

    try {
      await signIn({ email, password });
      navigate("/");
    } catch (submissionError) {
      setError(submissionError instanceof Error ? submissionError.message : "Anmeldung fehlgeschlagen.");
    } finally {
      setIsSubmitting(false);
    }
  }

  return (
    <div className="login-shell">
      <form className="card auth-card" onSubmit={handleSubmit}>
        <p className="eyebrow">REMIRA Intern</p>
        <h1>Digitale Auslagenerstattung</h1>
        <p className="muted">Bitte mit einem der Demo-Benutzer anmelden.</p>

        <label>
          E-Mail
          <input value={email} onChange={(event) => setEmail(event.target.value)} />
        </label>

        <label>
          Passwort
          <input type="password" value={password} onChange={(event) => setPassword(event.target.value)} />
        </label>

        {error ? <div className="error-box">{error}</div> : null}

        <button className="primary-button" type="submit" disabled={isSubmitting}>
          {isSubmitting ? "Anmeldung laeuft..." : "Anmelden"}
        </button>

        <div className="hint-box">
          <strong>Demo-Benutzer</strong>
          <span>`employee@remira.local` / `Employee123!`</span>
          <span>`reviewer@remira.local` / `Reviewer123!`</span>
          <span>`accounting@remira.local` / `Accounting123!`</span>
          <span>`admin@remira.local` / `Admin123!`</span>
        </div>
      </form>
    </div>
  );
}