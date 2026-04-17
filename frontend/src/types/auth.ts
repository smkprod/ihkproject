export type Role = "Administrator" | "Employee" | "Reviewer" | "Accounting";

export type LoginRequest = {
  email: string;
  password: string;
};

export type LoginResponse = {
  token: string;
  expiresAt: string;
  userId: string;
  email: string;
  fullName: string;
  roles: Role[];
};