import { useEffect, useState } from 'react';
import api from '../../api/client';
import { useSiteSettings } from '../../context/SiteSettingsContext';

export default function AdminSettingsPage() {
  const { refreshSiteSettings } = useSiteSettings();

  const [siteForm, setSiteForm] = useState({
    companyName: '',
    officeTitle: '',
    addressLine: '',
    shortAddress: '',
    phone: '',
    alternatePhone: '',
    contactEmail: '',
    contactPointName: '',
    businessHours: ''
  });
  const [siteMsg, setSiteMsg] = useState('');

  const [form, setForm] = useState({
    smtpHost: '', smtpPort: 587, enableSsl: true, senderName: '', senderEmail: '',
    username: '', password: '', adminNotificationEmail: '', sendCustomerAcknowledgement: true, hasPassword: false
  });
  const [testEmail, setTestEmail] = useState('');
  const [msg, setMsg] = useState('');
  const [backupMsg, setBackupMsg] = useState('');
  const [backingUp, setBackingUp] = useState(false);

  useEffect(() => {
    api.get('/admin/site-settings').then((res) => {
      setSiteForm((prev) => ({ ...prev, ...res.data }));
    }).catch(() => {});

    api.get('/admin/email-settings').then((res) => {
      setForm((prev) => ({ ...prev, ...res.data, password: '' }));
    }).catch(() => {});
  }, []);

  const saveSite = async (e) => {
    e.preventDefault();
    setSiteMsg('');
    const res = await api.put('/admin/site-settings', siteForm);
    setSiteForm((prev) => ({ ...prev, ...res.data }));
    refreshSiteSettings();
    setSiteMsg('Website address and contact point updated successfully.');
  };

  const saveSmtp = async (e) => {
    e.preventDefault();
    setMsg('');
    const res = await api.put('/admin/email-settings', {
      ...form,
      smtpPort: Number(form.smtpPort),
      password: form.password || null
    });
    setForm((prev) => ({ ...prev, ...res.data, password: '' }));
    setMsg('SMTP settings saved securely.');
  };

  const sendTest = async (e) => {
    e.preventDefault();
    setMsg('');
    try {
      const res = await api.post('/admin/email-settings/test', { recipientEmail: testEmail });
      setMsg(res.data.message);
    } catch (err) {
      setMsg(err.response?.data?.message || 'Test email failed.');
    }
  };

  const runBackup = async () => {
    setBackingUp(true);
    setBackupMsg('');
    try {
      const res = await api.post('/admin/system/backup');
      setBackupMsg(`${res.data.message} (${res.data.backupPath})`);
    } catch (err) {
      setBackupMsg(err.response?.data?.message || 'Database backup failed.');
    } finally {
      setBackingUp(false);
    }
  };

  return (
    <div>
      <h3 className="fw-bold mb-4">Website Address, Contact Point, SMTP &amp; Backup</h3>

      {/* Website Address & Contact Point Card */}
      <form className="card border-0 shadow-sm rounded-4 p-4 mb-4" onSubmit={saveSite}>
        <div className="d-flex justify-content-between align-items-center mb-3">
          <h5 className="fw-bold mb-0">
            <i className="bi bi-geo-alt-fill text-warning me-2"></i>
            Website Address &amp; Contact Point
          </h5>
          <span className="small text-muted">Shown on Homepage, Footer, and Contact Us page</span>
        </div>
        {siteMsg && <div className="alert alert-success py-2 small">{siteMsg}</div>}
        <div className="row g-3">
          <div className="col-md-4">
            <label className="form-label small fw-semibold">Company / Brand Name *</label>
            <input type="text" className="form-control" required value={siteForm.companyName} onChange={(e) => setSiteForm({ ...siteForm, companyName: e.target.value })} />
          </div>
          <div className="col-md-4">
            <label className="form-label small fw-semibold">Contact Point / Desk Title</label>
            <input type="text" className="form-control" placeholder="e.g. Sales & Agency Desk / Rahul Sharma" value={siteForm.contactPointName || ''} onChange={(e) => setSiteForm({ ...siteForm, contactPointName: e.target.value })} />
          </div>
          <div className="col-md-4">
            <label className="form-label small fw-semibold">Office Title *</label>
            <input type="text" className="form-control" required placeholder="e.g. Head Office" value={siteForm.officeTitle} onChange={(e) => setSiteForm({ ...siteForm, officeTitle: e.target.value })} />
          </div>
          <div className="col-md-7">
            <label className="form-label small fw-semibold">Full Office Address (Contact Us Page) *</label>
            <input type="text" className="form-control" required value={siteForm.addressLine} onChange={(e) => setSiteForm({ ...siteForm, addressLine: e.target.value })} />
          </div>
          <div className="col-md-5">
            <label className="form-label small fw-semibold">Short Address (Footer) *</label>
            <input type="text" className="form-control" required value={siteForm.shortAddress} onChange={(e) => setSiteForm({ ...siteForm, shortAddress: e.target.value })} />
          </div>
          <div className="col-md-3">
            <label className="form-label small fw-semibold">Primary Phone / Mobile *</label>
            <input type="text" className="form-control" required value={siteForm.phone} onChange={(e) => setSiteForm({ ...siteForm, phone: e.target.value })} />
          </div>
          <div className="col-md-3">
            <label className="form-label small fw-semibold">Alternate / Toll-Free Phone</label>
            <input type="text" className="form-control" value={siteForm.alternatePhone || ''} onChange={(e) => setSiteForm({ ...siteForm, alternatePhone: e.target.value })} />
          </div>
          <div className="col-md-3">
            <label className="form-label small fw-semibold">Contact Email *</label>
            <input type="email" className="form-control" required value={siteForm.contactEmail} onChange={(e) => setSiteForm({ ...siteForm, contactEmail: e.target.value })} />
          </div>
          <div className="col-md-3">
            <label className="form-label small fw-semibold">Business Hours</label>
            <input type="text" className="form-control" value={siteForm.businessHours || ''} onChange={(e) => setSiteForm({ ...siteForm, businessHours: e.target.value })} />
          </div>
        </div>
        <div className="mt-3">
          <button type="submit" className="btn btn-gold px-4">
            <i className="bi bi-check-circle-fill me-1"></i>Save Address &amp; Contact Info
          </button>
        </div>
      </form>

      {msg && <div className="alert alert-info py-2">{msg}</div>}

      <div className="row g-4">
        <div className="col-lg-8">
          <form className="card border-0 shadow-sm rounded-4 p-4" onSubmit={saveSmtp}>
            <h5 className="fw-bold mb-3">SMTP Notification Configuration</h5>
            <div className="row g-3">
              <div className="col-md-6">
                <label className="form-label small fw-semibold">SMTP Host *</label>
                <input type="text" className="form-control" required value={form.smtpHost} onChange={(e) => setForm({ ...form, smtpHost: e.target.value })} />
              </div>
              <div className="col-md-3">
                <label className="form-label small fw-semibold">SMTP Port *</label>
                <input type="number" className="form-control" required value={form.smtpPort} onChange={(e) => setForm({ ...form, smtpPort: e.target.value })} />
              </div>
              <div className="col-md-3 d-flex align-items-end">
                <div className="form-check form-switch mb-2">
                  <input type="checkbox" className="form-check-input" id="sslSwitch" checked={form.enableSsl} onChange={(e) => setForm({ ...form, enableSsl: e.target.checked })} />
                  <label className="form-check-label small fw-semibold" htmlFor="sslSwitch">Enable SSL/TLS</label>
                </div>
              </div>
              <div className="col-md-6">
                <label className="form-label small fw-semibold">Sender Name *</label>
                <input type="text" className="form-control" required value={form.senderName} onChange={(e) => setForm({ ...form, senderName: e.target.value })} />
              </div>
              <div className="col-md-6">
                <label className="form-label small fw-semibold">Sender Email *</label>
                <input type="email" className="form-control" required value={form.senderEmail} onChange={(e) => setForm({ ...form, senderEmail: e.target.value })} />
              </div>
              <div className="col-md-6">
                <label className="form-label small fw-semibold">SMTP Username</label>
                <input type="text" className="form-control" value={form.username} onChange={(e) => setForm({ ...form, username: e.target.value })} />
              </div>
              <div className="col-md-6">
                <label className="form-label small fw-semibold">SMTP Password {form.hasPassword && <span className="text-success small">(Encrypted &amp; Saved)</span>}</label>
                <input type="password" className="form-control" placeholder="Leave blank to keep existing" value={form.password} onChange={(e) => setForm({ ...form, password: e.target.value })} />
              </div>
              <div className="col-md-6">
                <label className="form-label small fw-semibold">Admin Notification Email *</label>
                <input type="email" className="form-control" required value={form.adminNotificationEmail} onChange={(e) => setForm({ ...form, adminNotificationEmail: e.target.value })} />
              </div>
              <div className="col-md-6 d-flex align-items-end">
                <div className="form-check form-switch mb-2">
                  <input type="checkbox" className="form-check-input" id="ackSwitch" checked={form.sendCustomerAcknowledgement} onChange={(e) => setForm({ ...form, sendCustomerAcknowledgement: e.target.checked })} />
                  <label className="form-check-label small fw-semibold" htmlFor="ackSwitch">Auto-send Customer Acknowledgement</label>
                </div>
              </div>
            </div>
            <div className="mt-4">
              <button type="submit" className="btn btn-gold px-4">Save SMTP Settings</button>
            </div>
          </form>
        </div>

        <div className="col-lg-4 d-grid gap-4 align-content-start">
          <form className="card border-0 shadow-sm rounded-4 p-4" onSubmit={sendTest}>
            <h6 className="fw-bold mb-2">Send Test Email</h6>
            <p className="small text-muted">Verify your saved SMTP configuration.</p>
            <input type="email" className="form-control form-control-sm mb-2" required placeholder="recipient@example.com" value={testEmail} onChange={(e) => setTestEmail(e.target.value)} />
            <button type="submit" className="btn btn-dark btn-sm">Send Test Email</button>
          </form>

          <div className="card border-0 shadow-sm rounded-4 p-4">
            <h6 className="fw-bold mb-2">SQL Server Database Backup</h6>
            <p className="small text-muted">Create an on-demand full `.bak` backup of the SQL Server database.</p>
            {backupMsg && <div className="alert alert-success py-2 small">{backupMsg}</div>}
            <button type="button" className="btn btn-outline-primary btn-sm" onClick={runBackup} disabled={backingUp}>
              <i className="bi bi-database-fill-down me-1"></i>
              {backingUp ? 'Creating Backup...' : 'Create SQL Backup Now'}
            </button>
          </div>
        </div>
      </div>
    </div>
  );
}
