import { useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { useAuth } from '../../context/AuthContext';
import SeoHead from '../../components/SeoHead';

export default function AdminLoginPage() {
  const [identifier, setIdentifier] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(false);

  const { login } = useAuth();
  const navigate = useNavigate();

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError('');
    setLoading(true);
    try {
      const loggedInUser = await login(identifier, password);
      if (loggedInUser?.role === 'SuperAdmin' || loggedInUser?.role === 'Admin' || loggedInUser?.role === 'Staff') {
        navigate('/admin/dashboard', { replace: true });
      } else if (loggedInUser?.role === 'Customer') {
        navigate('/my-enquiries', { replace: true });
      } else {
        navigate('/', { replace: true });
      }
    } catch (err) {
      setError(err.response?.data?.message || 'Invalid login credentials.');
    } finally {
      setLoading(false);
    }
  };

  return (
    <>
      <SeoHead title="Login" description="Sign in to CineReach Media." />
      <div className="min-vh-100 d-flex align-items-center justify-content-center hero-cinema p-3">
        <div className="card border-0 shadow-lg rounded-4 overflow-hidden" style={{ maxWidth: 430, width: '100%' }}>
          <div className="p-4 text-center bg-dark text-white border-bottom border-warning border-opacity-25">
            <div className="d-inline-flex align-items-center justify-content-center rounded-3 bg-warning text-dark mb-2" style={{ width: 48, height: 48 }}>
              <i className="bi bi-person-circle fs-4"></i>
            </div>
            <h4 className="fw-bold mb-0">Account Login</h4>
            <small className="text-secondary">Sign in with your account credentials</small>
          </div>
          <div className="card-body p-4 bg-white text-dark">
            {error && <div className="alert alert-danger py-2 small">{error}</div>}
            <form onSubmit={handleSubmit}>
              <div className="mb-3">
                <label className="form-label fw-semibold small">Mobile Number, Username, or Email</label>
                <input
                  type="text"
                  className="form-control"
                  required
                  autoFocus
                  placeholder="Enter mobile number, username, or email"
                  value={identifier}
                  onChange={(e) => setIdentifier(e.target.value)}
                />
              </div>
              <div className="mb-3">
                <label className="form-label fw-semibold small">Password</label>
                <input
                  type="password"
                  className="form-control"
                  required
                  placeholder="Enter password (mobile number for customers)"
                  value={password}
                  onChange={(e) => setPassword(e.target.value)}
                />
              </div>
              <button type="submit" className="btn btn-gold w-100 py-2 fw-bold" disabled={loading}>
                {loading ? 'Signing in...' : 'Login'}
              </button>
            </form>

            <div className="text-center mt-3 pt-3 border-top">
              <div className="small text-muted mb-2">
                Looking to book cinema ads? No login required.
              </div>
              <Link to="/" className="small text-decoration-none fw-semibold text-dark">
                <i className="bi bi-search me-1"></i>Search Theatres &amp; Submit Requirement
              </Link>
            </div>
          </div>
        </div>
      </div>
    </>
  );
}
