import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import api from '../../api/client';
import SeoHead from '../../components/SeoHead';

export default function FormatsPage() {
  const [formats, setFormats] = useState([]);
  const [loading, setLoading] = useState(true);
  const [previewItem, setPreviewItem] = useState(null);

  useEffect(() => {
    api.get('/public/formats')
      .then((res) => setFormats(res.data))
      .catch(() => setFormats([]))
      .finally(() => setLoading(false));
  }, []);

  return (
    <>
      <SeoHead
        title="Services & Advertising Formats"
        description="Explore our cinema services with sample previews: Advertising in Theatres Screen, Stairs, Walls, Tubs, Video Shoot, Censor Certificate, and Designing."
      />
      <section className="hero-cinema py-4">
        <div className="container py-2">
          <span className="badge bg-warning text-dark mb-2">Our Services</span>
          <h1 className="h2 fw-bold">Services &amp; Advertising Formats</h1>
          <p className="small text-light text-opacity-75 mb-0 col-lg-8">
            Complete theatre advertising solutions with visual samples: Advertising in Theatres Screen, Stairs, Walls, Tubs, Video Shoot, Censor Certificate, and Designing.
          </p>
        </div>
      </section>

      <section className="py-5">
        <div className="container">
          {loading ? (
            <div className="text-center py-5"><div className="spinner-border text-warning"></div></div>
          ) : (
            <div className="row g-4">
              {formats.map((f) => (
                <div className="col-md-6 col-lg-4" key={f.id}>
                  <div className="card border-0 shadow-sm rounded-4 h-100 overflow-hidden d-flex flex-column">
                    {f.sampleImageUrl ? (
                      <div
                        className="position-relative bg-dark"
                        style={{ height: 195, cursor: 'pointer' }}
                        onClick={() => setPreviewItem(f)}
                        title="Click to enlarge sample"
                      >
                        <img
                          src={f.sampleImageUrl}
                          alt={`${f.name} sample`}
                          className="w-100 h-100 object-fit-cover"
                        />
                        <span className="badge bg-dark bg-opacity-75 text-warning position-absolute bottom-0 end-0 m-2 small">
                          <i className="bi bi-zoom-in me-1"></i>Sample Preview
                        </span>
                      </div>
                    ) : (
                      <div className="bg-dark text-warning d-flex align-items-center justify-content-center" style={{ height: 140 }}>
                        <i className={`bi ${f.iconName || 'bi-film'} fs-1`}></i>
                      </div>
                    )}

                    <div className="p-4 d-flex flex-column flex-grow-1">
                      <div className="d-flex align-items-center gap-2 mb-2">
                        <i className={`bi ${f.iconName || 'bi-film'} text-warning fs-5`}></i>
                        <h5 className="fw-bold mb-0">{f.name}</h5>
                      </div>
                      <p className="text-muted small mb-3 flex-grow-1">{f.description}</p>
                      <div className="d-flex align-items-center justify-content-between gap-2 pt-2 border-top">
                        <span className="badge bg-light text-dark border">{f.theatreCount} Theatres</span>
                        <Link to={`/theatres?formatId=${f.id}`} className="btn btn-gold btn-sm">
                          Explore &amp; Book
                        </Link>
                      </div>
                    </div>
                  </div>
                </div>
              ))}
            </div>
          )}
        </div>
      </section>

      {previewItem && (
        <div className="modal d-block" style={{ backgroundColor: 'rgba(0,0,0,0.78)', zIndex: 1065 }} onClick={() => setPreviewItem(null)}>
          <div className="modal-dialog modal-lg modal-dialog-centered" onClick={(e) => e.stopPropagation()}>
            <div className="modal-content rounded-4 overflow-hidden border-0">
              <div className="modal-header bg-dark text-white py-2 px-3">
                <h6 className="modal-title fw-bold mb-0">{previewItem.name} &mdash; Sample Preview</h6>
                <button type="button" className="btn-close btn-close-white btn-sm" onClick={() => setPreviewItem(null)}></button>
              </div>
              <div className="modal-body p-0 bg-dark text-center">
                <img src={previewItem.sampleImageUrl} alt={previewItem.name} className="img-fluid w-100" />
              </div>
            </div>
          </div>
        </div>
      )}
    </>
  );
}
