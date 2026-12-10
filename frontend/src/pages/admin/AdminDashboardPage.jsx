import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import api from '../../api/client';

export default function AdminDashboardPage() {
  const [data, setData] = useState(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    api.get('/admin/dashboard')
      .then((res) => setData(res.data))
      .catch(() => {})
      .finally(() => setLoading(false));
  }, []);

  if (loading) return <div className="text-center py-5"><div className="spinner-border text-warning"></div></div>;
  if (!data) return <div className="alert alert-danger">Unable to load dashboard metrics.</div>;

  const cards = [
    { label: 'Total Theatres', value: data.totalTheatres, sub: `${data.activeTheatres} Active`, icon: 'bi-building', color: 'primary' },
    { label: 'Total States', value: data.totalStates, sub: 'Covered Regions', icon: 'bi-map', color: 'info' },
    { label: 'Total Cities', value: data.totalCities, sub: 'Active Markets', icon: 'bi-geo-alt', color: 'secondary' },
    { label: 'Total Enquiries', value: data.totalEnquiries, sub: 'All Time', icon: 'bi-inbox-fill', color: 'dark' },
    { label: 'New Enquiries', value: data.newEnquiries, sub: 'Needs Attention', icon: 'bi-bell-fill', color: 'danger' },
    { label: 'Pending Enquiries', value: data.pendingEnquiries, sub: 'In Follow-up / Quote', icon: 'bi-hourglass-split', color: 'warning' },
    { label: 'Completed Enquiries', value: data.completedEnquiries, sub: 'Confirmed / Closed', icon: 'bi-check-circle-fill', color: 'success' }
  ];

  return (
    <div>
      <div className="d-flex justify-content-between align-items-center mb-4">
        <h3 className="fw-bold mb-0">Admin Dashboard</h3>
        <div className="d-flex gap-2">
          <Link to="/admin/theatres" className="btn btn-outline-dark btn-sm">Manage Theatres</Link>
          <Link to="/admin/enquiries" className="btn btn-gold btn-sm">View All Enquiries</Link>
        </div>
      </div>

      <div className="row g-3 mb-4">
        {cards.map((c) => (
          <div className="col-6 col-md-4 col-xl-3" key={c.label}>
            <div className="card border-0 shadow-sm rounded-4 p-3 h-100">
              <div className="d-flex justify-content-between align-items-start">
                <div>
                  <div className="small text-muted fw-semibold">{c.label}</div>
                  <div className="fs-2 fw-bold text-dark my-1">{c.value}</div>
                  <div className="small text-muted">{c.sub}</div>
                </div>
                <span className={`badge bg-${c.color} bg-opacity-10 text-${c.color} p-2 rounded-3`}>
                  <i className={`bi ${c.icon} fs-5`}></i>
                </span>
              </div>
            </div>
          </div>
        ))}
      </div>

      <div className="row g-4">
        <div className="col-lg-8">
          <div className="card border-0 shadow-sm rounded-4">
            <div className="card-header bg-white border-0 pt-3 px-4 d-flex justify-content-between align-items-center">
              <h5 className="fw-bold mb-0">Recent Rate Enquiries</h5>
              <Link to="/admin/enquiries" className="small text-decoration-none">View All</Link>
            </div>
            <div className="table-responsive p-3">
              <table className="table table-hover align-middle small mb-0">
                <thead className="table-light">
                  <tr>
                    <th>Enquiry ID</th>
                    <th>Customer</th>
                    <th>Location</th>
                    <th>Ad Spot</th>
                    <th>Duration</th>
                    <th>Status</th>
                    <th></th>
                  </tr>
                </thead>
                <tbody>
                  {data.recentEnquiries.length === 0 ? (
                    <tr><td colSpan="7" className="text-center text-muted py-4">No enquiries received yet.</td></tr>
                  ) : data.recentEnquiries.map((e) => (
                    <tr key={e.id}>
                      <td className="fw-bold">
                        <Link to={`/admin/enquiries?enquiryId=${e.id}`} className="text-primary text-decoration-none">
                          {e.enquiryCode}
                        </Link>
                      </td>
                      <td>{e.customerName}</td>
                      <td>{e.cityName}, {e.stateName}</td>
                      <td>{e.adDurationSeconds ? `${e.adDurationSeconds} Sec` : e.advertisingFormatName}</td>
                      <td>{e.durationDays}d</td>
                      <td><span className="badge bg-dark">{e.status}</span></td>
                      <td className="text-end">
                        <Link to="/admin/enquiries" className="btn btn-gold btn-sm py-0 px-2">Update</Link>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>
        </div>

        <div className="col-lg-4">
          <div className="card border-0 shadow-sm rounded-4 p-4 h-100">
            <h5 className="fw-bold mb-3">Enquiries by Status</h5>
            <div className="d-grid gap-2">
              {data.enquiriesByStatus.map((item) => (
                <div key={item.status} className="d-flex justify-content-between align-items-center p-2 bg-light rounded-3">
                  <span className="small fw-semibold">{item.status}</span>
                  <span className="badge bg-dark">{item.count}</span>
                </div>
              ))}
            </div>
          </div>
        </div>
      </div>
    </div>
  );
}
