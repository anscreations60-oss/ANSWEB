import { useEffect, useState } from 'react';
import api from '../../api/client';
import { useAuth } from '../../context/AuthContext';

const emptyForm = {
  id: null,
  title: '',
  releaseDate: '',
  language: '',
  genre: '',
  description: '',
  displayOrder: 1,
  isActive: true
};

export default function AdminMoviePostersPage() {
  const { isAdmin } = useAuth();
  const [posters, setPosters] = useState([]);
  const [loading, setLoading] = useState(true);
  const [search, setSearch] = useState('');
  const [form, setForm] = useState(emptyForm);
  const [posterFile, setPosterFile] = useState(null);
  const [previewUrl, setPreviewUrl] = useState('');
  const [saving, setSaving] = useState(false);
  const [uploadingId, setUploadingId] = useState(null);
  const [msg, setMsg] = useState({ type: '', text: '' });

  const load = async () => {
    setLoading(true);
    try {
      const res = await api.get('/admin/movie-posters', {
        params: search.trim() ? { search: search.trim() } : {}
      });
      setPosters(res.data || []);
    } catch {
      setMsg({ type: 'danger', text: 'Failed to load movie posters.' });
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    load();
  }, []);

  const handleFileChange = (file) => {
    setPosterFile(file || null);
    if (file) {
      setPreviewUrl(URL.createObjectURL(file));
    }
  };

  const resetForm = () => {
    setForm({ ...emptyForm, displayOrder: posters.length + 1 });
    setPosterFile(null);
    setPreviewUrl('');
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setSaving(true);
    setMsg({ type: '', text: '' });

    try {
      const payload = {
        title: form.title,
        releaseDate: form.releaseDate,
        language: form.language || null,
        genre: form.genre || null,
        description: form.description || null,
        displayOrder: Number(form.displayOrder) || 0,
        isActive: form.isActive
      };

      let saved;
      if (form.id) {
        const res = await api.put(`/admin/movie-posters/${form.id}`, payload);
        saved = res.data;
      } else {
        const res = await api.post('/admin/movie-posters', payload);
        saved = res.data;
      }

      if (posterFile && saved?.id) {
        const fd = new FormData();
        fd.append('file', posterFile);
        await api.post(`/admin/movie-posters/${saved.id}/image`, fd);
      }

      setMsg({ type: 'success', text: form.id ? 'Movie poster updated successfully.' : 'Movie poster uploaded successfully.' });
      resetForm();
      await load();
    } catch (err) {
      setMsg({ type: 'danger', text: err.response?.data?.message || 'Could not save movie poster.' });
    } finally {
      setSaving(false);
    }
  };

  const startEdit = (p) => {
    setForm({
      id: p.id,
      title: p.title,
      releaseDate: p.releaseDate ? p.releaseDate.slice(0, 10) : '',
      language: p.language || '',
      genre: p.genre || '',
      description: p.description || '',
      displayOrder: p.displayOrder ?? 1,
      isActive: p.isActive
    });
    setPosterFile(null);
    setPreviewUrl(p.posterUrl || '');
    window.scrollTo({ top: 0, behavior: 'smooth' });
  };

  const handleQuickImageUpload = async (posterId, file) => {
    if (!file) return;
    setUploadingId(posterId);
    setMsg({ type: '', text: '' });
    try {
      const fd = new FormData();
      fd.append('file', file);
      await api.post(`/admin/movie-posters/${posterId}/image`, fd);
      setMsg({ type: 'success', text: 'Movie poster image updated.' });
      await load();
    } catch (err) {
      setMsg({ type: 'danger', text: err.response?.data?.message || 'Failed to upload poster image.' });
    } finally {
      setUploadingId(null);
    }
  };

  const toggleStatus = async (p) => {
    try {
      await api.patch(`/admin/movie-posters/${p.id}/toggle-status`);
      await load();
    } catch {
      setMsg({ type: 'danger', text: 'Could not toggle poster status.' });
    }
  };

  const handleDelete = async (p) => {
    if (!window.confirm(`Delete movie poster "${p.title}"?`)) return;
    try {
      await api.delete(`/admin/movie-posters/${p.id}`);
      setMsg({ type: 'success', text: `Deleted "${p.title}".` });
      if (form.id === p.id) resetForm();
      await load();
    } catch {
      setMsg({ type: 'danger', text: 'Failed to delete movie poster.' });
    }
  };

  const formatDate = (iso) => {
    if (!iso) return '—';
    return new Date(iso).toLocaleDateString('en-IN', { day: '2-digit', month: 'short', year: 'numeric' });
  };

  return (
    <div>
      <div className="d-flex flex-wrap justify-content-between align-items-center gap-3 mb-4">
        <div>
          <h3 className="fw-bold mb-1">Movie Posters &amp; Upcoming Releases</h3>
          <p className="text-muted small mb-0">
            Upload upcoming movie posters with release dates so advertisers can book screen ads for specific releases.
          </p>
        </div>
        <div className="d-flex gap-2">
          <input
            type="text"
            className="form-control form-control-sm"
            style={{ width: 220 }}
            placeholder="Search movie, language..."
            value={search}
            onChange={(e) => setSearch(e.target.value)}
            onKeyDown={(e) => e.key === 'Enter' && load()}
          />
          <button type="button" className="btn btn-outline-dark btn-sm" onClick={load}>
            <i className="bi bi-search"></i>
          </button>
        </div>
      </div>

      {msg.text && (
        <div className={`alert alert-${msg.type || 'info'} py-2 small`}>{msg.text}</div>
      )}

      {isAdmin && (
        <form className="card border-0 shadow-sm rounded-4 p-4 mb-4" onSubmit={handleSubmit}>
          <div className="d-flex justify-content-between align-items-center mb-3">
            <h6 className="fw-bold mb-0">
              {form.id ? `Edit Movie Poster: ${form.title}` : 'Upload New Movie Poster'}
            </h6>
            {form.id && (
              <button type="button" className="btn btn-outline-secondary btn-sm" onClick={resetForm}>
                Cancel Edit
              </button>
            )}
          </div>

          <div className="row g-3 align-items-start">
            <div className="col-lg-9">
              <div className="row g-3">
                <div className="col-md-5">
                  <label className="form-label small fw-semibold mb-1">Movie Title *</label>
                  <input
                    type="text"
                    className="form-control form-control-sm"
                    required
                    placeholder="e.g., Pushpa 3 / Regional Blockbuster"
                    value={form.title}
                    onChange={(e) => setForm({ ...form, title: e.target.value })}
                  />
                </div>
                <div className="col-md-3">
                  <label className="form-label small fw-semibold mb-1">Release Date *</label>
                  <input
                    type="date"
                    className="form-control form-control-sm"
                    required
                    value={form.releaseDate}
                    onChange={(e) => setForm({ ...form, releaseDate: e.target.value })}
                  />
                </div>
                <div className="col-md-2">
                  <label className="form-label small fw-semibold mb-1">Language</label>
                  <input
                    type="text"
                    className="form-control form-control-sm"
                    placeholder="Hindi / Marathi"
                    value={form.language}
                    onChange={(e) => setForm({ ...form, language: e.target.value })}
                  />
                </div>
                <div className="col-md-2">
                  <label className="form-label small fw-semibold mb-1">Order</label>
                  <input
                    type="number"
                    className="form-control form-control-sm"
                    value={form.displayOrder}
                    onChange={(e) => setForm({ ...form, displayOrder: e.target.value })}
                  />
                </div>

                <div className="col-md-4">
                  <label className="form-label small fw-semibold mb-1">Genre / Format</label>
                  <input
                    type="text"
                    className="form-control form-control-sm"
                    placeholder="Action Drama / Family"
                    value={form.genre}
                    onChange={(e) => setForm({ ...form, genre: e.target.value })}
                  />
                </div>
                <div className="col-md-5">
                  <label className="form-label small fw-semibold mb-1">
                    Poster Image (.jpg, .png, .webp) {!form.id ? '*' : ''}
                  </label>
                  <input
                    type="file"
                    className="form-control form-control-sm"
                    accept=".jpg,.jpeg,.png,.webp"
                    required={!form.id}
                    onChange={(e) => handleFileChange(e.target.files?.[0] || null)}
                  />
                </div>
                <div className="col-md-3 d-flex align-items-end">
                  <div className="form-check form-switch mb-1">
                    <input
                      className="form-check-input"
                      type="checkbox"
                      id="posterActiveSwitch"
                      checked={form.isActive}
                      onChange={(e) => setForm({ ...form, isActive: e.target.checked })}
                    />
                    <label className="form-check-label small fw-semibold" htmlFor="posterActiveSwitch">
                      Visible to Customers
                    </label>
                  </div>
                </div>

                <div className="col-12">
                  <label className="form-label small fw-semibold mb-1">Advertising Highlights / Description</label>
                  <input
                    type="text"
                    className="form-control form-control-sm"
                    placeholder="e.g., Festive release across 1,000+ multiplex & single screens. Prime pre-show ad slots open."
                    value={form.description}
                    onChange={(e) => setForm({ ...form, description: e.target.value })}
                  />
                </div>
              </div>
            </div>

            <div className="col-lg-3 d-flex flex-column align-items-center justify-content-between gap-2">
              <div
                className="rounded-3 border bg-light d-flex align-items-center justify-content-center overflow-hidden w-100"
                style={{ height: 155, maxWidth: 135 }}
              >
                {previewUrl ? (
                  <img src={previewUrl} alt="Poster preview" style={{ width: '100%', height: '100%', objectFit: 'cover' }} />
                ) : (
                  <div className="text-center text-muted small p-2">
                    <i className="bi bi-film fs-3 d-block mb-1"></i>
                    Poster Preview
                  </div>
                )}
              </div>
              <button type="submit" disabled={saving} className="btn btn-gold btn-sm w-100 fw-semibold">
                {saving ? 'Saving...' : (form.id ? 'Update Movie Poster' : 'Upload Movie Poster')}
              </button>
            </div>
          </div>
        </form>
      )}

      <div className="card border-0 shadow-sm rounded-4 overflow-hidden">
        <div className="table-responsive p-3">
          {loading ? (
            <div className="text-center py-4 text-muted">Loading movie posters...</div>
          ) : posters.length === 0 ? (
            <div className="text-center py-4 text-muted">No movie posters found. Upload your first poster above.</div>
          ) : (
            <table className="table align-middle small mb-0" style={{ minWidth: 840 }}>
              <thead className="table-light">
                <tr>
                  <th>Order</th>
                  <th>Poster</th>
                  <th>Movie Title</th>
                  <th>Release Date</th>
                  <th>Language / Genre</th>
                  <th>Highlights</th>
                  <th>Status</th>
                  <th className="text-end">Actions</th>
                </tr>
              </thead>
              <tbody>
                {posters.map((p) => (
                  <tr key={p.id}>
                    <td>{p.displayOrder}</td>
                    <td>
                      <div className="d-flex align-items-center gap-2">
                        {p.posterUrl ? (
                          <img
                            src={p.posterUrl}
                            alt={p.title}
                            style={{ width: 52, height: 70, objectFit: 'cover', borderRadius: 6, border: '1px solid #e2e8f0' }}
                          />
                        ) : (
                          <div
                            className="bg-light text-muted d-flex align-items-center justify-content-center rounded"
                            style={{ width: 52, height: 70 }}
                          >
                            <i className="bi bi-image"></i>
                          </div>
                        )}
                        {isAdmin && (
                          <label className="btn btn-outline-secondary btn-sm mb-0" title="Replace poster image">
                            {uploadingId === p.id ? '...' : <i className="bi bi-upload"></i>}
                            <input
                              type="file"
                              hidden
                              accept=".jpg,.jpeg,.png,.webp"
                              onChange={(e) => {
                                const file = e.target.files?.[0];
                                if (file) handleQuickImageUpload(p.id, file);
                                e.target.value = '';
                              }}
                            />
                          </label>
                        )}
                      </div>
                    </td>
                    <td className="fw-bold">{p.title}</td>
                    <td>
                      <span className="badge bg-warning-subtle text-dark border border-warning-subtle">
                        <i className="bi bi-calendar-event me-1"></i>
                        {formatDate(p.releaseDate)}
                      </span>
                    </td>
                    <td>
                      <div>{p.language || '—'}</div>
                      {p.genre && <div className="text-muted">{p.genre}</div>}
                    </td>
                    <td style={{ maxWidth: 260 }}>{p.description || '—'}</td>
                    <td>
                      <span className={`badge ${p.isActive ? 'bg-success' : 'bg-secondary'}`}>
                        {p.isActive ? 'Active' : 'Inactive'}
                      </span>
                    </td>
                    <td className="text-end">
                      {isAdmin && (
                        <div className="d-inline-flex gap-1">
                          <button
                            type="button"
                            className="btn btn-sm btn-outline-primary"
                            onClick={() => startEdit(p)}
                            title="Edit movie details"
                          >
                            Edit
                          </button>
                          <button
                            type="button"
                            className="btn btn-sm btn-outline-warning"
                            onClick={() => toggleStatus(p)}
                            title="Activate / Deactivate"
                          >
                            {p.isActive ? 'Hide' : 'Show'}
                          </button>
                          <button
                            type="button"
                            className="btn btn-sm btn-outline-danger"
                            onClick={() => handleDelete(p)}
                            title="Delete poster"
                          >
                            <i className="bi bi-trash"></i>
                          </button>
                        </div>
                      )}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          )}
        </div>
      </div>
    </div>
  );
}
