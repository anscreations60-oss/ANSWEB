import { useEffect, useState } from 'react';
import api from '../../api/client';
import { useAuth } from '../../context/AuthContext';

export default function AdminTheatresPage() {
  const { isAdmin } = useAuth();
  const [theatres, setTheatres] = useState({ items: [], totalCount: 0, totalPages: 1 });
  const [states, setStates] = useState([]);
  const [cities, setCities] = useState([]);
  const [formats, setFormats] = useState([]);

  const [filterStateId, setFilterStateId] = useState('');
  const [filterCityId, setFilterCityId] = useState('');
  const [search, setSearch] = useState('');
  const [page, setPage] = useState(1);
  const [loading, setLoading] = useState(true);

  // Add/Edit Modal
  const [showForm, setShowForm] = useState(false);
  const [editingTheatre, setEditingTheatre] = useState(null);
  const [form, setForm] = useState({
    name: '', cinemaChain: '', stateId: '', cityId: '', address: '', pinCode: '',
    numberOfScreens: 1, contactPerson: '', contactNumber: '', email: '', isActive: true, formatIds: []
  });
  const [formCities, setFormCities] = useState([]);
  const [imageFile, setImageFile] = useState(null);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState('');

  // Screens Modal
  const [screenTheatre, setScreenTheatre] = useState(null);
  const [screens, setScreens] = useState([]);
  const [newScreen, setNewScreen] = useState({ screenName: '', seatingCapacity: 200, screenType: '2D' });

  // Bulk Upload Modal
  const [showBulk, setShowBulk] = useState(false);
  const [bulkFile, setBulkFile] = useState(null);
  const [bulkResult, setBulkResult] = useState(null);
  const [bulkUploading, setBulkUploading] = useState(false);

  const loadMasterData = () => {
    Promise.all([
      api.get('/admin/states'),
      api.get('/admin/formats')
    ]).then(([sRes, fRes]) => {
      setStates(sRes.data);
      setFormats(fRes.data);
    });
  };

  const loadTheatres = () => {
    setLoading(true);
    const params = new URLSearchParams({ page: String(page), pageSize: '15' });
    if (filterStateId) params.set('stateId', filterStateId);
    if (filterCityId) params.set('cityId', filterCityId);
    if (search.trim()) params.set('search', search.trim());

    api.get(`/admin/theatres?${params.toString()}`)
      .then((res) => setTheatres(res.data))
      .finally(() => setLoading(false));
  };

  useEffect(() => { loadMasterData(); }, []);
  useEffect(() => { loadTheatres(); }, [filterStateId, filterCityId, search, page]);

  useEffect(() => {
    if (!filterStateId) { setCities([]); return; }
    api.get(`/admin/cities?stateId=${filterStateId}`).then((res) => setCities(res.data));
  }, [filterStateId]);

  useEffect(() => {
    if (!form.stateId) { setFormCities([]); return; }
    api.get(`/admin/cities?stateId=${form.stateId}`).then((res) => setFormCities(res.data));
  }, [form.stateId]);

  const openCreate = () => {
    setEditingTheatre(null);
    setError('');
    setImageFile(null);
    setForm({
      name: '', cinemaChain: '', stateId: '', cityId: '', address: '', pinCode: '',
      numberOfScreens: 1, contactPerson: '', contactNumber: '', email: '', isActive: true,
      formatIds: formats.filter((f) => f.isActive).slice(0, 2).map((f) => f.id)
    });
    setShowForm(true);
  };

  const openEdit = (t) => {
    setEditingTheatre(t);
    setError('');
    setImageFile(null);
    setForm({
      name: t.name,
      cinemaChain: t.cinemaChain || '',
      stateId: String(t.stateId),
      cityId: String(t.cityId),
      address: t.address,
      pinCode: t.pinCode,
      numberOfScreens: t.numberOfScreens,
      contactPerson: t.contactPerson || '',
      contactNumber: t.contactNumber || '',
      email: t.email || '',
      isActive: t.isActive,
      formatIds: t.formats.map((f) => f.id)
    });
    setShowForm(true);
  };

  const toggleFormat = (id) => {
    setForm((prev) => ({
      ...prev,
      formatIds: prev.formatIds.includes(id)
        ? prev.formatIds.filter((x) => x !== id)
        : [...prev.formatIds, id]
    }));
  };

  const handleSave = async (e) => {
    e.preventDefault();
    setError('');
    setSaving(true);
    try {
      const payload = {
        ...form,
        stateId: Number(form.stateId),
        cityId: Number(form.cityId),
        numberOfScreens: Number(form.numberOfScreens),
        email: form.email.trim() || null
      };
      let saved;
      if (editingTheatre) {
        const res = await api.put(`/admin/theatres/${editingTheatre.id}`, payload);
        saved = res.data;
      } else {
        const res = await api.post('/admin/theatres', payload);
        saved = res.data;
      }

      if (imageFile && saved?.id) {
        const fd = new FormData();
        fd.append('file', imageFile);
        await api.post(`/admin/theatres/${saved.id}/image`, fd);
      }

      setShowForm(false);
      loadTheatres();
    } catch (err) {
      setError(err.response?.data?.message || 'Failed to save theatre.');
    } finally {
      setSaving(false);
    }
  };

  const handleToggleStatus = async (id) => {
    await api.patch(`/admin/theatres/${id}/toggle-status`);
    loadTheatres();
  };

  const handleDelete = async (t) => {
    if (!window.confirm(`Delete theatre "${t.name}" (${t.theatreCode})?`)) return;
    try {
      await api.delete(`/admin/theatres/${t.id}`);
      loadTheatres();
    } catch (err) {
      alert(err.response?.data?.message || 'Unable to delete theatre.');
    }
  };

  const openScreens = async (t) => {
    setScreenTheatre(t);
    const res = await api.get(`/admin/theatres/${t.id}/screens`);
    setScreens(res.data);
  };

  const handleAddScreen = async (e) => {
    e.preventDefault();
    if (!screenTheatre) return;
    await api.post(`/admin/theatres/${screenTheatre.id}/screens`, {
      screenName: newScreen.screenName,
      seatingCapacity: Number(newScreen.seatingCapacity),
      screenType: newScreen.screenType,
      isActive: true
    });
    setNewScreen({ screenName: '', seatingCapacity: 200, screenType: '2D' });
    const res = await api.get(`/admin/theatres/${screenTheatre.id}/screens`);
    setScreens(res.data);
    loadTheatres();
  };

  const handleDeleteScreen = async (screenId) => {
    await api.delete(`/admin/theatres/${screenTheatre.id}/screens/${screenId}`);
    const res = await api.get(`/admin/theatres/${screenTheatre.id}/screens`);
    setScreens(res.data);
  };

  const downloadBlob = async (url, filename) => {
    const res = await api.get(url, { responseType: 'blob' });
    const link = document.createElement('a');
    link.href = window.URL.createObjectURL(new Blob([res.data]));
    link.download = filename;
    link.click();
  };

  const handleBulkUpload = async (e) => {
    e.preventDefault();
    if (!bulkFile) return;
    setBulkUploading(true);
    setBulkResult(null);
    try {
      const fd = new FormData();
      fd.append('file', bulkFile);
      const res = await api.post('/admin/theatres/bulk-upload', fd);
      setBulkResult(res.data);
      loadTheatres();
    } catch (err) {
      setBulkResult({ totalRows: 0, importedCount: 0, skippedCount: 0, errors: [err.response?.data?.message || 'Upload failed.'] });
    } finally {
      setBulkUploading(false);
    }
  };

  return (
    <div>
      <div className="d-flex flex-wrap justify-content-between align-items-center gap-2 mb-4">
        <h3 className="fw-bold mb-0">Theatre Management</h3>
        <div className="d-flex flex-wrap gap-2">
          <button
            type="button"
            className="btn btn-outline-success btn-sm"
            onClick={() => downloadBlob('/admin/theatres/export', 'Theatres_Export.xlsx')}
          >
            <i className="bi bi-file-earmark-excel me-1"></i>Download Excel
          </button>
          {isAdmin && (
            <>
              <button type="button" className="btn btn-outline-dark btn-sm" onClick={() => { setShowBulk(true); setBulkResult(null); }}>
                <i className="bi bi-upload me-1"></i>Bulk Upload (Excel/CSV)
              </button>
              <button type="button" className="btn btn-gold btn-sm" onClick={openCreate}>
                <i className="bi bi-plus-lg me-1"></i>Add New Theatre
              </button>
            </>
          )}
        </div>
      </div>

      {/* Filter Bar */}
      <div className="card border-0 shadow-sm rounded-4 p-3 mb-4">
        <div className="row g-2">
          <div className="col-md-3">
            <select className="form-select form-select-sm" value={filterStateId} onChange={(e) => { setFilterStateId(e.target.value); setFilterCityId(''); setPage(1); }}>
              <option value="">All States</option>
              {states.map((s) => <option key={s.id} value={s.id}>{s.name}</option>)}
            </select>
          </div>
          <div className="col-md-3">
            <select className="form-select form-select-sm" value={filterCityId} disabled={!filterStateId} onChange={(e) => { setFilterCityId(e.target.value); setPage(1); }}>
              <option value="">All Cities</option>
              {cities.map((c) => <option key={c.id} value={c.id}>{c.name}</option>)}
            </select>
          </div>
          <div className="col-md-4">
            <input
              type="text"
              className="form-control form-control-sm"
              placeholder="Search by Theatre Name, Code, or Chain..."
              value={search}
              onChange={(e) => { setSearch(e.target.value); setPage(1); }}
            />
          </div>
          <div className="col-md-2 d-grid">
            <button type="button" className="btn btn-outline-secondary btn-sm" onClick={() => { setFilterStateId(''); setFilterCityId(''); setSearch(''); setPage(1); }}>
              Reset
            </button>
          </div>
        </div>
      </div>

      {/* Table */}
      <div className="card border-0 shadow-sm rounded-4">
        <div className="table-responsive p-3">
          <table className="table table-hover align-middle small mb-0">
            <thead className="table-light">
              <tr>
                <th>ID</th>
                <th>Theatre</th>
                <th>Chain</th>
                <th>State / City</th>
                <th>Screens</th>
                <th>Formats</th>
                <th>Status</th>
                <th className="text-end">Actions</th>
              </tr>
            </thead>
            <tbody>
              {loading ? (
                <tr><td colSpan="8" className="text-center py-4">Loading...</td></tr>
              ) : theatres.items.length === 0 ? (
                <tr><td colSpan="8" className="text-center text-muted py-4">No theatres found.</td></tr>
              ) : theatres.items.map((t) => (
                <tr key={t.id}>
                  <td className="fw-bold">{t.theatreCode}</td>
                  <td>
                    <div className="d-flex align-items-center gap-2">
                      {t.imageUrl ? (
                        <img src={t.imageUrl} alt={t.name} className="rounded" style={{ width: 42, height: 32, objectFit: 'cover' }} />
                      ) : (
                        <div className="rounded bg-dark text-warning d-flex align-items-center justify-content-center" style={{ width: 42, height: 32 }}>
                          <i className="bi bi-film"></i>
                        </div>
                      )}
                      <div>
                        <div className="fw-semibold">{t.name}</div>
                        <div className="text-muted" style={{ fontSize: '0.75rem' }}>
                          {t.address}{t.pinCode && !/^0+$/.test(t.pinCode.trim()) ? `, ${t.pinCode}` : ''}
                        </div>
                      </div>
                    </div>
                  </td>
                  <td>{t.cinemaChain || '-'}</td>
                  <td>{t.cityName}, {t.stateName}</td>
                  <td>
                    <button type="button" className="btn btn-outline-dark btn-sm py-0 px-2" onClick={() => openScreens(t)}>
                      {t.numberOfScreens} Screens
                    </button>
                  </td>
                  <td>
                    <div className="d-flex flex-wrap gap-1">
                      {t.formats.map((f) => (
                        <span key={f.id} className="badge bg-warning bg-opacity-25 text-dark">{f.name.replace(' Advertising', '')}</span>
                      ))}
                    </div>
                  </td>
                  <td>
                    <span className={`badge ${t.isActive ? 'bg-success' : 'bg-secondary'}`}>
                      {t.isActive ? 'Active' : 'Inactive'}
                    </span>
                  </td>
                  <td className="text-end">
                    {isAdmin && (
                      <div className="btn-group btn-group-sm">
                        <button type="button" className="btn btn-outline-primary" onClick={() => openEdit(t)} title="Edit">
                          <i className="bi bi-pencil"></i>
                        </button>
                        <button type="button" className="btn btn-outline-warning" onClick={() => handleToggleStatus(t.id)} title="Toggle Active/Inactive">
                          <i className="bi bi-power"></i>
                        </button>
                        <button type="button" className="btn btn-outline-danger" onClick={() => handleDelete(t)} title="Delete">
                          <i className="bi bi-trash"></i>
                        </button>
                      </div>
                    )}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </div>

      {/* Add/Edit Theatre Modal */}
      {showForm && (
        <div className="modal d-block" style={{ backgroundColor: 'rgba(0,0,0,0.6)' }}>
          <div className="modal-dialog modal-lg modal-dialog-scrollable">
            <form className="modal-content rounded-4" onSubmit={handleSave}>
              <div className="modal-header">
                <h5 className="modal-title fw-bold">{editingTheatre ? `Edit Theatre (${editingTheatre.theatreCode})` : 'Add New Theatre'}</h5>
                <button type="button" className="btn-close" onClick={() => setShowForm(false)}></button>
              </div>
              <div className="modal-body">
                {error && <div className="alert alert-danger py-2 small">{error}</div>}
                <div className="row g-3">
                  <div className="col-md-6">
                    <label className="form-label small fw-semibold">Theatre Name *</label>
                    <input type="text" className="form-control" required value={form.name} onChange={(e) => setForm({ ...form, name: e.target.value })} />
                  </div>
                  <div className="col-md-6">
                    <label className="form-label small fw-semibold">Cinema Chain</label>
                    <input type="text" className="form-control" placeholder="e.g. PVR INOX, Cinépolis" value={form.cinemaChain} onChange={(e) => setForm({ ...form, cinemaChain: e.target.value })} />
                  </div>
                  <div className="col-md-6">
                    <label className="form-label small fw-semibold">State *</label>
                    <select className="form-select" required value={form.stateId} onChange={(e) => setForm({ ...form, stateId: e.target.value, cityId: '' })}>
                      <option value="">Select State</option>
                      {states.map((s) => <option key={s.id} value={s.id}>{s.name}</option>)}
                    </select>
                  </div>
                  <div className="col-md-6">
                    <label className="form-label small fw-semibold">City *</label>
                    <select className="form-select" required value={form.cityId} onChange={(e) => setForm({ ...form, cityId: e.target.value })}>
                      <option value="">Select City</option>
                      {formCities.map((c) => <option key={c.id} value={c.id}>{c.name}</option>)}
                    </select>
                  </div>
                  <div className="col-md-8">
                    <label className="form-label small fw-semibold">Full Address *</label>
                    <input type="text" className="form-control" required value={form.address} onChange={(e) => setForm({ ...form, address: e.target.value })} />
                  </div>
                  <div className="col-md-4">
                    <label className="form-label small fw-semibold">PIN Code</label>
                    <input type="text" className="form-control" value={form.pinCode} onChange={(e) => setForm({ ...form, pinCode: e.target.value })} />
                  </div>
                  <div className="col-md-4">
                    <label className="form-label small fw-semibold">Number of Screens *</label>
                    <input type="number" min="1" max="50" className="form-control" required value={form.numberOfScreens} onChange={(e) => setForm({ ...form, numberOfScreens: e.target.value })} />
                  </div>
                  <div className="col-md-4">
                    <label className="form-label small fw-semibold">Contact Person</label>
                    <input type="text" className="form-control" value={form.contactPerson} onChange={(e) => setForm({ ...form, contactPerson: e.target.value })} />
                  </div>
                  <div className="col-md-4">
                    <label className="form-label small fw-semibold">Contact Number</label>
                    <input type="text" className="form-control" value={form.contactNumber} onChange={(e) => setForm({ ...form, contactNumber: e.target.value })} />
                  </div>
                  <div className="col-md-6">
                    <label className="form-label small fw-semibold">Theatre Email</label>
                    <input type="email" className="form-control" value={form.email} onChange={(e) => setForm({ ...form, email: e.target.value })} />
                  </div>
                  <div className="col-md-6">
                    <label className="form-label small fw-semibold">Theatre Image / Logo</label>
                    <input type="file" className="form-control" accept=".jpg,.jpeg,.png,.webp" onChange={(e) => setImageFile(e.target.files?.[0] || null)} />
                  </div>
                  <div className="col-12">
                    <label className="form-label small fw-semibold">Available Advertising Formats</label>
                    <div className="d-flex flex-wrap gap-3 p-2 bg-light rounded border">
                      {formats.map((f) => (
                        <label className="form-check-label d-flex align-items-center gap-1" key={f.id}>
                          <input
                            type="checkbox"
                            className="form-check-input"
                            checked={form.formatIds.includes(f.id)}
                            onChange={() => toggleFormat(f.id)}
                          />
                          <span className="small">{f.name}</span>
                        </label>
                      ))}
                    </div>
                  </div>
                  <div className="col-12">
                    <div className="form-check form-switch">
                      <input type="checkbox" className="form-check-input" id="tActive" checked={form.isActive} onChange={(e) => setForm({ ...form, isActive: e.target.checked })} />
                      <label className="form-check-label" htmlFor="tActive">Active (Visible on Public Website)</label>
                    </div>
                  </div>
                </div>
              </div>
              <div className="modal-footer">
                <button type="button" className="btn btn-outline-secondary" onClick={() => setShowForm(false)}>Cancel</button>
                <button type="submit" className="btn btn-gold" disabled={saving}>{saving ? 'Saving...' : 'Save Theatre'}</button>
              </div>
            </form>
          </div>
        </div>
      )}

      {/* Screens Modal */}
      {screenTheatre && (
        <div className="modal d-block" style={{ backgroundColor: 'rgba(0,0,0,0.6)' }}>
          <div className="modal-dialog modal-lg">
            <div className="modal-content rounded-4">
              <div className="modal-header">
                <h5 className="modal-title fw-bold">Manage Screens: {screenTheatre.name}</h5>
                <button type="button" className="btn-close" onClick={() => setScreenTheatre(null)}></button>
              </div>
              <div className="modal-body">
                {isAdmin && (
                  <form className="row g-2 mb-3 p-3 bg-light rounded-3" onSubmit={handleAddScreen}>
                    <div className="col-md-4">
                      <input type="text" className="form-control form-control-sm" required placeholder="Screen Name (e.g. Audi 1)" value={newScreen.screenName} onChange={(e) => setNewScreen({ ...newScreen, screenName: e.target.value })} />
                    </div>
                    <div className="col-md-3">
                      <input type="number" className="form-control form-control-sm" min="10" required placeholder="Seats" value={newScreen.seatingCapacity} onChange={(e) => setNewScreen({ ...newScreen, seatingCapacity: e.target.value })} />
                    </div>
                    <div className="col-md-3">
                      <select className="form-select form-select-sm" value={newScreen.screenType} onChange={(e) => setNewScreen({ ...newScreen, screenType: e.target.value })}>
                        <option>2D</option><option>3D</option><option>IMAX</option><option>4DX</option><option>Dolby Atmos</option>
                      </select>
                    </div>
                    <div className="col-md-2 d-grid">
                      <button type="submit" className="btn btn-gold btn-sm">Add Screen</button>
                    </div>
                  </form>
                )}
                <table className="table table-sm align-middle">
                  <thead><tr><th>Screen</th><th>Capacity</th><th>Type</th><th></th></tr></thead>
                  <tbody>
                    {screens.map((s) => (
                      <tr key={s.id}>
                        <td className="fw-semibold">{s.screenName}</td>
                        <td>{s.seatingCapacity} seats</td>
                        <td><span className="badge bg-dark">{s.screenType || '2D'}</span></td>
                        <td className="text-end">
                          {isAdmin && (
                            <button type="button" className="btn btn-outline-danger btn-sm py-0" onClick={() => handleDeleteScreen(s.id)}>
                              <i className="bi bi-trash"></i>
                            </button>
                          )}
                        </td>
                      </tr>
                    ))}
                    {screens.length === 0 && <tr><td colSpan="4" className="text-center text-muted">No individual screen records added yet.</td></tr>}
                  </tbody>
                </table>
              </div>
            </div>
          </div>
        </div>
      )}

      {/* Bulk Upload Modal */}
      {showBulk && (
        <div className="modal d-block" style={{ backgroundColor: 'rgba(0,0,0,0.6)' }}>
          <div className="modal-dialog">
            <form className="modal-content rounded-4" onSubmit={handleBulkUpload}>
              <div className="modal-header">
                <h5 className="modal-title fw-bold">Bulk Upload Theatres (Excel / CSV)</h5>
                <button type="button" className="btn-close" onClick={() => setShowBulk(false)}></button>
              </div>
              <div className="modal-body">
                <p className="small text-muted">Download the Excel template, fill in theatre rows, and upload `.xlsx` or `.csv`. Missing States and Cities are auto-created.</p>
                <button type="button" className="btn btn-outline-primary btn-sm mb-3" onClick={() => downloadBlob('/admin/theatres/template', 'Theatre_Bulk_Upload_Template.xlsx')}>
                  <i className="bi bi-download me-1"></i>Download Sample Template (.xlsx)
                </button>
                <input type="file" className="form-control mb-3" accept=".xlsx,.csv" required onChange={(e) => setBulkFile(e.target.files?.[0] || null)} />
                {bulkResult && (
                  <div className="alert alert-info small">
                    <div>Total Rows: <strong>{bulkResult.totalRows}</strong> | Imported: <strong>{bulkResult.importedCount}</strong> | Skipped: <strong>{bulkResult.skippedCount}</strong></div>
                    {bulkResult.errors?.length > 0 && (
                      <ul className="mb-0 mt-2">{bulkResult.errors.map((er, i) => <li key={i}>{er}</li>)}</ul>
                    )}
                  </div>
                )}
              </div>
              <div className="modal-footer">
                <button type="button" className="btn btn-outline-secondary" onClick={() => setShowBulk(false)}>Close</button>
                <button type="submit" className="btn btn-gold" disabled={bulkUploading}>{bulkUploading ? 'Uploading...' : 'Upload & Import'}</button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
}
