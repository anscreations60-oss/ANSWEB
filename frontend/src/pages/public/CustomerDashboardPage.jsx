import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import api from '../../api/client';
import SeoHead from '../../components/SeoHead';
import { useAuth } from '../../context/AuthContext';

function getStatusBadgeClass(status) {
  switch (status) {
    case 'New':
      return 'bg-primary';
    case 'Contacted':
      return 'bg-info text-dark';
    case 'Proposal Sent':
      return 'bg-warning text-dark';
    case 'Negotiation in Process':
      return 'bg-secondary';
    case 'Confirmed':
      return 'bg-success';
    case 'Closed':
      return 'bg-dark';
    case 'Not interested':
      return 'bg-danger';
    default:
      return 'bg-dark';
  }
}

export default function CustomerDashboardPage() {
  const { user } = useAuth();
  const [enquiries, setEnquiries] = useState([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    api.get('/customer/enquiries')
      .then((res) => setEnquiries(res.data))
      .catch(() => setEnquiries([]))
      .finally(() => setLoading(false));
  }, []);

  return (
    <>
      <SeoHead title="My Enquiries" description="Track your cinema advertising rate enquiries and status updates." />
      <section className="hero-cinema py-4">
        <div className="container d-flex flex-wrap justify-content-between align-items-center gap-3">
          <div>
            <span className="badge bg-warning text-dark mb-1">Client Account</span>
            <h1 className="h3 fw-bold mb-0">Welcome, {user?.fullName}</h1>
            <small className="text-light text-opacity-75">
              User ID: {user?.username} &middot; {user?.email}
            </small>
          </div>
          <div className="d-flex gap-2">
            <Link to="/my-profile" className="btn btn-outline-light btn-sm">
              <i className="bi bi-person-gear me-1"></i>User Profile &amp; GST
            </Link>
            <Link to="/theatres" className="btn btn-gold btn-sm">
              <i className="bi bi-plus-circle me-1"></i>New Theatre Enquiry
            </Link>
          </div>
        </div>
      </section>

      <section className="py-4">
        <div className="container">
          <div className="d-flex justify-content-between align-items-center mb-3">
            <h4 className="fw-bold mb-0">My Submitted Enquiries ({enquiries.length})</h4>
          </div>

          {loading ? (
            <div className="text-center py-5"><div className="spinner-border text-warning"></div></div>
          ) : enquiries.length === 0 ? (
            <div className="card border-0 shadow-sm rounded-4 p-5 text-center">
              <i className="bi bi-inbox fs-1 text-muted"></i>
              <h5 className="fw-bold mt-2">No Enquiries Found</h5>
              <p className="text-muted small">Browse theatres and submit your first advertising rate enquiry.</p>
              <div>
                <Link to="/theatres" className="btn btn-gold">Explore Theatres</Link>
              </div>
            </div>
          ) : (
            <div className="d-grid gap-3">
              {enquiries.map((eq) => (
                <div className="card border-0 shadow-sm rounded-4 p-4" key={eq.id}>
                  <div className="d-flex flex-wrap justify-content-between align-items-start gap-2 mb-3 pb-2 border-bottom">
                    <div>
                      <span className="fw-bold fs-5 me-2">{eq.enquiryCode}</span>
                      <span className={`badge ${getStatusBadgeClass(eq.status)} fs-6`}>{eq.status}</span>
                    </div>
                    <div className="small text-muted">
                      Submitted: {new Date(eq.createdAt).toLocaleString()}
                    </div>
                  </div>

                  <div className="row g-3 small">
                    <div className="col-md-4">
                      <div className="text-muted">Location</div>
                      <div className="fw-semibold">{eq.cityName}, {eq.stateName}</div>
                    </div>
                    <div className="col-md-4">
                      <div className="text-muted">Campaign Period &amp; Spot</div>
                      <div className="fw-semibold">
                        {new Date(eq.campaignFromDate).toLocaleDateString()} – {new Date(eq.campaignToDate).toLocaleDateString()} ({eq.durationDays} Days)
                        {eq.adDurationSeconds ? ` · ${eq.adDurationSeconds} Sec` : ''}
                      </div>
                    </div>
                    <div className="col-md-4">
                      <div className="text-muted">Selected Theatres ({eq.theatres.length})</div>
                      <div className="fw-semibold">{eq.selectedTheatresSummary}</div>
                    </div>
                    {eq.message && (
                      <div className="col-12">
                        <span className="text-muted">Your Note: </span>
                        <span>{eq.message}</span>
                      </div>
                    )}
                  </div>

                  {eq.quotations?.length > 0 && (
                    <div className="mt-3 pt-3 border-top">
                      <div className="small fw-bold mb-2 text-dark">Quotations / Proposals</div>
                      <div className="d-flex flex-wrap gap-2">
                        {eq.quotations.map((q) => (
                          <div key={q.id} className="p-2 px-3 bg-light border rounded-3 small d-flex align-items-center gap-3">
                            <span>
                              <strong>{q.quotationNumber}</strong> &mdash; {q.currency} {Number(q.amount).toLocaleString()}
                            </span>
                            {q.pdfFilePath && (
                              <a href={q.pdfFilePath} target="_blank" rel="noreferrer" className="btn btn-outline-danger btn-sm py-0">
                                <i className="bi bi-file-earmark-pdf me-1"></i>Download PDF
                              </a>
                            )}
                          </div>
                        ))}
                      </div>
                    </div>
                  )}
                </div>
              ))}
            </div>
          )}
        </div>
      </section>
    </>
  );
}
