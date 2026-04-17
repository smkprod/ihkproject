import { createBrowserRouter } from "react-router-dom";
import { ProtectedRoute } from "../auth/ProtectedRoute";
import { AppLayout } from "../components/layout/AppLayout";
import { ApprovedRequestsPage } from "../pages/ApprovedRequestsPage";
import { CreateExpenseRequestPage } from "../pages/CreateExpenseRequestPage";
import { DashboardPage } from "../pages/DashboardPage";
import { ExpenseRequestDetailsPage } from "../pages/ExpenseRequestDetailsPage";
import { LoginPage } from "../pages/LoginPage";
import { MyRequestsPage } from "../pages/MyRequestsPage";
import { ReportsPage } from "../pages/ReportsPage";
import { ReviewQueuePage } from "../pages/ReviewQueuePage";
import { UserManagementPage } from "../pages/UserManagementPage";

export const router = createBrowserRouter([
  { path: "/login", element: <LoginPage /> },
  {
    element: <ProtectedRoute />,
    children: [
      {
        element: <AppLayout />,
        children: [
          { index: true, element: <DashboardPage /> },
          { path: "/requests", element: <MyRequestsPage /> },
          { path: "/requests/new", element: <CreateExpenseRequestPage /> },
          { path: "/requests/:id", element: <ExpenseRequestDetailsPage /> },
          { path: "/review-queue", element: <ReviewQueuePage /> },
          { path: "/approved-requests", element: <ApprovedRequestsPage /> },
          { path: "/users", element: <UserManagementPage /> },
          { path: "/reports", element: <ReportsPage /> }
        ]
      }
    ]
  }
]);