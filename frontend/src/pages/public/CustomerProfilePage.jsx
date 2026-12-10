import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import api from '../../api/client';
import SeoHead from '../../components/SeoHead';
import { useAuth } from '../../context/AuthContext';

export default function CustomerProfilePage() {
  const { user } = useAuth();

  const [profileForm, setProfileForm] = useState({
    customerName: '',
    email: '',
    companyName: '',
    gstCompanyName: '',
    gstNumber: '',
    invoiceAddress: ''
  });
  const [loading, setLoading] = useState(true);
  const [savingProfile, setSavingProfile] = useState(false);
  const [profileMsg, setProfileMsg] = useState('');
  const [profileErr, setProfileErr] = useState('');

  const [currentPassword, setCurrentPassword] = useState('');
  const [newPassword, setNewPassword] = useState('');
  const [pwdMsg, setPwdMsg] = useState('');
  const [pwdErr, setPwdErr] = useState('');

  useEffect(() => {
    api.get('/customer/profile')
      .then((res) => {
        const p = res.data;
        setProfileForm({
          customerName: p.customerName || '',
          email: p.email || '',
          companyName: p.companyName || '',
          gstCompanyName: p.gstCompanyName || p.companyName || '',
          gstNumber: p.gstNumber || '',
          invoiceAddress: p.invoiceAddress || ''
        });
      })
      .catch(() => {})
      .finally(() => setLoading(false));
  }, []);

  const handleSaveProfile = async (e) => {
    e.preventDefault();
    setProfileMsg('');
    setProfileErr('');
    setSavingProfile(true);
    try {
      const res = await api.put('/customer/profile', profileForm);
      setProfileForm({
        customerName: res.data.customerName || '',
        email: res.data.email || '',
        companyName: res.data.companyName || '',
        gstCompanyName: res.data.gstCompanyName || '',
        gstNumber: res.data.gstNumber || '',
        invoiceAddress: res.data.invoiceAddress || ''
      });
      setProfileMsg('Invoice address and GST details saved successfully.');
    } catch (err) {
      setProfileErr(err.response?.data?.message || 'Failed to save invoice & GST details.');
    } finally {
      setSavingProfile(false);
    }
  };

  const handlePasswordChange = async (e) => {
    e.preventDefault();
    setPwdMsg('');
    setPwdErr('');
    try {
      const res = await api.post('/auth/change-password', { currentPassword, newPassword });
      setPwdMsg(res.data.message);
      setCurrentPassword('');
      setNewPassword('');
    } catch (err) {
      setPwdErr(err.response?.data?.message || 'Unable to change password.');
    }
  };

  return (
    <>
      <SeoHead title="User Profile" description="Manage your client profile, invoice address, GST details, and password." />
      <section className="hero-cinema py-4">
        <div className="container d-flex flex-wrap justify-content-between align-items-center gap-3">
          <div>
            <span className="badge bg-warning text-dark mb-1">User Profile</span>
            <h1 className="h3 fw-bold mb-0">{profileForm.customerName || user?.fullName}</h1>
            <small className="text-light text-opacity-75">
              User ID (Mobile): {user?.username} &middot; {profileForm.email || user?.email}
            </small>
          </div>
          <div className="d-flex gap-2">
            <Link to="/my-enquiries" className="btn btn-outline-light btn-sm">
              <i className="bi bi-card-checklist me-1"></i>My Enquiries
            </Link>
            <Link to="/theatres" className="btn btn-gold btn-sm">
              <i className="bi bi-plus-circle me-1"></i>New Theatre Enquiry
            </Link>
          </div>
        </div>
      </section>

      <section className="py-4">
        <div className="container">
          {loading ? (
            <div className="text-center py-5"><div className="spinner-border text-warning"></div></div>
          ) : (
            <div className="row g-4">
              <div className="col-lg-8">
                <form className="card border-0 shadow-sm rounded-4 p-4" onSubmit={handleSaveProfile}>
                  <div className="d-flex flex-wrap justify-content-between align-items-center mb-3 gap-2">
                    <div>
                      <h5 className="fw-bold mb-0">
                        <i className="bi bi-receipt-cutoff text-warning me-2"></i>Invoice Address &amp; GST Details
                      </h5>
                      <small className="text-muted">Update your billing address and GSTIN for proposals and tax invoices.</small>
                    </div>
                    {profileForm.gstNumber && (
                      <span className="badge bg-success bg-opacity-10 text-success border border-success border-opacity-25 px-3 py-2">
                        GSTIN: {profileForm.gstNumber}
                      </span>
                    )}
                  </div>

                  {profileMsg && <div className="alert alert-success py-2 small">{profileMsg}</div>}
                  {profileErr && <div className="alert alert-danger py-2 small">{profileErr}</div>}

                  <div className="row g-3">
                    <div className="col-md-6">
                      <label className="form-label small fw-semibold">Contact / Client Name *</label>
                      <input
                        type="text"
                        className="form-control form-control-sm"
                        required
                        value={profileForm.customerName}
                        onChange={(e) => setProfileForm({ ...profileForm, customerName: e.target.value })}
                      />
                    </div>
                    <div className="col-md-6">
                      <label className="form-label small fw-semibold">Email ID *</label>
                      <input
                        type="email"
                        className="form-control form-control-sm"
                        required
                        value={profileForm.email}
                        onChange={(e) => setProfileForm({ ...profileForm, email: e.target.value })}
                      />
                    </div>
                    <div className="col-md-6">
                      <label className="form-label small fw-semibold">Billing / Legal Company Name</label>
                      <input
                        type="text"
                        className="form-control form-control-sm"
                        placeholder="Registered name for invoice"
                        value={profileForm.gstCompanyName}
                        onChange={(e) => setProfileForm({ ...profileForm, gstCompanyName: e.target.value })}
                      />
                    </div>
                    <div className="col-md-6">
                      <label className="form-label small fw-semibold">GST Number (GSTIN)</label>
                      <input
                        type="text"
                        className="form-control form-control-sm text-uppercase"
                        maxLength={30}
                        placeholder="e.g. 27AABCU9603R1ZM"
                        value={profileForm.gstNumber}
                        onChange={(e) => setProfileForm({ ...profileForm, gstNumber: e.target.value.toUpperCase() })}
                      />
                    </div>
                    <div className="col-12">
                      <label className="form-label small fw-semibold">Invoice / Billing Address</label>
                      <textarea
                        className="form-control form-control-sm"
                        rows="3"
                        placeholder="Enter full billing address with City, State, and PIN Code"
                        value={profileForm.invoiceAddress}
                        onChange={(e) => setProfileForm({ ...profileForm, invoiceAddress: e.target.value })}
                      />
                    </div>
                  </div>

                  <div className="mt-3">
                    <button type="submit" className="btn btn-gold btn-sm px-4" disabled={savingProfile}>
                      <i className="bi bi-check-circle-fill me-1"></i>
                      {savingProfile ? 'Saving...' : 'Save Invoice & GST Details'}
                    </button>
                  </div>
                </form>
              </div>

              <div className="col-lg-4">
                <form className="card border-0 shadow-sm rounded-4 p-4" onSubmit={handlePasswordChange}>
                  <h5 className="fw-bold mb-1">
                    <i className="bi bi-key-fill text-warning me-2"></i>Change Password
                  </h5>
                  <p className="small text-muted mb-3">Update your login password anytime.</p>
                  {pwdMsg && <div className="alert alert-success py-2 small">{pwdMsg}</div>}
                  {pwdErr && <div className="alert alert-danger py-2 small">{pwdErr}</div>}

                  <div className="mb-3">
                    <label className="form-label small fw-semibold">Current Password</label>
                    <input
                      type="password"
                      className="form-control form-control-sm"
                      required
                      value={currentPassword}
                      onChange={(e) => setCurrentPassword(e.target.value)}
                    />
                  </div>
                  <div className="mb-3">
                    <label className="form-label small fw-semibold">New Password (min 6 chars)</label>
                    <input
                      type="password"
                      className="form-control form-control-sm"
                      required
                      minLength="6"
                      value={newPassword}
                      onChange={(e) => setNewPassword(e.target.value)}
                    />
                  </div>
                  <button type="submit" className="btn btn-dark btn-sm w-100">Update Password</button>
                </form>
              </div>
            </div>
          )}
        </div>
      </section>
    </>
  );
}
