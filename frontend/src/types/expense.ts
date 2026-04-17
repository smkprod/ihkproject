export type ExpenseStatus = "Draft" | "Submitted" | "WaitingForReview" | "Approved" | "Rejected" | "Paid";

export type ExpenseRequestListItem = {
  id: string;
  title: string;
  expenseDate: string;
  amount: number;
  currency: string;
  category?: string | null;
  status: ExpenseStatus;
  createdAt: string;
};

export type Receipt = {
  id: string;
  fileName: string;
  contentType: string;
  fileSize: number;
  uploadDate: string;
};

export type PayoutRecord = {
  id: string;
  paidAt: string;
  paidByUserId: string;
  paidByUserName: string;
  comment?: string | null;
};

export type ExpenseRequestDetails = {
  id: string;
  title: string;
  description: string;
  expenseDate: string;
  amount: number;
  currency: string;
  category?: string | null;
  status: ExpenseStatus;
  employeeId: string;
  employeeName: string;
  reviewerId?: string | null;
  reviewerName?: string | null;
  rejectionReason?: string | null;
  createdAt: string;
  updatedAt: string;
  receipt?: Receipt | null;
  payoutHistory: PayoutRecord[];
};

export type ExpenseRequestPayload = {
  title: string;
  description: string;
  expenseDate: string;
  amount: number;
  currency: string;
  category?: string;
};