import { apiRequest } from "./client";
import type { ExpenseRequestDetails, ExpenseRequestListItem, ExpenseRequestPayload, Receipt } from "../types/expense";

export const expenseApi = {
  list: (token: string) => apiRequest<ExpenseRequestListItem[]>("/api/expenserequests", {}, token),
  getById: (id: string, token: string) => apiRequest<ExpenseRequestDetails>(`/api/expenserequests/${id}`, {}, token),
  create: (payload: ExpenseRequestPayload, token: string) => apiRequest<ExpenseRequestDetails>("/api/expenserequests", { method: "POST", body: JSON.stringify(payload) }, token),
  update: (id: string, payload: ExpenseRequestPayload, token: string) => apiRequest<ExpenseRequestDetails>(`/api/expenserequests/${id}`, { method: "PUT", body: JSON.stringify(payload) }, token),
  submit: (id: string, token: string) => apiRequest<ExpenseRequestDetails>(`/api/expenserequests/${id}/submit`, { method: "POST", body: JSON.stringify({}) }, token),
  approve: (id: string, token: string) => apiRequest<ExpenseRequestDetails>(`/api/expenserequests/${id}/approve`, { method: "POST", body: JSON.stringify({}) }, token),
  reject: (id: string, reason: string, token: string) => apiRequest<ExpenseRequestDetails>(`/api/expenserequests/${id}/reject`, { method: "POST", body: JSON.stringify({ reason }) }, token),
  markPaid: (id: string, comment: string, token: string) => apiRequest<ExpenseRequestDetails>(`/api/expenserequests/${id}/mark-paid`, { method: "POST", body: JSON.stringify({ comment }) }, token),
  uploadReceipt: async (id: string, file: File, token: string) => {
    const formData = new FormData();
    formData.append("file", file);
    return apiRequest<Receipt>(`/api/expenserequests/${id}/receipt`, { method: "POST", body: formData }, token);
  }
};