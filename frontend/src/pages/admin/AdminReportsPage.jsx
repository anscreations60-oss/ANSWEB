import { useEffect, useState } from 'react';
import api from '../../api/client';

const REPORT_TYPES = [
  { key: 'state-theatres', label: 'State-wise Theatre Availability' },
  { key: 'city-theatres', label: 'City-wise Theatre Availability' },
  { key: 'theatre-enquiries', label: 'Theatre-wise Enquiries' },
  { key: 'monthly-enquiries', label: 'Monthly Enquiry Reports' },
  { key: 'campaign-dates', label: 'Advertising Campaign Date Reports' },
  { key: 'enquiry-conversion', label: 'Enquiry Conversion Reports' },
  { key: 'customer-enquiries', label: 'Customer-wise Enquiry Reports' }
];

export default function AdminReportsPage() {
  const [reportType, setReportType] = useState('state-theatres');
  const [fromDate, setFromDate] = useState('');
  const [toDate, setToDate] = useState('');
  const [stateId, setStateId] = useState('');
  const [states, setStates] = useState([]);
  const [report, setReport] = useState(null);
  const [loading, setLoading] = useState(false);

  useEffect(() => {
    api.get('/admin/states').then((res) => setStates(res.data));
  }, []);

  const buildQuery = () => {
    const p = new URLSearchParams();
    if (fromDate) p.set('fromDate', fromDate);
    if (toDate) p.set('toDate', toDate);
    if (stateId) p.set('stateId', stateId);
    return p.toString();
  };

  const loadReport = () => {
    setLoading(true);
    const q = buildQuery();
    api.get(`/admin/reports/${reportType}${q ? `?${q}` : ''}`)
      .then((res) => setReport(res.data))
      .finally(() => setLoading(false));
  };

  useEffect(() => { loadReport(); }, [reportType, fromDate, toDate, stateId]);

  const exportFile = async (format) => {
    const q = buildQuery();
    const res = await api.get(`/admin/reports/${reportType}/${format}${q ? `?${q}` : ''}`, { responseType: 'blob' });
    const ext = format === 'pdf' ? 'pdf' : 'xlsx';
    const link = document.createElement('a');
    link.href = window.URL.createObjectURL(new Blob([res.data]));
    link.download = `${reportType}.${ext}`;
    link.click();
  };

  return (
    <div>
      <div className="d-flex flex-wrap justify-content-between align-items-center gap-2 mb-4">
        <h3 className="fw-bold mb-0">Analytics &amp; Reports</h3>
        <div className="d-flex gap-2">
          <button type="button" className="btn btn-outline-success btn-sm" onClick={() => exportFile('excel')}>
            <i className="bi bi-file-earmark-excel me-1"></i>Export Excel
          </button>
          <button type="button" className="btn btn-outline-danger btn-sm" onClick={() => exportFile('pdf')}>
            <i className="bi bi-file-earmark-pdf me-1"></i>Export PDF
          </button>
        </div>
      </div>

      <div className="card border-0 shadow-sm rounded-4 p-3 mb-4">
        <div className="row g-2 align-items-end">
          <div className="col-md-4">
            <label className="form-label small fw-bold">Report Type</label>
            <select className="form-select form-select-sm" value={reportType} onChange={(e) => setReportType(e.target.value)}>
              {REPORT_TYPES.map((r) => <option key={r.key} value={r.key}>{r.label}</option>)}
            </select>
          </div>
          <div className="col-md-3">
            <label className="form-label small fw-bold">State Filter (City Report)</label>
            <select className="form-select form-select-sm" value={stateId} onChange={(e) => setStateId(e.target.value)}>
              <option value="">All States</option>
              {states.map((s) => <option key={s.id} value={s.id}>{s.name}</option>)}
            </select>
          </div>
          <div className="col-md-2">
            <label className="form-label small fw-bold">From Date</label>
            <input type="date" className="form-control form-control-sm" value={fromDate} onChange={(e) => setFromDate(e.target.value)} />
          </div>
          <div className="col-md-2">
            <label className="form-label small fw-bold">To Date</label>
            <input type="date" className="form-control form-control-sm" value={toDate} onChange={(e) => setToDate(e.target.value)} />
          </div>
          <div className="col-md-1 d-grid">
            <button type="button" className="btn btn-dark btn-sm" onClick={loadReport}>Run</button>
          </div>
        </div>
      </div>

      <div className="card border-0 shadow-sm rounded-4 p-4">
        {loading ? (
          <div className="text-center py-4"><div className="spinner-border text-warning"></div></div>
        ) : report ? (
          <>
            <div className="d-flex justify-content-between align-items-center mb-3">
              <h5 className="fw-bold mb-0">{report.reportTitle}</h5>
              <small className="text-muted">Rows: {report.rows.length}</small>
            </div>
            <div className="table-responsive">
              <table className="table table-bordered table-hover align-middle small mb-0">
                <thead className="table-dark">
                  <tr>
                    {report.headers.map((h, i) => <th key={i}>{h}</th>)}
                  </tr>
                </thead>
                <tbody>
                  {report.rows.length === 0 ? (
                    <tr><td colSpan={report.headers.length} className="text-center text-muted py-4">No records for selected criteria.</td></tr>
                  ) : report.rows.map((row, ri) => (
                    <tr key={ri}>
                      {row.map((val, ci) => <td key={ci}>{val}</td>)}
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </>
        ) : null}
      </div>
    </div>
  );
}
