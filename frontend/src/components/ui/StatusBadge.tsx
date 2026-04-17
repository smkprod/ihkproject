import type { ExpenseStatus } from "../../types/expense";
import { getStatusLabel } from "../../utils/localization";

export function StatusBadge({ status }: { status: ExpenseStatus }) {
  return <span className={`status-badge status-${status.toLowerCase()}`}>{getStatusLabel(status)}</span>;
}