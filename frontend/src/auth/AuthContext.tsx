import { createContext, useContext, useEffect, useMemo, useState } from "react";
import { login } from "../api/authApi";
import type { LoginRequest, LoginResponse, Role } from "../types/auth";

type AuthContextValue = {
  user: LoginResponse | null;
  token: string | null;
  isAuthenticated: boolean;
  isLoading: boolean;
  signIn: (payload: LoginRequest) => Promise<void>;
  signOut: () => void;
  hasRole: (...roles: Role[]) => boolean;
};

const STORAGE_KEY = "expense-claims-auth";
const AuthContext = createContext<AuthContextValue | undefined>(undefined);

export function AuthProvider({ children }: { children: React.ReactNode }) {
  const [user, setUser] = useState<LoginResponse | null>(null);
  const [isLoading, setIsLoading] = useState(true);

  useEffect(() => {
    const stored = localStorage.getItem(STORAGE_KEY);
    if (stored) {
      setUser(JSON.parse(stored) as LoginResponse);
    }

    setIsLoading(false);
  }, []);

  async function signIn(payload: LoginRequest) {
    const response = await login(payload);
    setUser(response);
    localStorage.setItem(STORAGE_KEY, JSON.stringify(response));
  }

  function signOut() {
    setUser(null);
    localStorage.removeItem(STORAGE_KEY);
  }

  const value = useMemo<AuthContextValue>(() => ({
    user,
    token: user?.token ?? null,
    isAuthenticated: Boolean(user?.token),
    isLoading,
    signIn,
    signOut,
    hasRole: (...roles: Role[]) => roles.some((role) => user?.roles.includes(role))
  }), [isLoading, user]);

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

export function useAuth() {
  const context = useContext(AuthContext);
  if (!context) {
    throw new Error("useAuth must be used within AuthProvider");
  }

  return context;
}