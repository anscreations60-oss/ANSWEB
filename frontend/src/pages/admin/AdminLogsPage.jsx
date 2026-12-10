import { useEffect, useState } from 'react';
import api from '../../api/client';

export default function AdminLogsPage() {
  const [logs, setLogs] = useState({ items: [], totalCount: 0 });
  const [page, setPage] = useState(1);

  useEffect(() => {
    api.get(`/admin/activity-logs?page=${page}&pageSize=25`).then((res) => setLogs(res.data));
  }, [page]);

  return (
    <div>
      <h3 className="fw-bold mb-4">Admin Activity Logs</h3>
      <div className="card border-0 shadow-sm rounded-4">
        <div className="table-responsive p-3">
          <table className="table table-hover align-middle small mb-0">
            <thead className="table-light">
              <tr><th>Timestamp (UTC)</th><th>Actor</th><th>Role</th><th>Action</th><th>Entity</th><th>Details</th><th>IP</th></tr>
            </thead>
            <tbody>
              {logs.items.map((l) => (
                <tr key={l.id}>
                  <td className="text-nowrap">{new Date(l.createdAt).toLocaleString()}</td>
                  <td className="fw-semibold">{l.actorName}</td>
                  <td><span className="badge bg-secondary">{l.actorRole}</span></td>
                  <td className="fw-bold">{l.action}</td>
                  <td>{l.entityType} {l.entityId ? `#${l.entityId}` : ''}</td>
                  <td>{l.details}</td>
                  <td className="text-muted">{l.ipAddress || '-'}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </div>
    </div>
  );
}
