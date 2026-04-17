import type { Role } from "./auth";

export type UserListItem = {
  id: string;
  email: string;
  fullName: string;
  roles: Role[];
};

export type CreateUserPayload = {
  fullName: string;
  email: string;
  password: string;
  roles: Role[];
};