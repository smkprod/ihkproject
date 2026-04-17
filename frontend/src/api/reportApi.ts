import { apiRequest } from "./client";
import type { PayoutSummary } from "../types/report";

export const reportApi = {
  payoutSummary: (from: string, to: string, token: string) => apiRequest<PayoutSummary>(`/api/reports/payout-summary?from=${encodeURIComponent(from)}&to=${encodeURIComponent(to)}`, {}, token)
};