import type { Role } from "../types/auth";
import type { ExpenseStatus } from "../types/expense";

const roleLabels: Record<Role, string> = {
  Administrator: "Administrator",
  Employee: "Mitarbeiter",
  Reviewer: "Pruefer",
  Accounting: "Buchhaltung"
};

const statusLabels: Record<ExpenseStatus, string> = {
  Draft: "Entwurf",
  Submitted: "Eingereicht",
  WaitingForReview: "Wartet auf Pruefung",
  Approved: "Genehmigt",
  Rejected: "Abgelehnt",
  Paid: "Ausgezahlt"
};

export function getRoleLabel(role: Role) {
  return roleLabels[role];
}

export function getStatusLabel(status: ExpenseStatus) {
  return statusLabels[status];
}