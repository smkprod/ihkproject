import { apiRequest } from "./client";
import type { DashboardOverview } from "../types/dashboard";

export const dashboardApi = {
  overview: (token: string) => apiRequest<DashboardOverview>("/api/dashboard/overview", {}, token)
};