import { FormEvent, useState } from "react";
import { useNavigate } from "react-router-dom";
import { expenseApi } from "../api/expenseApi";
import { useAuth } from "../auth/AuthContext";

export function CreateExpenseRequestPage() {
  const navigate = useNavigate();
  const { token } = useAuth();
  const [title, setTitle] = useState("");
  const [description, setDescription] = useState("");
  const [expenseDate, setExpenseDate] = useState(new Date().toISOString().slice(0, 10));
  const [amount, setAmount] = useState("0");
  const [currency, setCurrency] = useState("EUR");
  const [category, setCategory] = useState("Reise");
  const [error, setError] = useState<string | null>(null);

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    if (!token) return;

    try {
      const response = await expenseApi.create({
        title,
        description,
        expenseDate,
        amount: Number(amount),
        currency,
        category
      }, token);
      navigate(`/requests/${response.id}`);
    } catch (submissionError) {
      setError(submissionError instanceof Error ? submissionError.message : "Antrag konnte nicht erstellt werden.");
    }
  }

  return (
    <section className="page-section">
      <div className="section-header">
        <div>
          <p className="eyebrow">Mitarbeiter</p>
          <h1>Auslagenantrag erstellen</h1>
        </div>
      </div>

      <form className="card form-card" onSubmit={handleSubmit}>
        <label>Titel<input value={title} onChange={(event) => setTitle(event.target.value)} /></label>
        <label>Beschreibung<textarea value={description} onChange={(event) => setDescription(event.target.value)} /></label>
        <label>Ausgabedatum<input type="date" value={expenseDate} onChange={(event) => setExpenseDate(event.target.value)} /></label>
        <label>Betrag<input type="number" step="0.01" value={amount} onChange={(event) => setAmount(event.target.value)} /></label>
        <label>Waehrung<input value={currency} onChange={(event) => setCurrency(event.target.value)} /></label>
        <label>Kategorie<input value={category} onChange={(event) => setCategory(event.target.value)} /></label>
        {error ? <div className="error-box">{error}</div> : null}
        <button className="primary-button" type="submit">Als Entwurf speichern</button>
      </form>
    </section>
  );
}