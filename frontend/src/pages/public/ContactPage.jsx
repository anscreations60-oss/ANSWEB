import { Link } from 'react-router-dom';
import SeoHead from '../../components/SeoHead';
import { useSiteSettings } from '../../context/SiteSettingsContext';

export default function ContactPage() {
  const { siteSettings } = useSiteSettings();

  return (
    <>
      <SeoHead
        title="Contact Us"
        description="Contact CineReach Media for pan-India theatre advertising bookings, rate enquiries, and multiplex campaign planning."
      />
      <section className="hero-cinema py-5">
        <div className="container py-3">
          <h1 className="display-5 fw-bold">Contact Our Media Planning Desk</h1>
          <p className="lead text-light text-opacity-75 mb-0">
            Have a multi-state cinema campaign in mind? Connect with our corporate sales team or submit a theatre-specific rate enquiry.
          </p>
        </div>
      </section>

      <section className="py-5">
        <div className="container">
          <div className="row g-4">
            <div className="col-md-4">
              <div className="card border-0 shadow-sm rounded-4 p-4 h-100">
                <i className="bi bi-geo-alt-fill text-warning fs-2 mb-3"></i>
                <h5 className="fw-bold">{siteSettings.officeTitle || 'Head Office'}</h5>
                <p className="text-muted mb-0" style={{ whiteSpace: 'pre-line' }}>
                  <strong>{siteSettings.companyName}</strong>{'\n'}
                  {siteSettings.addressLine}
                </p>
              </div>
            </div>
            <div className="col-md-4">
              <div className="card border-0 shadow-sm rounded-4 p-4 h-100">
                <i className="bi bi-telephone-fill text-warning fs-2 mb-3"></i>
                <h5 className="fw-bold">{siteSettings.contactPointName || 'Sales & Agency Desk'}</h5>
                <p className="text-muted mb-1">Phone: <strong>{siteSettings.phone}</strong></p>
                {siteSettings.alternatePhone && (
                  <p className="text-muted mb-1">Alternate / Toll Free: <strong>{siteSettings.alternatePhone}</strong></p>
                )}
                {siteSettings.businessHours && (
                  <p className="text-muted mb-0 small">{siteSettings.businessHours}</p>
                )}
              </div>
            </div>
            <div className="col-md-4">
              <div className="card border-0 shadow-sm rounded-4 p-4 h-100">
                <i className="bi bi-envelope-fill text-warning fs-2 mb-3"></i>
                <h5 className="fw-bold">Email &amp; Rate Enquiries</h5>
                <p className="text-muted mb-3">{siteSettings.contactEmail}</p>
                <Link to="/theatres" className="btn btn-gold mt-auto">
                  Select Theatres &amp; Ask For Rate
                </Link>
              </div>
            </div>
          </div>
        </div>
      </section>
    </>
  );
}
