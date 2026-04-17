import { ChangeEvent, useEffect, useState } from "react";
import { useParams } from "react-router-dom";
import { expenseApi } from "../api/expenseApi";
import { downloadReceipt, loadReceiptPreviewUrl } from "../api/receiptApi";
import { useAuth } from "../auth/AuthContext";
import { StatusBadge } from "../components/ui/StatusBadge";
import type { ExpenseRequestDetails } from "../types/expense";

export function ExpenseRequestDetailsPage() {
  const { id } = useParams();
  const { token, hasRole } = useAuth();
  const [item, setItem] = useState<ExpenseRequestDetails | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [actionText, setActionText] = useState("");
  const [receiptPreviewUrl, setReceiptPreviewUrl] = useState<string | null>(null);

  useEffect(() => {
    if (!token || !id) {
      return;
    }

    expenseApi.getById(id, token)
      .then(setItem)
      .catch((loadError) => setError(loadError instanceof Error ? loadError.message : "Antrag konnte nicht geladen werden."));
  }, [id, token]);

  useEffect(() => {
    let active = true;
    let currentPreviewUrl: string | null = null;

    async function loadPreview() {
      if (!token || !item?.receipt || !item.receipt.contentType.startsWith("image/")) {
        setReceiptPreviewUrl(null);
        return;
      }

      try {
        const previewUrl = await loadReceiptPreviewUrl(item.receipt.id, token);
        if (!active) {
          URL.revokeObjectURL(previewUrl);
          return;
        }

        currentPreviewUrl = previewUrl;
        setReceiptPreviewUrl(previewUrl);
      } catch (previewError) {
        if (active) {
          setError(previewError instanceof Error ? previewError.message : "Belegvorschau konnte nicht geladen werden.");
          setReceiptPreviewUrl(null);
        }
      }
    }

    void loadPreview();

    return () => {
      active = false;
      if (currentPreviewUrl) {
        URL.revokeObjectURL(currentPreviewUrl);
      }
    };
  }, [item?.receipt?.id, item?.receipt?.contentType, token]);

  async function handleSubmit() {
    if (!token || !id) return;
    try {
      const response = await expenseApi.submit(id, token);
      setItem(response);
    } catch (submissionError) {
      setError(submissionError instanceof Error ? submissionError.message : "Antrag konnte nicht eingereicht werden.");
    }
  }

  async function handleApprove() {
    if (!token || !id) return;
    try {
      const response = await expenseApi.approve(id, token);
      setItem(response);
    } catch (submissionError) {
      setError(submissionError instanceof Error ? submissionError.message : "Antrag konnte nicht genehmigt werden.");
    }
  }

  async function handleReject() {
    if (!token || !id) return;
    try {
      const response = await expenseApi.reject(id, actionText, token);
      setItem(response);
      setActionText("");
    } catch (submissionError) {
      setError(submissionError instanceof Error ? submissionError.message : "Antrag konnte nicht abgelehnt werden.");
    }
  }

  async function handleMarkPaid() {
    if (!token || !id) return;
    try {
      const response = await expenseApi.markPaid(id, actionText, token);
      setItem(response);
      setActionText("");
    } catch (submissionError) {
      setError(submissionError instanceof Error ? submissionError.message : "Auszahlung konnte nicht markiert werden.");
    }
  }

  async function handleUploadReceipt(event: ChangeEvent<HTMLInputElement>) {
    if (!token || !id || !event.target.files?.[0]) {
      return;
    }

    try {
      await expenseApi.uploadReceipt(id, event.target.files[0], token);
      const refreshed = await expenseApi.getById(id, token);
      setItem(refreshed);
      event.target.value = "";
    } catch (uploadError) {
      setError(uploadError instanceof Error ? uploadError.message : "Beleg konnte nicht hochgeladen werden.");
    }
  }

  async function handleDownloadReceipt() {
    if (!token || !item?.receipt) {
      return;
    }

    try {
      await downloadReceipt(item.receipt.id, token);
    } catch (downloadError) {
      setError(downloadError instanceof Error ? downloadError.message : "Beleg konnte nicht heruntergeladen werden.");
    }
  }

  if (!item) {
    return <div className="page-state">Antragsdetails werden geladen...</div>;
  }

  const canEditReceipt = hasRole("Employee") && (item.status === "Draft" || item.status === "Rejected");
  const isImageReceipt = item.receipt?.contentType.startsWith("image/") ?? false;

  return (
    <section className="page-section">
      <div className="section-header">
        <div>
          <p className="eyebrow">Antragsdetails</p>
          <h1>{item.title}</h1>
        </div>
        <StatusBadge status={item.status} />
      </div>

      {error ? <div className="error-box">{error}</div> : null}

      <div className="card detail-card">
        <p>{item.description}</p>
        <p><strong>Ausgabedatum:</strong> {new Date(item.expenseDate).toLocaleDateString("de-DE")}</p>
        <p><strong>Betrag:</strong> {item.amount.toFixed(2)} {item.currency}</p>
        <p><strong>Mitarbeiter:</strong> {item.employeeName}</p>
        {item.reviewerName ? <p><strong>Pruefer:</strong> {item.reviewerName}</p> : null}
        {item.rejectionReason ? <p><strong>Ablehnungsgrund:</strong> {item.rejectionReason}</p> : null}
        {item.receipt ? (
          <div className="receipt-panel">
            <div className="receipt-panel-head">
              <strong>Beleg</strong>
              <button className="secondary-button" type="button" onClick={handleDownloadReceipt}>Beleg herunterladen</button>
            </div>
            <p className="muted">{item.receipt.fileName}</p>
            {isImageReceipt && receiptPreviewUrl ? (
              <img className="receipt-preview" src={receiptPreviewUrl} alt={item.receipt.fileName} />
            ) : (
              <div className="receipt-placeholder">Eine Vorschau ist nur fuer Bilddateien verfuegbar. PDF-Belege koennen heruntergeladen werden.</div>
            )}
          </div>
        ) : (
          <div className="receipt-placeholder">Es wurde noch kein Beleg hochgeladen.</div>
        )}
      </div>

      <div className="card action-card">
        {canEditReceipt ? (
          <label className="upload-field">
            Beleg hochladen
            <input type="file" onChange={handleUploadReceipt} />
          </label>
        ) : null}
        {hasRole("Employee") && !canEditReceipt && item.receipt ? (
          <div className="info-box">Nach dem Einreichen zur Pruefung kann der Beleg nicht mehr geaendert oder entfernt werden.</div>
        ) : null}
        {hasRole("Employee") && item.status !== "WaitingForReview" && item.status !== "Approved" && item.status !== "Paid" ? <button className="primary-button" type="button" onClick={handleSubmit}>Antrag einreichen</button> : null}
        {hasRole("Reviewer") ? <button className="primary-button" type="button" onClick={handleApprove}>Genehmigen</button> : null}
        {(hasRole("Reviewer") || hasRole("Accounting")) ? <textarea placeholder={hasRole("Reviewer") ? "Ablehnungsgrund" : "Kommentar zur Auszahlung"} value={actionText} onChange={(event) => setActionText(event.target.value)} /> : null}
        {hasRole("Reviewer") ? <button className="secondary-button" type="button" onClick={handleReject}>Ablehnen</button> : null}
        {hasRole("Accounting") ? <button className="primary-button" type="button" onClick={handleMarkPaid}>Als ausgezahlt markieren</button> : null}
      </div>
    </section>
  );
}