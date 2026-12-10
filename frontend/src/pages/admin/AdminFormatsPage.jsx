import { useEffect, useState } from 'react';
import api from '../../api/client';
import { useAuth } from '../../context/AuthContext';

export default function AdminFormatsPage() {
  const { isAdmin } = useAuth();
  const [formats, setFormats] = useState([]);
  const [form, setForm] = useState({ id: null, name: '', description: '', iconName: 'bi-film', displayOrder: 1, isActive: true });
  const [sampleFile, setSampleFile] = useState(null);
  const [uploadingId, setUploadingId] = useState(null);
  const [msg, setMsg] = useState('');

  const load = () => api.get('/admin/formats').then((res) => setFormats(res.data));
  useEffect(() => { load(); }, []);

  const handleSubmit = async (e) => {
    e.preventDefault();
    setMsg('');
    const payload = { ...form, displayOrder: Number(form.displayOrder) };
    let saved;
    if (form.id) {
      const res = await api.put(`/admin/formats/${form.id}`, payload);
      saved = res.data;
    } else {
      const res = await api.post('/admin/formats', payload);
      saved = res.data;
    }

    if (sampleFile && saved?.id) {
      const fd = new FormData();
      fd.append('file', sampleFile);
      await api.post(`/admin/formats/${saved.id}/image`, fd);
    }

    setForm({ id: null, name: '', description: '', iconName: 'bi-film', displayOrder: formats.length + 1, isActive: true });
    setSampleFile(null);
    setMsg('Service / format saved.');
    load();
  };

  const handleQuickImageUpload = async (formatId, file) => {
    if (!file) return;
    setUploadingId(formatId);
    setMsg('');
    try {
      const fd = new FormData();
      fd.append('file', file);
      await api.post(`/admin/formats/${formatId}/image`, fd);
      setMsg('Sample image updated.');
      load();
    } catch (err) {
      setMsg(err.response?.data?.message || 'Failed to upload image.');
    } finally {
      setUploadingId(null);
    }
  };

  return (
    <div>
      <h3 className="fw-bold mb-4">Services &amp; Advertising Formats Management</h3>
      {msg && <div className="alert alert-info py-2 small">{msg}</div>}

      {isAdmin && (
        <form className="card border-0 shadow-sm rounded-4 p-4 mb-4" onSubmit={handleSubmit}>
          <h6 className="fw-bold mb-3">{form.id ? 'Edit Service / Format' : 'Add Service / Advertising Format'}</h6>
          <div className="row g-3 align-items-end">
            <div className="col-md-3">
              <label className="form-label small fw-semibold mb-1">Service Name *</label>
              <input type="text" className="form-control form-control-sm" required placeholder="Service Name" value={form.name} onChange={(e) => setForm({ ...form, name: e.target.value })} />
            </div>
            <div className="col-md-4">
              <label className="form-label small fw-semibold mb-1">Description</label>
              <input type="text" className="form-control form-control-sm" placeholder="Description" value={form.description} onChange={(e) => setForm({ ...form, description: e.target.value })} />
            </div>
            <div className="col-md-1">
              <label className="form-label small fw-semibold mb-1">Order</label>
              <input type="number" className="form-control form-control-sm" placeholder="Order" value={form.displayOrder} onChange={(e) => setForm({ ...form, displayOrder: e.target.value })} />
            </div>
            <div className="col-md-2">
              <label className="form-label small fw-semibold mb-1">Sample Image</label>
              <input type="file" className="form-control form-control-sm" accept=".jpg,.jpeg,.png,.webp" onChange={(e) => setSampleFile(e.target.files?.[0] || null)} />
            </div>
            <div className="col-md-2 d-grid">
              <button type="submit" className="btn btn-gold btn-sm">{form.id ? 'Update' : 'Add Service'}</button>
            </div>
          </div>
        </form>
      )}

      <div className="card border-0 shadow-sm rounded-4 overflow-hidden">
        <div className="table-responsive p-3">
          <table className="table align-middle small mb-0" style={{ minWidth: 820 }}>
            <thead className="table-light">
              <tr><th>Order</th><th>Sample Image</th><th>Service / Format Name</th><th>Description</th><th>Theatres</th><th>Status</th><th className="text-end">Actions</th></tr>
            </thead>
            <tbody>
              {formats.map((f) => (
                <tr key={f.id}>
                  <td>{f.displayOrder}</td>
                  <td>
                    <div className="d-flex align-items-center gap-2">
                      {f.sampleImageUrl ? (
                        <img
                          src={f.sampleImageUrl}
                          alt={f.name}
                          className="rounded border bg-dark"
                          style={{ width: 84, height: 46, objectFit: 'cover' }}
                        />
                      ) : (
                        <div className="rounded bg-dark text-warning d-flex align-items-center justify-content-center" style={{ width: 84, height: 46 }}>
                          <i className={`bi ${f.iconName || 'bi-film'}`}></i>
                        </div>
                      )}
                      {isAdmin && (
                        <label className="btn btn-outline-secondary btn-sm py-0 px-2 mb-0" style={{ cursor: 'pointer' }}>
                          {uploadingId === f.id ? '...' : <><i className="bi bi-upload me-1"></i>Upload</>}
                          <input
                            type="file"
                            className="d-none"
                            accept=".jpg,.jpeg,.png,.webp"
                            onChange={(e) => handleQuickImageUpload(f.id, e.target.files?.[0])}
                          />
                        </label>
                      )}
                    </div>
                  </td>
                  <td className="fw-semibold text-nowrap"><i className={`bi ${f.iconName || 'bi-film'} text-warning me-2`}></i>{f.name}</td>
                  <td className="text-muted">{f.description}</td>
                  <td>{f.theatreCount}</td>
                  <td><span className={`badge ${f.isActive ? 'bg-success' : 'bg-secondary'}`}>{f.isActive ? 'Active' : 'Inactive'}</span></td>
                  <td className="text-end">
                    {isAdmin && (
                      <button type="button" className="btn btn-outline-primary btn-sm" onClick={() => setForm({
                        id: f.id, name: f.name, description: f.description || '', iconName: f.iconName || 'bi-film',
                        displayOrder: f.displayOrder, isActive: f.isActive
                      })}>Edit</button>
                    )}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </div>
    </div>
  );
}
