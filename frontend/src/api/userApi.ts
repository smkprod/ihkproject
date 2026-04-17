import { apiRequest } from "./client";
import type { CreateUserPayload, UserListItem } from "../types/user";
import type { Role } from "../types/auth";

export const userApi = {
  list: (token: string) => apiRequest<UserListItem[]>("/api/users", {}, token),
  create: (payload: CreateUserPayload, token: string) => apiRequest<UserListItem>("/api/users", { method: "POST", body: JSON.stringify(payload) }, token),
  updateRoles: (id: string, roles: Role[], token: string) => apiRequest<UserListItem>(`/api/users/${id}/roles`, { method: "PUT", body: JSON.stringify({ roles }) }, token)
};