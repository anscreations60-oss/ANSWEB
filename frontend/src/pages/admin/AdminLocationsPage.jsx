import { useEffect, useState } from 'react';
import api from '../../api/client';
import { useAuth } from '../../context/AuthContext';

export default function AdminLocationsPage() {
  const { isAdmin } = useAuth();
  const [states, setStates] = useState([]);
  const [cities, setCities] = useState([]);
  const [selectedStateFilter, setSelectedStateFilter] = useState('');

  const [stateForm, setStateForm] = useState({ id: null, name: '', code: '', isActive: true });
  const [cityForm, setCityForm] = useState({ id: null, stateId: '', name: '', isActive: true });
  const [msg, setMsg] = useState('');

  const loadAll = () => {
    api.get('/admin/states').then((res) => setStates(res.data));
    const cUrl = selectedStateFilter ? `/admin/cities?stateId=${selectedStateFilter}` : '/admin/cities';
    api.get(cUrl).then((res) => setCities(res.data));
  };

  useEffect(() => { loadAll(); }, [selectedStateFilter]);

  const saveState = async (e) => {
    e.preventDefault();
    setMsg('');
    try {
      if (stateForm.id) {
        await api.put(`/admin/states/${stateForm.id}`, stateForm);
      } else {
        await api.post('/admin/states', stateForm);
      }
      setStateForm({ id: null, name: '', code: '', isActive: true });
      loadAll();
    } catch (err) {
      setMsg(err.response?.data?.message || 'State save failed.');
    }
  };

  const deleteState = async (id) => {
    if (!window.confirm('Delete this state?')) return;
    try {
      await api.delete(`/admin/states/${id}`);
      loadAll();
    } catch (err) {
      setMsg(err.response?.data?.message || 'Cannot delete state.');
    }
  };

  const saveCity = async (e) => {
    e.preventDefault();
    setMsg('');
    try {
      const payload = { ...cityForm, stateId: Number(cityForm.stateId) };
      if (cityForm.id) {
        await api.put(`/admin/cities/${cityForm.id}`, payload);
      } else {
        await api.post('/admin/cities', payload);
      }
      setCityForm({ id: null, stateId: '', name: '', isActive: true });
      loadAll();
    } catch (err) {
      setMsg(err.response?.data?.message || 'City save failed.');
    }
  };

  const deleteCity = async (id) => {
    if (!window.confirm('Delete this city?')) return;
    try {
      await api.delete(`/admin/cities/${id}`);
      loadAll();
    } catch (err) {
      setMsg(err.response?.data?.message || 'Cannot delete city.');
    }
  };

  return (
    <div>
      <h3 className="fw-bold mb-4">State &amp; City Management</h3>
      {msg && <div className="alert alert-warning py-2">{msg}</div>}

      <div className="row g-4">
        {/* States */}
        <div className="col-lg-5">
          <div className="card border-0 shadow-sm rounded-4 p-4 h-100">
            <h5 className="fw-bold mb-3">States</h5>
            {isAdmin && (
              <form className="row g-2 mb-3" onSubmit={saveState}>
                <div className="col-6">
                  <input type="text" className="form-control form-control-sm" required placeholder="State Name" value={stateForm.name} onChange={(e) => setStateForm({ ...stateForm, name: e.target.value })} />
                </div>
                <div className="col-3">
                  <input type="text" className="form-control form-control-sm" placeholder="Code (MH)" value={stateForm.code} onChange={(e) => setStateForm({ ...stateForm, code: e.target.value })} />
                </div>
                <div className="col-3 d-grid">
                  <button type="submit" className="btn btn-gold btn-sm">{stateForm.id ? 'Update' : 'Add'}</button>
                </div>
              </form>
            )}

            <div className="table-responsive">
              <table className="table table-sm align-middle small">
                <thead className="table-light">
                  <tr><th>State</th><th>Cities</th><th>Theatres</th><th></th></tr>
                </thead>
                <tbody>
                  {states.map((s) => (
                    <tr key={s.id}>
                      <td className="fw-semibold">{s.name} {s.code && <span className="text-muted">({s.code})</span>}</td>
                      <td>{s.cityCount}</td>
                      <td>{s.theatreCount}</td>
                      <td className="text-end">
                        {isAdmin && (
                          <div className="btn-group btn-group-sm">
                            <button type="button" className="btn btn-outline-primary py-0" onClick={() => setStateForm({ id: s.id, name: s.name, code: s.code || '', isActive: s.isActive })}><i className="bi bi-pencil"></i></button>
                            <button type="button" className="btn btn-outline-danger py-0" onClick={() => deleteState(s.id)}><i className="bi bi-trash"></i></button>
                          </div>
                        )}
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>
        </div>

        {/* Cities */}
        <div className="col-lg-7">
          <div className="card border-0 shadow-sm rounded-4 p-4 h-100">
            <div className="d-flex justify-content-between align-items-center mb-3">
              <h5 className="fw-bold mb-0">Cities (State-Mapped)</h5>
              <select className="form-select form-select-sm w-auto" value={selectedStateFilter} onChange={(e) => setSelectedStateFilter(e.target.value)}>
                <option value="">All States</option>
                {states.map((s) => <option key={s.id} value={s.id}>{s.name}</option>)}
              </select>
            </div>

            {isAdmin && (
              <form className="row g-2 mb-3" onSubmit={saveCity}>
                <div className="col-5">
                  <select className="form-select form-select-sm" required value={cityForm.stateId} onChange={(e) => setCityForm({ ...cityForm, stateId: e.target.value })}>
                    <option value="">Select State *</option>
                    {states.map((s) => <option key={s.id} value={s.id}>{s.name}</option>)}
                  </select>
                </div>
                <div className="col-4">
                  <input type="text" className="form-control form-control-sm" required placeholder="City Name *" value={cityForm.name} onChange={(e) => setCityForm({ ...cityForm, name: e.target.value })} />
                </div>
                <div className="col-3 d-grid">
                  <button type="submit" className="btn btn-gold btn-sm">{cityForm.id ? 'Update' : 'Add City'}</button>
                </div>
              </form>
            )}

            <div className="table-responsive">
              <table className="table table-sm align-middle small">
                <thead className="table-light">
                  <tr><th>City</th><th>State</th><th>Theatres</th><th></th></tr>
                </thead>
                <tbody>
                  {cities.map((c) => (
                    <tr key={c.id}>
                      <td className="fw-semibold">{c.name}</td>
                      <td>{c.stateName}</td>
                      <td>{c.theatreCount}</td>
                      <td className="text-end">
                        {isAdmin && (
                          <div className="btn-group btn-group-sm">
                            <button type="button" className="btn btn-outline-primary py-0" onClick={() => setCityForm({ id: c.id, stateId: String(c.stateId), name: c.name, isActive: c.isActive })}><i className="bi bi-pencil"></i></button>
                            <button type="button" className="btn btn-outline-danger py-0" onClick={() => deleteCity(c.id)}><i className="bi bi-trash"></i></button>
                          </div>
                        )}
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
}
