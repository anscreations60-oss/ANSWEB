import { useEffect, useState } from 'react';
import { useSearchParams } from 'react-router-dom';
import api from '../../api/client';

const STATUSES = ['New', 'Contacted', 'Proposal Sent', 'Negotiation in Process', 'Confirmed', 'Closed', 'Not interested'];

function statusBadge(status) {
  switch (status) {
    case 'New': return 'bg-primary';
    case 'Contacted': return 'bg-info text-dark';
    case 'Proposal Sent': return 'bg-warning text-dark';
    case 'Negotiation in Process': return 'bg-secondary';
    case 'Confirmed': return 'bg-success';
    case 'Closed': return 'bg-dark';
    case 'Not interested': return 'bg-danger';
    default: return 'bg-dark';
  }
}

export default function AdminEnquiriesPage() {
  const [searchParams, setSearchParams] = useSearchParams();
  const [enquiries, setEnquiries] = useState({ items: [], totalCount: 0, totalPages: 1 });
  const [states, setStates] = useState([]);
  const [cities, setCities] = useState([]);
  const [staffList, setStaffList] = useState([]);

  const [search, setSearch] = useState('');
  const [statusFilter, setStatusFilter] = useState('');
  const [stateId, setStateId] = useState('');
  const [cityId, setCityId] = useState('');
  const [fromDate, setFromDate] = useState('');
  const [toDate, setToDate] = useState('');
  const [page, setPage] = useState(1);

  const [detail, setDetail] = useState(null);
  const [remarkText, setRemarkText] = useState('');
  const [quoteAmount, setQuoteAmount] = useState('');
  const [quoteNotes, setQuoteNotes] = useState('');
  const [quotePdf, setQuotePdf] = useState(null);
  const [actionMsg, setActionMsg] = useState('');
  const [rowStatusMsg, setRowStatusMsg] = useState('');

  useEffect(() => {
    Promise.all([api.get('/admin/states'), api.get('/admin/staff')])
      .then(([sRes, stRes]) => {
        setStates(sRes.data);
        setStaffList(stRes.data);
      });
  }, []);

  useEffect(() => {
    if (!stateId) { setCities([]); return; }
    api.get(`/admin/cities?stateId=${stateId}`).then((res) => setCities(res.data));
  }, [stateId]);

  const buildParams = () => {
    const p = new URLSearchParams({ page: String(page), pageSize: '15' });
    if (search.trim()) p.set('search', search.trim());
    if (statusFilter) p.set('status', statusFilter);
    if (stateId) p.set('stateId', stateId);
    if (cityId) p.set('cityId', cityId);
    if (fromDate) p.set('fromDate', fromDate);
    if (toDate) p.set('toDate', toDate);
    return p;
  };

  const loadEnquiries = () => {
    api.get(`/admin/enquiries?${buildParams().toString()}`).then((res) => setEnquiries(res.data));
  };

  useEffect(() => { loadEnquiries(); }, [search, statusFilter, stateId, cityId, fromDate, toDate, page]);

  useEffect(() => {
    const qId = searchParams.get('enquiryId');
    if (qId) {
      openDetail(Number(qId));
    }
  }, [searchParams]);

  const openDetail = async (id) => {
    setActionMsg('');
    const res = await api.get(`/admin/enquiries/${id}`);
    setDetail(res.data);
  };

  const updateStatus = async (newStatus, enquiryIdOverride = null, enquiryCodeOverride = null) => {
    const targetId = enquiryIdOverride ?? detail?.id;
    if (!targetId) return;
    await api.patch(`/admin/enquiries/${targetId}/status`, { status: newStatus });
    if (detail && detail.id === targetId) {
      await openDetail(targetId);
    }
    if (enquiryCodeOverride) {
      setRowStatusMsg(`Updated ${enquiryCodeOverride} status to "${newStatus}".`);
    }
    loadEnquiries();
  };

  const assignStaff = async (staffUserId) => {
    await api.patch(`/admin/enquiries/${detail.id}/assign`, { staffUserId: staffUserId ? Number(staffUserId) : null });
    await openDetail(detail.id);
    loadEnquiries();
  };

  const addRemark = async (e) => {
    e.preventDefault();
    if (!remarkText.trim()) return;
    await api.post(`/admin/enquiries/${detail.id}/remarks`, { remarkText });
    setRemarkText('');
    await openDetail(detail.id);
  };

  const createQuotation = async (e) => {
    e.preventDefault();
    setActionMsg('');
    const res = await api.post(`/admin/enquiries/${detail.id}/quotations`, {
      amount: Number(quoteAmount),
      notes: quoteNotes
    });
    const createdQuote = res.data;

    if (quotePdf) {
      const fd = new FormData();
      fd.append('file', quotePdf);
      await api.post(`/admin/quotations/${createdQuote.id}/pdf`, fd);
    }

    setQuoteAmount('');
    setQuoteNotes('');
    setQuotePdf(null);
    setActionMsg(`Quotation ${createdQuote.quotationNumber} saved.`);
    await openDetail(detail.id);
    loadEnquiries();
  };

  const sendQuotationEmail = async (quotationId) => {
    setActionMsg('');
    try {
      const res = await api.post(`/admin/quotations/${quotationId}/send`);
      setActionMsg(res.data.message);
      await openDetail(detail.id);
      loadEnquiries();
    } catch (err) {
      setActionMsg(err.response?.data?.message || 'Failed to send quotation email.');
    }
  };

  const exportExcel = async () => {
    const res = await api.get(`/admin/enquiries/export?${buildParams().toString()}`, { responseType: 'blob' });
    const link = document.createElement('a');
    link.href = window.URL.createObjectURL(new Blob([res.data]));
    link.download = 'Enquiries_Export.xlsx';
    link.click();
  };

  return (
    <div>
      <div className="d-flex flex-wrap justify-content-between align-items-center gap-2 mb-4">
        <h3 className="fw-bold mb-0">Enquiry Management</h3>
        <button type="button" className="btn btn-outline-success btn-sm" onClick={exportExcel}>
          <i className="bi bi-file-earmark-excel me-1"></i>Export Enquiries to Excel
        </button>
      </div>

      {/* Filters */}
      <div className="card border-0 shadow-sm rounded-4 p-3 mb-4">
        <div className="row g-2 align-items-center">
          <div className="col-12 col-md-4 col-lg-3">
            <input type="text" className="form-control form-control-sm" placeholder="Search ID, Customer, Email, Mobile..." value={search} onChange={(e) => { setSearch(e.target.value); setPage(1); }} />
          </div>
          <div className="col-6 col-md-4 col-lg-2">
            <select className="form-select form-select-sm" value={statusFilter} onChange={(e) => { setStatusFilter(e.target.value); setPage(1); }}>
              <option value="">All Statuses</option>
              {STATUSES.map((s) => <option key={s} value={s}>{s}</option>)}
            </select>
          </div>
          <div className="col-6 col-md-4 col-lg-2">
            <select className="form-select form-select-sm" value={stateId} onChange={(e) => { setStateId(e.target.value); setCityId(''); setPage(1); }}>
              <option value="">All States</option>
              {states.map((s) => <option key={s.id} value={s.id}>{s.name}</option>)}
            </select>
          </div>
          <div className="col-6 col-md-4 col-lg-2">
            <select className="form-select form-select-sm" value={cityId} disabled={!stateId} onChange={(e) => { setCityId(e.target.value); setPage(1); }}>
              <option value="">All Cities</option>
              {cities.map((c) => <option key={c.id} value={c.id}>{c.name}</option>)}
            </select>
          </div>
          <div className="col-6 col-md-4 col-lg">
            <input type="date" className="form-control form-control-sm" value={fromDate} onChange={(e) => setFromDate(e.target.value)} title="From Date" />
          </div>
          <div className="col-6 col-md-4 col-lg">
            <input type="date" className="form-control form-control-sm" value={toDate} onChange={(e) => setToDate(e.target.value)} title="To Date" />
          </div>
        </div>
      </div>

      {/* Enquiries Table */}
      {rowStatusMsg && <div className="alert alert-success py-2 small mb-3">{rowStatusMsg}</div>}
      <div className="card border-0 shadow-sm rounded-4 overflow-hidden">
        <div className="px-3 pt-3 pb-1 d-flex justify-content-between align-items-center small text-muted">
          <span>Click any <strong>Enquiry ID</strong> to view complete details, remarks, and quotations.</span>
          <span>Showing {enquiries.items.length} of {enquiries.totalCount}</span>
        </div>
        <div className="table-responsive p-3 pt-2">
          <table className="table table-hover align-middle small mb-0" style={{ minWidth: 920 }}>
            <thead className="table-light">
              <tr>
                <th>Enquiry ID / Date</th>
                <th>Customer Details</th>
                <th>Location &amp; Theatres</th>
                <th>Campaign &amp; Spot</th>
                <th style={{ minWidth: 195 }}>Enquiry Status</th>
                <th>Assigned To</th>
                <th className="text-end">Action</th>
              </tr>
            </thead>
            <tbody>
              {enquiries.items.length === 0 ? (
                <tr><td colSpan="7" className="text-center text-muted py-4">No enquiries found.</td></tr>
              ) : enquiries.items.map((e) => (
                <tr key={e.id}>
                  <td className="text-nowrap">
                    <button
                      type="button"
                      className="btn btn-link p-0 fw-bold text-primary text-decoration-none"
                      onClick={() => openDetail(e.id)}
                      title="Click to view full enquiry details"
                    >
                      {e.enquiryCode} <i className="bi bi-box-arrow-up-right small ms-1"></i>
                    </button>
                    <div className="text-muted" style={{ fontSize: '0.75rem' }}>{new Date(e.createdAt).toLocaleDateString()}</div>
                  </td>
                  <td>
                    <div className="fw-semibold">{e.customerName}</div>
                    <div className="text-muted" style={{ fontSize: '0.76rem' }}>{e.mobileNumber} &middot; {e.email}</div>
                  </td>
                  <td style={{ maxWidth: 230 }}>
                    <div className="fw-semibold">{e.cityName}, {e.stateName}</div>
                    <div className="text-muted text-truncate" title={e.selectedTheatresSummary} style={{ fontSize: '0.76rem' }}>
                      {e.selectedTheatresSummary}
                    </div>
                  </td>
                  <td className="text-nowrap">
                    <div>
                      {new Date(e.campaignFromDate).toLocaleDateString()} – {new Date(e.campaignToDate).toLocaleDateString()}
                    </div>
                    <div className="text-muted" style={{ fontSize: '0.76rem' }}>
                      {e.durationDays}d &middot; {e.adDurationSeconds ? `${e.adDurationSeconds} Sec` : e.advertisingFormatName}
                    </div>
                  </td>
                  <td>
                    <div className="d-flex flex-column gap-1">
                      <span className={`badge ${statusBadge(e.status)} align-self-start`}>{e.status}</span>
                      <select
                        className="form-select form-select-sm"
                        value={e.status}
                        onChange={(ev) => updateStatus(ev.target.value, e.id, e.enquiryCode)}
                      >
                        {STATUSES.map((s) => <option key={s} value={s}>{s}</option>)}
                      </select>
                    </div>
                  </td>
                  <td>{e.assignedStaffName || <span className="text-muted">Unassigned</span>}</td>
                  <td className="text-end">
                    <button type="button" className="btn btn-gold btn-sm text-nowrap" onClick={() => openDetail(e.id)}>
                      Manage
                    </button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </div>

      {/* Enquiry Detail Modal */}
      {detail && (
        <div className="modal d-block" style={{ backgroundColor: 'rgba(0,0,0,0.65)' }}>
          <div className="modal-dialog modal-xl modal-dialog-scrollable">
            <div className="modal-content rounded-4">
              <div className="modal-header bg-dark text-white">
                <div>
                  <h5 className="modal-title fw-bold">Enquiry {detail.enquiryCode}</h5>
                  <small className="text-warning">{detail.customerName} &middot; {detail.mobileNumber} &middot; {detail.email}</small>
                </div>
                <button type="button" className="btn-close btn-close-white" onClick={() => { setDetail(null); if (searchParams.has('enquiryId')) setSearchParams({}); }}></button>
              </div>
              <div className="modal-body p-4">
                {actionMsg && <div className="alert alert-info py-2 small">{actionMsg}</div>}

                <div className="row g-4">
                  {/* Left: Campaign & Theatres + Status/Assignment */}
                  <div className="col-lg-6">
                    <div className="p-3 bg-light rounded-3 border mb-3">
                      <h6 className="fw-bold mb-2">Campaign Summary</h6>
                      <div className="small d-grid gap-1">
                        <div><strong>Location:</strong> {detail.cityName}, {detail.stateName}</div>
                        <div><strong>Ad Spot Duration:</strong> {detail.adDurationSeconds ? `${detail.adDurationSeconds} Sec` : detail.advertisingFormatName}</div>
                        <div><strong>Dates:</strong> {new Date(detail.campaignFromDate).toLocaleDateString()} to {new Date(detail.campaignToDate).toLocaleDateString()} (<strong>{detail.durationDays} days</strong>)</div>
                        <div><strong>Requirements:</strong> {detail.message || 'None'}</div>
                        {(detail.gstCompanyName || detail.gstNumber || detail.invoiceAddress) && (
                          <>
                            <hr className="my-2" />
                            <div><strong>Billing Company:</strong> {detail.gstCompanyName || detail.customerName}</div>
                            <div><strong>GST Number:</strong> {detail.gstNumber || 'Not provided'}</div>
                            <div><strong>Invoice Address:</strong> {detail.invoiceAddress || 'Not provided'}</div>
                          </>
                        )}
                      </div>
                      <hr />
                      <div className="small fw-semibold mb-1">Selected Theatres ({detail.theatres.length}):</div>
                      <ul className="small mb-0">
                        {detail.theatres.map((t) => (
                          <li key={t.id}>{t.name} ({t.theatreCode}) - {t.cityName}</li>
                        ))}
                      </ul>
                    </div>

                    <div className="row g-2 mb-3">
                      <div className="col-md-6">
                        <label className="form-label small fw-bold">Enquiry Status</label>
                        <select className="form-select form-select-sm" value={detail.status} onChange={(e) => updateStatus(e.target.value)}>
                          {STATUSES.map((s) => <option key={s} value={s}>{s}</option>)}
                        </select>
                      </div>
                      <div className="col-md-6">
                        <label className="form-label small fw-bold">Assign to Staff</label>
                        <select className="form-select form-select-sm" value={detail.assignedStaffId || ''} onChange={(e) => assignStaff(e.target.value)}>
                          <option value="">Unassigned</option>
                          {staffList.map((st) => <option key={st.id} value={st.id}>{st.fullName}</option>)}
                        </select>
                      </div>
                    </div>

                    {/* Internal Remarks */}
                    <h6 className="fw-bold">Internal Remarks</h6>
                    <form className="d-flex gap-2 mb-2" onSubmit={addRemark}>
                      <input type="text" className="form-control form-control-sm" placeholder="Add internal note..." value={remarkText} onChange={(e) => setRemarkText(e.target.value)} />
                      <button type="submit" className="btn btn-dark btn-sm">Add</button>
                    </form>
                    <div className="d-grid gap-2" style={{ maxHeight: 200, overflowY: 'auto' }}>
                      {detail.remarks.map((r) => (
                        <div key={r.id} className="p-2 bg-light rounded border small">
                          <div>{r.remarkText}</div>
                          <div className="text-muted" style={{ fontSize: '0.72rem' }}>{r.createdByName} ({r.createdByRole}) &middot; {new Date(r.createdAt).toLocaleString()}</div>
                        </div>
                      ))}
                    </div>
                  </div>

                  {/* Right: Quotations */}
                  <div className="col-lg-6">
                    <h6 className="fw-bold">Create &amp; Send Quotation</h6>
                    <form className="p-3 bg-light rounded-3 border mb-3" onSubmit={createQuotation}>
                      <div className="row g-2">
                        <div className="col-md-6">
                          <label className="form-label small fw-semibold">Quotation Amount (INR) *</label>
                          <input type="number" step="0.01" min="1" className="form-control form-control-sm" required value={quoteAmount} onChange={(e) => setQuoteAmount(e.target.value)} />
                        </div>
                        <div className="col-md-6">
                          <label className="form-label small fw-semibold">Upload Quotation PDF</label>
                          <input type="file" className="form-control form-control-sm" accept=".pdf" onChange={(e) => setQuotePdf(e.target.files?.[0] || null)} />
                        </div>
                        <div className="col-12">
                          <input type="text" className="form-control form-control-sm" placeholder="Quotation terms / notes" value={quoteNotes} onChange={(e) => setQuoteNotes(e.target.value)} />
                        </div>
                        <div className="col-12 d-grid">
                          <button type="submit" className="btn btn-gold btn-sm">Save Quotation</button>
                        </div>
                      </div>
                    </form>

                    <h6 className="fw-bold">Saved Quotations</h6>
                    <div className="d-grid gap-2">
                      {detail.quotations.map((q) => (
                        <div key={q.id} className="p-3 border rounded-3 bg-white d-flex justify-content-between align-items-center">
                          <div className="small">
                            <div className="fw-bold">{q.quotationNumber} &mdash; INR {Number(q.amount).toLocaleString()}</div>
                            <div className="text-muted">{q.notes || 'No notes'}</div>
                            <div className="mt-1">
                              {q.pdfFilePath && (
                                <a href={q.pdfFilePath} target="_blank" rel="noreferrer" className="me-3 text-decoration-none">
                                  <i className="bi bi-file-earmark-pdf text-danger me-1"></i>View PDF
                                </a>
                              )}
                              {q.isSentToCustomer ? (
                                <span className="badge bg-success">Sent {new Date(q.sentAt).toLocaleDateString()}</span>
                              ) : (
                                <span className="badge bg-warning text-dark">Draft</span>
                              )}
                            </div>
                          </div>
                          <button type="button" className="btn btn-outline-primary btn-sm" onClick={() => sendQuotationEmail(q.id)}>
                            <i className="bi bi-envelope-fill me-1"></i>Send Email
                          </button>
                        </div>
                      ))}
                      {detail.quotations.length === 0 && <div className="small text-muted">No quotations created yet.</div>}
                    </div>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}
