import { Link, NavLink, Outlet, useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';

export default function AdminLayout() {
  const { user, logout, isAdmin } = useAuth();
  const navigate = useNavigate();

  const handleLogout = () => {
    logout();
    navigate('/login');
  };

  return (
    <div className="admin-shell d-flex flex-column flex-lg-row">
      <aside className="admin-sidebar p-3 d-flex flex-column">
        <div className="d-flex align-items-center justify-content-between mb-4 px-2">
          <Link to="/admin/dashboard" className="text-decoration-none text-white d-flex align-items-center gap-2 brand-font fs-5 fw-bold">
            <span className="rounded-2 bg-warning text-dark d-inline-flex align-items-center justify-content-center" style={{ width: 32, height: 32 }}>
              <i className="bi bi-film"></i>
            </span>
            <span>CineReach <small className="text-warning">Admin</small></span>
          </Link>
        </div>

        <nav className="nav flex-column flex-grow-1">
          <NavLink className="nav-link" to="/admin/dashboard">
            <i className="bi bi-speedometer2"></i> Dashboard
          </NavLink>
          <NavLink className="nav-link" to="/admin/enquiries">
            <i className="bi bi-inbox-fill"></i> Enquiries
          </NavLink>
          <NavLink className="nav-link" to="/admin/customers">
            <i className="bi bi-person-vcard-fill"></i> Customers
          </NavLink>
          <NavLink className="nav-link" to="/admin/theatres">
            <i className="bi bi-building"></i> Theatres
          </NavLink>
          <NavLink className="nav-link" to="/admin/locations">
            <i className="bi bi-geo-alt-fill"></i> States &amp; Cities
          </NavLink>
          <NavLink className="nav-link" to="/admin/formats">
            <i className="bi bi-easel2-fill"></i> Ad Formats
          </NavLink>
          <NavLink className="nav-link" to="/admin/movie-posters">
            <i className="bi bi-camera-reels-fill"></i> Movie Posters
          </NavLink>
          <NavLink className="nav-link" to="/admin/reports">
            <i className="bi bi-bar-chart-line-fill"></i> Reports
          </NavLink>
          {isAdmin && (
            <>
              <NavLink className="nav-link" to="/admin/users">
                <i className="bi bi-people-fill"></i> Staff &amp; Users
              </NavLink>
              <NavLink className="nav-link" to="/admin/settings">
                <i className="bi bi-gear-fill"></i> Site, SMTP &amp; Backup
              </NavLink>
              <NavLink className="nav-link" to="/admin/logs">
                <i className="bi bi-journal-text"></i> Activity Logs
              </NavLink>
            </>
          )}
        </nav>

        <div className="border-top border-secondary border-opacity-25 pt-3 mt-3 px-2">
          <div className="small text-white fw-semibold">{user?.fullName}</div>
          <div className="small text-secondary mb-2">{user?.role} &middot; {user?.email}</div>
          <div className="d-flex gap-2">
            <Link to="/" className="btn btn-outline-light btn-sm flex-grow-1">
              <i className="bi bi-globe me-1"></i>Public Site
            </Link>
            <button type="button" className="btn btn-outline-danger btn-sm" onClick={handleLogout} title="Logout">
              <i className="bi bi-box-arrow-right"></i>
            </button>
          </div>
        </div>
      </aside>

      <div className="flex-grow-1 d-flex flex-column admin-main-col">
        <header className="bg-white border-bottom px-4 py-3 d-flex align-items-center justify-content-between">
          <div className="fw-semibold text-secondary small">
            Theatre Advertising Booking &amp; Enquiry Management Console
          </div>
          <div className="d-flex align-items-center gap-3">
            <span className="small fw-semibold text-dark d-inline-flex align-items-center gap-1">
              <i className="bi bi-person-circle text-warning"></i>
              <span>{user?.fullName}</span>
            </span>
            <span className="badge bg-warning text-dark">{user?.role}</span>
            <button type="button" className="btn btn-sm btn-outline-secondary" onClick={handleLogout}>
              Log Out
            </button>
          </div>
        </header>
        <main className="p-3 p-md-4 flex-grow-1 admin-main-content">
          <Outlet />
        </main>
      </div>
    </div>
  );
}
