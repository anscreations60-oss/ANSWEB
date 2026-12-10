import { BrowserRouter, Navigate, Route, Routes } from 'react-router-dom';
import { AuthProvider, useAuth } from './context/AuthContext';
import { SiteSettingsProvider } from './context/SiteSettingsContext';
import PublicLayout from './layouts/PublicLayout';
import AdminLayout from './layouts/AdminLayout';

import HomePage from './pages/public/HomePage';
import AboutPage from './pages/public/AboutPage';
import ExploreTheatresPage from './pages/public/ExploreTheatresPage';
import FormatsPage from './pages/public/FormatsPage';
import ContactPage from './pages/public/ContactPage';
import CustomerDashboardPage from './pages/public/CustomerDashboardPage';
import CustomerProfilePage from './pages/public/CustomerProfilePage';

import AdminLoginPage from './pages/admin/AdminLoginPage';
import AdminDashboardPage from './pages/admin/AdminDashboardPage';
import AdminTheatresPage from './pages/admin/AdminTheatresPage';
import AdminLocationsPage from './pages/admin/AdminLocationsPage';
import AdminFormatsPage from './pages/admin/AdminFormatsPage';
import AdminMoviePostersPage from './pages/admin/AdminMoviePostersPage';
import AdminEnquiriesPage from './pages/admin/AdminEnquiriesPage';
import AdminCustomersPage from './pages/admin/AdminCustomersPage';
import AdminReportsPage from './pages/admin/AdminReportsPage';
import AdminUsersPage from './pages/admin/AdminUsersPage';
import AdminSettingsPage from './pages/admin/AdminSettingsPage';
import AdminLogsPage from './pages/admin/AdminLogsPage';

function ProtectedRoute({ children, requireAdmin = false }) {
  const { user, loading, isAdmin } = useAuth();
  if (loading) {
    return (
      <div className="min-vh-100 d-flex align-items-center justify-content-center">
        <div className="spinner-border text-warning"></div>
      </div>
    );
  }
  if (!user) return <Navigate to="/login" replace />;
  if (user.role === 'Customer') return <Navigate to="/my-enquiries" replace />;
  if (requireAdmin && !isAdmin) return <Navigate to="/admin/dashboard" replace />;
  return children;
}

function CustomerRoute({ children }) {
  const { user, loading } = useAuth();
  if (loading) {
    return (
      <div className="min-vh-100 d-flex align-items-center justify-content-center">
        <div className="spinner-border text-warning"></div>
      </div>
    );
  }
  if (!user) return <Navigate to="/login" replace />;
  if (user.role !== 'Customer') return <Navigate to="/admin/dashboard" replace />;
  return children;
}

export default function App() {
  return (
    <AuthProvider>
      <SiteSettingsProvider>
        <BrowserRouter>
        <Routes>
          <Route element={<PublicLayout />}>
            <Route path="/" element={<HomePage />} />
            <Route path="/about" element={<AboutPage />} />
            <Route path="/theatres" element={<ExploreTheatresPage />} />
            <Route path="/formats" element={<FormatsPage />} />
            <Route path="/contact" element={<ContactPage />} />
            <Route
              path="/my-enquiries"
              element={
                <CustomerRoute>
                  <CustomerDashboardPage />
                </CustomerRoute>
              }
            />
            <Route
              path="/my-profile"
              element={
                <CustomerRoute>
                  <CustomerProfilePage />
                </CustomerRoute>
              }
            />
          </Route>

          <Route path="/login" element={<AdminLoginPage />} />
          <Route path="/admin/login" element={<Navigate to="/login" replace />} />

          <Route
            path="/admin"
            element={
              <ProtectedRoute>
                <AdminLayout />
              </ProtectedRoute>
            }
          >
            <Route index element={<Navigate to="/admin/dashboard" replace />} />
            <Route path="dashboard" element={<AdminDashboardPage />} />
            <Route path="enquiries" element={<AdminEnquiriesPage />} />
            <Route path="customers" element={<AdminCustomersPage />} />
            <Route path="theatres" element={<AdminTheatresPage />} />
            <Route path="locations" element={<AdminLocationsPage />} />
            <Route path="formats" element={<AdminFormatsPage />} />
            <Route path="movie-posters" element={<AdminMoviePostersPage />} />
            <Route path="reports" element={<AdminReportsPage />} />
            <Route path="users" element={<ProtectedRoute requireAdmin><AdminUsersPage /></ProtectedRoute>} />
            <Route path="settings" element={<ProtectedRoute requireAdmin><AdminSettingsPage /></ProtectedRoute>} />
            <Route path="logs" element={<ProtectedRoute requireAdmin><AdminLogsPage /></ProtectedRoute>} />
          </Route>

          <Route path="*" element={<Navigate to="/" replace />} />
        </Routes>
      </BrowserRouter>
      </SiteSettingsProvider>
    </AuthProvider>
  );
}
