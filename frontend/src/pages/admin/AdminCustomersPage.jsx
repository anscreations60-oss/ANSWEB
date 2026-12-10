import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import api from '../../api/client';

export default function AdminCustomersPage() {
  const [data, setData] = useState({ items: [], totalCount: 0, totalPages: 1 });
  const [search, setSearch] = useState('');
  const [page, setPage] = useState(1);
  const [loading, setLoading] = useState(true);
  const [detail, setDetail] = useState(null);

  const loadCustomers = () => {
    setLoading(true);
    const params = new URLSearchParams({ page: String(page), pageSize: '20' });
    if (search.trim()) params.set('search', search.trim());

    api.get(`/admin/customers?${params.toString()}`)
      .then((res) => setData(res.data))
      .finally(() => setLoading(false));
  };

  useEffect(() => { loadCustomers(); }, [search, page]);

  const openDetail = async (id) => {
    const res = await api.get(`/admin/customers/${id}`);
    setDetail(res.data);
  };

  const exportExcel = async () => {
    const params = new URLSearchParams();
    if (search.trim()) params.set('search', search.trim());
    const res = await api.get(`/admin/customers/export?${params.toString()}`, { responseType: 'blob' });
    const link = document.createElement('a');
    link.href = window.URL.createObjectURL(new Blob([res.data]));
    link.download = 'Customers_Invoice_GST.xlsx';
    link.click();
  };

  return (
    <div>
      <div className="d-flex flex-wrap justify-content-between align-items-center gap-2 mb-4">
        <h3 className="fw-bold mb-0">Customers &amp; GST / Invoice Directory</h3>
        <button type="button" className="btn btn-outline-success btn-sm" onClick={exportExcel}>
          <i className="bi bi-file-earmark-excel me-1"></i>Export Customers to Excel
        </button>
      </div>

      <div className="card border-0 shadow-sm rounded-4 p-3 mb-4">
        <div className="row g-2 align-items-center">
          <div className="col-md-6">
            <input
              type="text"
              className="form-control form-control-sm"
              placeholder="Search by Customer Name, Mobile, Email, GST Number, or Invoice Address..."
              value={search}
              onChange={(e) => { setSearch(e.target.value); setPage(1); }}
            />
          </div>
          <div className="col-md-6 text-md-end small text-muted">
            Total Customers: <strong>{data.totalCount}</strong>
          </div>
        </div>
      </div>

      <div className="card border-0 shadow-sm rounded-4 overflow-hidden">
        <div className="table-responsive p-3">
          <table className="table table-hover align-middle small mb-0" style={{ minWidth: 880 }}>
            <thead className="table-light">
              <tr>
                <th>Customer / Contact</th>
                <th>Mobile &amp; Email</th>
                <th>Billing / GST Company</th>
                <th>GST Number (GSTIN)</th>
                <th>Invoice Address</th>
                <th>Enquiries</th>
                <th className="text-end">Action</th>
              </tr>
            </thead>
            <tbody>
              {loading ? (
                <tr><td colSpan="7" className="text-center py-4">Loading...</td></tr>
              ) : data.items.length === 0 ? (
                <tr><td colSpan="7" className="text-center text-muted py-4">No customers found.</td></tr>
              ) : data.items.map((c) => (
                <tr key={c.id}>
                  <td className="fw-bold">{c.customerName}</td>
                  <td>
                    <div>{c.mobileNumber}</div>
                    <div className="text-muted" style={{ fontSize: '0.76rem' }}>{c.email}</div>
                  </td>
                  <td>{c.gstCompanyName || c.companyName || <span className="text-muted">-</span>}</td>
                  <td>
                    {c.gstNumber ? (
                      <span className="badge bg-success bg-opacity-15 text-success border border-success border-opacity-25">{c.gstNumber}</span>
                    ) : (
                      <span className="text-muted">Not Provided</span>
                    )}
                  </td>
                  <td style={{ maxWidth: 260 }}>
                    {c.invoiceAddress ? (
                      <span className="text-dark">{c.invoiceAddress}</span>
                    ) : (
                      <span className="text-muted">Not Provided</span>
                    )}
                  </td>
                  <td><span className="badge bg-dark">{c.totalEnquiries}</span></td>
                  <td className="text-end">
                    <button type="button" className="btn btn-gold btn-sm text-nowrap" onClick={() => openDetail(c.id)}>
                      View Details
                    </button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </div>

      {detail && (
        <div className="modal d-block" style={{ backgroundColor: 'rgba(0,0,0,0.65)' }}>
          <div className="modal-dialog modal-lg modal-dialog-scrollable">
            <div className="modal-content rounded-4">
              <div className="modal-header bg-dark text-white">
                <div>
                  <h5 className="modal-title fw-bold">{detail.customer.customerName}</h5>
                  <small className="text-warning">{detail.customer.mobileNumber} &middot; {detail.customer.email}</small>
                </div>
                <button type="button" className="btn-close btn-close-white" onClick={() => setDetail(null)}></button>
              </div>
              <div className="modal-body p-4">
                <div className="p-3 bg-light rounded-3 border mb-3 small">
                  <h6 className="fw-bold mb-2">Billing &amp; GST Details</h6>
                  <div className="row g-2">
                    <div className="col-md-6">
                      <strong>Billing / GST Company:</strong> {detail.customer.gstCompanyName || detail.customer.companyName || 'Not provided'}
                    </div>
                    <div className="col-md-6">
                      <strong>GST Number (GSTIN):</strong> {detail.customer.gstNumber || 'Not provided'}
                    </div>
                    <div className="col-12">
                      <strong>Invoice Address:</strong> {detail.customer.invoiceAddress || 'Not provided'}
                    </div>
                  </div>
                </div>

                <h6 className="fw-bold mb-2">Customer Enquiries ({detail.enquiries.length})</h6>
                <div className="table-responsive">
                  <table className="table table-sm table-bordered small mb-0">
                    <thead className="table-light">
                      <tr><th>Enquiry ID</th><th>Location</th><th>Theatres</th><th>Dates</th><th>Status</th></tr>
                    </thead>
                    <tbody>
                      {detail.enquiries.map((eq) => (
                        <tr key={eq.id}>
                          <td className="fw-bold">
                            <Link to={`/admin/enquiries?enquiryId=${eq.id}`} className="text-primary text-decoration-none" onClick={() => setDetail(null)}>
                              {eq.enquiryCode}
                            </Link>
                          </td>
                          <td>{eq.cityName}, {eq.stateName}</td>
                          <td>{eq.selectedTheatresSummary}</td>
                          <td className="text-nowrap">{new Date(eq.campaignFromDate).toLocaleDateString()} – {new Date(eq.campaignToDate).toLocaleDateString()}</td>
                          <td><span className="badge bg-dark">{eq.status}</span></td>
                        </tr>
                      ))}
                    </tbody>
                  </table>
                </div>
              </div>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}
