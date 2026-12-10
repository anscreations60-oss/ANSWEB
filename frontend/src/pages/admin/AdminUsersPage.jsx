import { useEffect, useState } from 'react';
import api from '../../api/client';
import { useAuth } from '../../context/AuthContext';

export default function AdminUsersPage() {
  const { isSuperAdmin } = useAuth();
  const [staff, setStaff] = useState([]);
  const [admins, setAdmins] = useState([]);
  const [staffForm, setStaffForm] = useState({ fullName: '', email: '', mobileNumber: '', designation: '', password: '' });
  const [adminForm, setAdminForm] = useState({ username: '', fullName: '', email: '', password: '', role: 'Admin' });
  const [msg, setMsg] = useState('');

  const load = () => {
    api.get('/admin/staff').then((res) => setStaff(res.data));
    api.get('/admin/admins').then((res) => setAdmins(res.data));
  };

  useEffect(() => { load(); }, []);

  const addStaff = async (e) => {
    e.preventDefault();
    setMsg('');
    try {
      await api.post('/admin/staff', staffForm);
      setStaffForm({ fullName: '', email: '', mobileNumber: '', designation: '', password: '' });
      load();
    } catch (err) {
      setMsg(err.response?.data?.message || 'Failed to add staff.');
    }
  };

  const toggleStaff = async (st) => {
    await api.put(`/admin/staff/${st.id}`, {
      fullName: st.fullName,
      mobileNumber: st.mobileNumber,
      designation: st.designation,
      isActive: !st.isActive
    });
    load();
  };

  const addAdmin = async (e) => {
    e.preventDefault();
    setMsg('');
    try {
      await api.post('/admin/admins', adminForm);
      setAdminForm({ username: '', fullName: '', email: '', password: '', role: 'Admin' });
      load();
    } catch (err) {
      setMsg(err.response?.data?.message || 'Failed to add admin.');
    }
  };

  return (
    <div>
      <h3 className="fw-bold mb-4">Staff &amp; Admin Users</h3>
      {msg && <div className="alert alert-warning py-2">{msg}</div>}

      <div className="row g-4">
        <div className="col-lg-7">
          <div className="card border-0 shadow-sm rounded-4 p-4 h-100">
            <h5 className="fw-bold mb-3">Staff Team (Enquiry Handlers)</h5>
            <form className="row g-2 mb-3" onSubmit={addStaff}>
              <div className="col-md-4"><input type="text" className="form-control form-control-sm" required placeholder="Full Name" value={staffForm.fullName} onChange={(e) => setStaffForm({ ...staffForm, fullName: e.target.value })} /></div>
              <div className="col-md-4"><input type="email" className="form-control form-control-sm" required placeholder="Email" value={staffForm.email} onChange={(e) => setStaffForm({ ...staffForm, email: e.target.value })} /></div>
              <div className="col-md-4"><input type="text" className="form-control form-control-sm" placeholder="Mobile" value={staffForm.mobileNumber} onChange={(e) => setStaffForm({ ...staffForm, mobileNumber: e.target.value })} /></div>
              <div className="col-md-5"><input type="text" className="form-control form-control-sm" placeholder="Designation" value={staffForm.designation} onChange={(e) => setStaffForm({ ...staffForm, designation: e.target.value })} /></div>
              <div className="col-md-4"><input type="password" className="form-control form-control-sm" required minLength="6" placeholder="Password (min 6)" value={staffForm.password} onChange={(e) => setStaffForm({ ...staffForm, password: e.target.value })} /></div>
              <div className="col-md-3 d-grid"><button type="submit" className="btn btn-gold btn-sm">Add Staff</button></div>
            </form>

            <table className="table table-sm align-middle small">
              <thead className="table-light"><tr><th>Name</th><th>Email</th><th>Designation</th><th>Status</th><th></th></tr></thead>
              <tbody>
                {staff.map((st) => (
                  <tr key={st.id}>
                    <td className="fw-semibold">{st.fullName}</td>
                    <td>{st.email}</td>
                    <td>{st.designation || '-'}</td>
                    <td><span className={`badge ${st.isActive ? 'bg-success' : 'bg-secondary'}`}>{st.isActive ? 'Active' : 'Inactive'}</span></td>
                    <td className="text-end">
                      <button type="button" className="btn btn-outline-dark btn-sm py-0" onClick={() => toggleStaff(st)}>
                        {st.isActive ? 'Deactivate' : 'Activate'}
                      </button>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>

        <div className="col-lg-5">
          <div className="card border-0 shadow-sm rounded-4 p-4 h-100">
            <h5 className="fw-bold mb-3">Admin Users</h5>
            {isSuperAdmin && (
              <form className="row g-2 mb-3" onSubmit={addAdmin}>
                <div className="col-6"><input type="text" className="form-control form-control-sm" required placeholder="Username" value={adminForm.username} onChange={(e) => setAdminForm({ ...adminForm, username: e.target.value })} /></div>
                <div className="col-6"><input type="text" className="form-control form-control-sm" required placeholder="Full Name" value={adminForm.fullName} onChange={(e) => setAdminForm({ ...adminForm, fullName: e.target.value })} /></div>
                <div className="col-6"><input type="email" className="form-control form-control-sm" required placeholder="Email" value={adminForm.email} onChange={(e) => setAdminForm({ ...adminForm, email: e.target.value })} /></div>
                <div className="col-6"><input type="password" className="form-control form-control-sm" required minLength="6" placeholder="Password" value={adminForm.password} onChange={(e) => setAdminForm({ ...adminForm, password: e.target.value })} /></div>
                <div className="col-12 d-grid"><button type="submit" className="btn btn-dark btn-sm">Add Admin</button></div>
              </form>
            )}
            <table className="table table-sm align-middle small">
              <thead className="table-light"><tr><th>Username</th><th>Email</th><th>Role</th></tr></thead>
              <tbody>
                {admins.map((a) => (
                  <tr key={a.id}>
                    <td className="fw-semibold">{a.username}</td>
                    <td>{a.email}</td>
                    <td><span className="badge bg-warning text-dark">{a.role}</span></td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>
      </div>
    </div>
  );
}
