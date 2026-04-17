export type DashboardOverview = {
  totalRequests: number;
  draftRequests: number;
  waitingForReviewRequests: number;
  approvedRequests: number;
  rejectedRequests: number;
  paidRequests: number;
  totalPaidAmount: number;
};