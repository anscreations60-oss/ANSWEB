import { useEffect, useMemo, useState } from 'react';
import { Link } from 'react-router-dom';
import api from '../api/client';
import { useAuth } from '../context/AuthContext';

const AD_DURATION_OPTIONS = [10, 15, 20, 25, 30, 35, 40, 45, 50, 55, 60];

export default function AskForRateModal({ show, onClose, initialTheatres = [], initialMessage = '', onSuccessClear }) {
  const { user } = useAuth();
  const isCustomer = user?.role === 'Customer';

  const [states, setStates] = useState([]);
  const [cities, setCities] = useState([]);

  const [selectedTheatres, setSelectedTheatres] = useState([]);
  const [stateId, setStateId] = useState('');
  const [cityId, setCityId] = useState('');
  const [adDurationSeconds, setAdDurationSeconds] = useState('10');

  const [customerName, setCustomerName] = useState('');
  const [mobileNumber, setMobileNumber] = useState('');
  const [email, setEmail] = useState('');
  const [fromDate, setFromDate] = useState('');
  const [toDate, setToDate] = useState('');
  const [message, setMessage] = useState('');
  const [website, setWebsite] = useState(''); // honeypot

  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState('');
  const [successResult, setSuccessResult] = useState(null);

  useEffect(() => {
    if (!show) return;
    setError('');
    setSuccessResult(null);
    setSelectedTheatres(initialTheatres);
    setMessage(initialMessage || '');

    if (initialTheatres.length > 0) {
      setStateId(String(initialTheatres[0].stateId || ''));
      setCityId(String(initialTheatres[0].cityId || ''));
    }

    // Auto-capture logged-in client details when raising a new enquiry
    if (isCustomer && user) {
      setCustomerName(user.fullName || '');
      setMobileNumber(user.username || '');
      setEmail(user.email || '');
    }

    const today = new Date().toISOString().split('T')[0];
    const nextWeek = new Date(Date.now() + 6 * 86400000).toISOString().split('T')[0];
    setFromDate((prev) => prev || today);
    setToDate((prev) => prev || nextWeek);

    api.get('/public/states')
      .then((sRes) => setStates(sRes.data))
      .catch(() => {});
  }, [show, initialTheatres, initialMessage, isCustomer, user]);

  useEffect(() => {
    if (!stateId) {
      setCities([]);
      return;
    }
    api.get(`/public/cities?stateId=${stateId}`)
      .then((res) => setCities(res.data))
      .catch(() => setCities([]));
  }, [stateId]);

  const durationDays = useMemo(() => {
    if (!fromDate || !toDate) return 0;
    const f = new Date(fromDate);
    const t = new Date(toDate);
    const diff = Math.round((t - f) / 86400000) + 1;
    return diff > 0 ? diff : 0;
  }, [fromDate, toDate]);

  if (!show) return null;

  const removeTheatre = (id) => {
    if (selectedTheatres.length <= 1) return;
    setSelectedTheatres((prev) => prev.filter((t) => t.id !== id));
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError('');

    if (durationDays <= 0) {
      setError('Campaign To Date must be on or after From Date.');
      return;
    }
    if (selectedTheatres.length === 0) {
      setError('Please select at least one theatre.');
      return;
    }

    setSubmitting(true);
    try {
      const payload = {
        customerName: customerName.trim(),
        mobileNumber: mobileNumber.trim(),
        email: email.trim(),
        campaignFromDate: fromDate,
        campaignToDate: toDate,
        stateId: Number(stateId),
        cityId: Number(cityId),
        theatreIds: selectedTheatres.map((t) => t.id),
        adDurationSeconds: Number(adDurationSeconds),
        message: message.trim() || null,
        website
      };
      const res = await api.post('/public/enquiries', payload);
      setSuccessResult(res.data);
      if (onSuccessClear) onSuccessClear();
    } catch (err) {
      setError(err.response?.data?.message || 'Unable to submit enquiry. Please check all fields.');
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <div className="modal d-block" style={{ backgroundColor: 'rgba(11, 15, 25, 0.75)', zIndex: 1060 }} tabIndex="-1">
      <div className="modal-dialog modal-lg modal-dialog-centered">
        <div className="modal-content border-0 shadow-lg rounded-4 overflow-hidden">
          <div className="modal-header text-white border-0 py-2 px-3" style={{ background: 'linear-gradient(135deg, #0b0f19, #1e293b)' }}>
            <div className="d-flex align-items-center gap-2">
              <i className="bi bi-megaphone-fill text-warning"></i>
              <h6 className="modal-title fw-bold mb-0">Ask For Advertising Rates</h6>
            </div>
            <button type="button" className="btn-close btn-close-white btn-sm" onClick={onClose}></button>
          </div>

          <div className="modal-body p-3">
            {successResult ? (
              <div className="text-center py-3">
                <span className="d-inline-flex align-items-center justify-content-center rounded-circle bg-success bg-opacity-10 text-success mb-2" style={{ width: 56, height: 56 }}>
                  <i className="bi bi-check-circle-fill fs-2"></i>
                </span>
                <h5 className="fw-bold text-dark">Enquiry Submitted Successfully!</h5>
                <p className="text-muted small mb-2">{successResult.message}</p>
                <div className="bg-light border rounded-3 px-3 py-2 d-inline-block text-start mb-3 small">
                  <div><strong>Enquiry ID:</strong> <span className="badge bg-warning text-dark">{successResult.enquiryCode}</span></div>
                  <div className="mt-1 text-muted">
                    Ad Spot: <strong>{successResult.adDurationSeconds || adDurationSeconds} Sec</strong> &middot; Campaign: <strong>{successResult.durationDays} Day(s)</strong>
                  </div>
                  {!isCustomer && (
                    <>
                      <hr className="my-2" />
                      <div className="fw-bold text-dark">Your Account Created to Track Status:</div>
                      <div>User ID: <strong className="text-primary">{successResult.loginUserId || mobileNumber}</strong> &middot; Password: <strong className="text-primary">{successResult.defaultPassword || mobileNumber}</strong></div>
                    </>
                  )}
                </div>
                <div className="d-flex justify-content-center gap-2">
                  {isCustomer ? (
                    <Link to="/my-enquiries" className="btn btn-dark btn-sm px-3" onClick={onClose}>
                      <i className="bi bi-card-checklist me-1"></i>View My Enquiries
                    </Link>
                  ) : (
                    <Link to="/login" className="btn btn-dark btn-sm px-3" onClick={onClose}>
                      <i className="bi bi-box-arrow-in-right me-1"></i>Login &amp; Track Status
                    </Link>
                  )}
                  <button type="button" className="btn btn-gold btn-sm px-4" onClick={onClose}>
                    Done &amp; Continue
                  </button>
                </div>
              </div>
            ) : (
              <form onSubmit={handleSubmit}>
                {error && <div className="alert alert-danger py-1 px-2 small mb-2">{error}</div>}

                {/* Compact Selected Theatres Strip */}
                <div className="mb-2">
                  <div className="d-flex flex-wrap gap-1 p-2 bg-light rounded-3 border" style={{ maxHeight: 62, overflowY: 'auto' }}>
                    <span className="small fw-bold text-muted me-1 align-self-center">Theatres ({selectedTheatres.length}):</span>
                    {selectedTheatres.map((t) => (
                      <span key={t.id} className="badge bg-dark text-white d-inline-flex align-items-center gap-1 py-1 px-2">
                        <span>{t.name} ({t.cityName})</span>
                        {selectedTheatres.length > 1 && (
                          <button
                            type="button"
                            className="btn-close btn-close-white"
                            style={{ fontSize: '0.5rem' }}
                            onClick={() => removeTheatre(t.id)}
                            aria-label="Remove theatre"
                          />
                        )}
                      </span>
                    ))}
                  </div>
                </div>

                {/* Honeypot */}
                <input type="text" className="d-none" tabIndex="-1" autoComplete="off" value={website} onChange={(e) => setWebsite(e.target.value)} />

                <div className="row g-2">
                  <div className="col-md-4">
                    <label className="form-label small fw-semibold mb-1">Customer / Company Name <span className="text-danger">*</span></label>
                    <input
                      type="text"
                      className="form-control form-control-sm"
                      required
                      placeholder="e.g. Apex Brands Pvt. Ltd."
                      value={customerName}
                      onChange={(e) => setCustomerName(e.target.value)}
                    />
                  </div>
                  <div className="col-md-4">
                    <label className="form-label small fw-semibold mb-1">Mobile Number <span className="text-danger">*</span></label>
                    <input
                      type="tel"
                      className="form-control form-control-sm"
                      required
                      placeholder="e.g. 9820011223"
                      value={mobileNumber}
                      onChange={(e) => setMobileNumber(e.target.value)}
                    />
                  </div>
                  <div className="col-md-4">
                    <label className="form-label small fw-semibold mb-1">Email ID <span className="text-danger">*</span></label>
                    <input
                      type="email"
                      className="form-control form-control-sm"
                      required
                      placeholder="name@company.com"
                      value={email}
                      onChange={(e) => setEmail(e.target.value)}
                    />
                  </div>

                  <div className="col-md-3">
                    <label className="form-label small fw-semibold mb-1">Select Duration (Sec) <span className="text-danger">*</span></label>
                    <select
                      className="form-select form-select-sm"
                      required
                      value={adDurationSeconds}
                      onChange={(e) => setAdDurationSeconds(e.target.value)}
                    >
                      {AD_DURATION_OPTIONS.map((sec) => (
                        <option key={sec} value={sec}>{sec} Sec</option>
                      ))}
                    </select>
                  </div>
                  <div className="col-md-3">
                    <label className="form-label small fw-semibold mb-1">From Date <span className="text-danger">*</span></label>
                    <input
                      type="date"
                      className="form-control form-control-sm"
                      required
                      value={fromDate}
                      onChange={(e) => setFromDate(e.target.value)}
                    />
                  </div>
                  <div className="col-md-3">
                    <label className="form-label small fw-semibold mb-1">To Date <span className="text-danger">*</span></label>
                    <input
                      type="date"
                      className="form-control form-control-sm"
                      required
                      min={fromDate}
                      value={toDate}
                      onChange={(e) => setToDate(e.target.value)}
                    />
                  </div>
                  <div className="col-md-3">
                    <label className="form-label small fw-semibold mb-1">Campaign Days</label>
                    <div className="form-control form-control-sm bg-warning bg-opacity-10 border-warning fw-bold text-dark d-flex align-items-center justify-content-between">
                      <span>{durationDays > 0 ? `${durationDays} Day(s)` : 'Invalid'}</span>
                      <i className="bi bi-calendar-check text-warning"></i>
                    </div>
                  </div>

                  <div className="col-md-4">
                    <label className="form-label small fw-semibold mb-1">Selected State <span className="text-danger">*</span></label>
                    <select
                      className="form-select form-select-sm"
                      required
                      value={stateId}
                      onChange={(e) => { setStateId(e.target.value); setCityId(''); }}
                    >
                      <option value="">Select State</option>
                      {states.map((s) => (
                        <option key={s.id} value={s.id}>{s.name}</option>
                      ))}
                    </select>
                  </div>
                  <div className="col-md-4">
                    <label className="form-label small fw-semibold mb-1">Selected City <span className="text-danger">*</span></label>
                    <select
                      className="form-select form-select-sm"
                      required
                      value={cityId}
                      onChange={(e) => setCityId(e.target.value)}
                    >
                      <option value="">Select City</option>
                      {cities.map((c) => (
                        <option key={c.id} value={c.id}>{c.name}</option>
                      ))}
                    </select>
                  </div>
                  <div className="col-md-4">
                    <label className="form-label small fw-semibold mb-1">Requirements / Message</label>
                    <input
                      type="text"
                      className="form-control form-control-sm"
                      placeholder="Optional notes or services needed..."
                      value={message}
                      onChange={(e) => setMessage(e.target.value)}
                    />
                  </div>
                </div>

                <div className="d-flex justify-content-end gap-2 mt-3 pt-2 border-top">
                  <button type="button" className="btn btn-outline-secondary btn-sm" onClick={onClose}>Cancel</button>
                  <button type="submit" className="btn btn-gold btn-sm px-4" disabled={submitting}>
                    {submitting ? (
                      <><span className="spinner-border spinner-border-sm me-1"></span>Submitting...</>
                    ) : (
                      <><i className="bi bi-send-fill me-1"></i>Submit Enquiry</>
                    )}
                  </button>
                </div>
              </form>
            )}
          </div>
        </div>
      </div>
    </div>
  );
}
