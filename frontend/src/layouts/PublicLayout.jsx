import { useEffect, useState } from 'react';
import { Link, NavLink, Outlet, useLocation, useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import { useSiteSettings } from '../context/SiteSettingsContext';

export default function PublicLayout() {
  const { user, logout } = useAuth();
  const { siteSettings } = useSiteSettings();
  const navigate = useNavigate();
  const location = useLocation();
  const [installPrompt, setInstallPrompt] = useState(null);
  const [menuOpen, setMenuOpen] = useState(false);

  useEffect(() => {
    setMenuOpen(false);
  }, [location.pathname, location.hash]);

  useEffect(() => {
    const handler = (e) => {
      e.preventDefault();
      setInstallPrompt(e);
    };
    window.addEventListener('beforeinstallprompt', handler);
    return () => window.removeEventListener('beforeinstallprompt', handler);
  }, []);

  const handleInstallClick = async () => {
    if (!installPrompt) return;
    installPrompt.prompt();
    const result = await installPrompt.userChoice;
    if (result?.outcome === 'accepted') {
      setInstallPrompt(null);
    }
  };

  const handleLogout = () => {
    setMenuOpen(false);
    logout();
    navigate('/');
  };

  const handleBookAdvertisement = () => {
    setMenuOpen(false);
    if (location.pathname === '/') {
      document.getElementById('search-theatres')?.scrollIntoView({ behavior: 'smooth' });
    } else {
      navigate('/#search-theatres');
    }
  };

  const renderAuthActions = (isMobile = false) => {
    if (!user) {
      return (
        <Link
          className={`btn btn-outline-warning btn-sm px-3 py-2 fw-semibold ${isMobile ? 'w-100' : ''}`}
          to="/login"
          onClick={() => setMenuOpen(false)}
        >
          <i className="bi bi-box-arrow-in-right me-1"></i>Login
        </Link>
      );
    }

    return (
      <div className={`d-flex ${isMobile ? 'flex-column' : 'align-items-center'} gap-2`}>
        {user.role === 'Customer' ? (
          <>
            <Link
              className="btn btn-outline-light btn-sm px-3 py-2 fw-semibold text-nowrap d-inline-flex align-items-center justify-content-center gap-1"
              to="/my-profile"
              title="User Profile & GST Details"
              onClick={() => setMenuOpen(false)}
            >
              <i className="bi bi-person-circle text-warning"></i>
              <span>{user.fullName}</span>
            </Link>
            <Link
              className="btn btn-gold btn-sm px-3 py-2 fw-semibold text-nowrap"
              to="/my-enquiries"
              onClick={() => setMenuOpen(false)}
            >
              <i className="bi bi-card-checklist me-1"></i>My Enquiries
            </Link>
          </>
        ) : (
          <>
            <span className="text-light small fw-semibold text-nowrap px-2 d-inline-flex align-items-center gap-1">
              <i className="bi bi-person-circle text-warning"></i>
              <span>{user.fullName}</span>
            </span>
            <Link
              className="btn btn-gold btn-sm px-3 py-2 fw-semibold text-nowrap"
              to="/admin/dashboard"
              onClick={() => setMenuOpen(false)}
            >
              <i className="bi bi-speedometer2 me-1"></i>Dashboard
            </Link>
          </>
        )}
        <button
          type="button"
          className="btn btn-outline-light btn-sm px-3 py-2 fw-semibold text-nowrap"
          onClick={handleLogout}
          title="Log Out"
        >
          <i className="bi bi-box-arrow-right me-1"></i>Log Out
        </button>
      </div>
    );
  };

  return (
    <div className="d-flex flex-column min-vh-100">
      <header className="sticky-top" style={{ zIndex: 1055 }}>
        <nav className="navbar navbar-expand-lg navbar-dark navbar-cinema py-2">
          <div className="container">
            <Link
              className="navbar-brand d-flex align-items-center gap-2 fw-bold brand-font fs-4"
              to="/"
              onClick={() => setMenuOpen(false)}
            >
              <span className="d-inline-flex align-items-center justify-content-center rounded-3 bg-warning text-dark" style={{ width: 38, height: 38 }}>
                <i className="bi bi-film"></i>
              </span>
              <span>Cine<span className="text-warning">Reach</span></span>
            </Link>

            <div className="d-flex align-items-center gap-2 d-lg-none">
              {installPrompt && (
                <button type="button" className="btn btn-outline-warning btn-sm py-1 px-2" onClick={handleInstallClick}>
                  <i className="bi bi-download me-1"></i>Install
                </button>
              )}
              <button
                type="button"
                className="btn btn-outline-light btn-sm px-2 py-1 d-inline-flex align-items-center justify-content-center"
                aria-expanded={menuOpen}
                aria-label="Toggle navigation"
                style={{ minWidth: 42, minHeight: 38, touchAction: 'manipulation', cursor: 'pointer' }}
                onClick={() => setMenuOpen((prev) => !prev)}
              >
                <i className={`bi ${menuOpen ? 'bi-x-lg' : 'bi-list'} fs-4`}></i>
              </button>
            </div>

            {/* Desktop Menu */}
            <div className="d-none d-lg-flex align-items-center ms-auto">
              <ul className="navbar-nav align-items-center gap-1 flex-nowrap">
                <li className="nav-item">
                  <NavLink className="nav-link" to="/" end>Home</NavLink>
                </li>
                <li className="nav-item">
                  <NavLink className="nav-link" to="/about">About Us</NavLink>
                </li>
                <li className="nav-item">
                  <NavLink className="nav-link" to="/theatres">Explore Theatres</NavLink>
                </li>
                <li className="nav-item">
                  <NavLink className="nav-link" to="/formats">Services</NavLink>
                </li>
                <li className="nav-item">
                  <NavLink className="nav-link" to="/contact">Contact Us</NavLink>
                </li>
                {installPrompt && (
                  <li className="nav-item">
                    <button type="button" className="btn btn-outline-light btn-sm py-2 px-2 text-nowrap" onClick={handleInstallClick}>
                      <i className="bi bi-phone me-1 text-warning"></i>Install App
                    </button>
                  </li>
                )}
                <li className="nav-item ms-2">
                  {renderAuthActions(false)}
                </li>
              </ul>
            </div>
          </div>
        </nav>

        {/* Mobile Dropdown Menu (React-controlled for instant reliable tap toggle) */}
        {menuOpen && (
          <div className="d-lg-none navbar-cinema border-top border-secondary border-opacity-25 px-3 py-3 shadow-lg">
            <ul className="navbar-nav d-grid gap-1 mb-3">
              <li className="nav-item">
                <NavLink className="nav-link px-3 py-2" to="/" end onClick={() => setMenuOpen(false)}>Home</NavLink>
              </li>
              <li className="nav-item">
                <NavLink className="nav-link px-3 py-2" to="/about" onClick={() => setMenuOpen(false)}>About Us</NavLink>
              </li>
              <li className="nav-item">
                <NavLink className="nav-link px-3 py-2" to="/theatres" onClick={() => setMenuOpen(false)}>Explore Theatres</NavLink>
              </li>
              <li className="nav-item">
                <NavLink className="nav-link px-3 py-2" to="/formats" onClick={() => setMenuOpen(false)}>Services</NavLink>
              </li>
              <li className="nav-item">
                <NavLink className="nav-link px-3 py-2" to="/contact" onClick={() => setMenuOpen(false)}>Contact Us</NavLink>
              </li>
            </ul>
            {renderAuthActions(true)}
          </div>
        )}
      </header>

      <main className="flex-grow-1">
        <Outlet />
      </main>

      <footer className="bg-dark text-light pt-5 pb-4 pb-mobile-sticky mt-auto border-top border-secondary border-opacity-25">
        <div className="container">
          <div className="row g-4">
            <div className="col-lg-4">
              <div className="d-flex align-items-center gap-2 fw-bold brand-font fs-4 mb-2">
                <i className="bi bi-film text-warning"></i>
                <span>Cine<span className="text-warning">Reach</span> Media</span>
              </div>
              <p className="text-secondary small mb-3">
                India&apos;s premier theatre &amp; multiplex cinema advertising booking portal connecting brands with captive moviegoers across states and cities.
              </p>
            </div>
            <div className="col-6 col-lg-2">
              <h6 className="text-warning fw-semibold mb-3">Quick Links</h6>
              <ul className="list-unstyled small d-grid gap-2">
                <li><Link className="text-secondary text-decoration-none" to="/">Home</Link></li>
                <li><Link className="text-secondary text-decoration-none" to="/about">About Us</Link></li>
                <li><Link className="text-secondary text-decoration-none" to="/theatres">Explore Theatres</Link></li>
                <li><Link className="text-secondary text-decoration-none" to="/formats">Services</Link></li>
              </ul>
            </div>
            <div className="col-6 col-lg-3">
              <h6 className="text-warning fw-semibold mb-3">Our Services</h6>
              <ul className="list-unstyled small text-secondary d-grid gap-2">
                <li>Advertising in Theatres Screen</li>
                <li>Stairs, Walls &amp; Tubs Branding</li>
                <li>Video Shoot &amp; Designing</li>
                <li>Censor Certificate Assistance</li>
              </ul>
            </div>
            <div className="col-lg-3">
              <h6 className="text-warning fw-semibold mb-3">{siteSettings.contactPointName || 'Corporate Desk'}</h6>
              <p className="small text-secondary mb-1"><i className="bi bi-geo-alt text-warning me-2"></i>{siteSettings.shortAddress}</p>
              <p className="small text-secondary mb-1"><i className="bi bi-telephone text-warning me-2"></i>{siteSettings.phone}</p>
              <p className="small text-secondary mb-0"><i className="bi bi-envelope text-warning me-2"></i>{siteSettings.contactEmail}</p>
            </div>
          </div>
          <hr className="border-secondary border-opacity-25 my-4" />
          <div className="d-flex flex-column flex-sm-row justify-content-between align-items-center small text-secondary">
            <span>&copy; {new Date().getFullYear()} {siteSettings.companyName}. All rights reserved.</span>
            <span>Theatre Advertising Booking &amp; Rate Enquiry Portal</span>
          </div>
        </div>
      </footer>

      {/* Mobile Fixed Bottom CTA Bar shown on all public pages */}
      <div className="d-lg-none mobile-bottom-cta">
        <div className="d-flex gap-2">
          <button
            type="button"
            className="btn btn-book-red w-100 py-2 fw-bold"
            onClick={handleBookAdvertisement}
          >
            <i className="bi bi-megaphone-fill me-2"></i>Book Your Advertisement
          </button>
        </div>
      </div>
    </div>
  );
}
