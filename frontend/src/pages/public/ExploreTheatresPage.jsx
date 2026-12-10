import { useEffect, useState } from 'react';
import { useSearchParams } from 'react-router-dom';
import api from '../../api/client';
import AskForRateModal from '../../components/AskForRateModal';
import CinemaShowcaseBanner from '../../components/CinemaShowcaseBanner';
import SeoHead from '../../components/SeoHead';
import TheatreCard from '../../components/TheatreCard';

export default function ExploreTheatresPage() {
  const [searchParams] = useSearchParams();

  const [states, setStates] = useState([]);
  const [cities, setCities] = useState([]);
  const [chains, setChains] = useState([]);
  const [formats, setFormats] = useState([]);

  const [stateId, setStateId] = useState(searchParams.get('stateId') || '');
  const [cityId, setCityId] = useState(searchParams.get('cityId') || '');
  const [search, setSearch] = useState('');
  const [cinemaChain, setCinemaChain] = useState('');
  const [formatId, setFormatId] = useState(searchParams.get('formatId') || '');
  const [page, setPage] = useState(1);

  const [theatresData, setTheatresData] = useState({ items: [], totalCount: 0, totalPages: 1 });
  const [loading, setLoading] = useState(true);
  const [viewMode, setViewMode] = useState('horizontal');
  const [statesLoaded, setStatesLoaded] = useState(false);

  const [selectedMap, setSelectedMap] = useState({});
  const [modalOpen, setModalOpen] = useState(false);
  const [modalTheatres, setModalTheatres] = useState([]);

  useEffect(() => {
    Promise.all([
      api.get('/public/states'),
      api.get('/public/formats')
    ]).then(([sRes, fRes]) => {
      setStates(sRes.data);
      setFormats(fRes.data);
      if (!searchParams.get('stateId') && !searchParams.get('formatId')) {
        const mh = sRes.data.find((s) => s.name.trim().toLowerCase() === 'maharashtra');
        if (mh) setStateId(String(mh.id));
      }
    }).catch(() => {})
      .finally(() => setStatesLoaded(true));
  }, []);

  useEffect(() => {
    if (!stateId) {
      setCities([]);
      return;
    }
    api.get(`/public/cities?stateId=${stateId}`)
      .then((res) => setCities(res.data))
      .catch(() => setCities([]));
  }, [stateId]);

  useEffect(() => {
    const params = new URLSearchParams();
    if (stateId) params.set('stateId', stateId);
    if (cityId) params.set('cityId', cityId);
    api.get(`/public/cinema-chains?${params.toString()}`)
      .then((res) => setChains(res.data))
      .catch(() => setChains([]));
  }, [stateId, cityId]);

  useEffect(() => {
    if (!statesLoaded) return;
    setLoading(true);
    const params = new URLSearchParams({ page: String(page), pageSize: '6' });
    if (stateId) params.set('stateId', stateId);
    if (cityId) params.set('cityId', cityId);
    if (search.trim()) params.set('search', search.trim());
    if (cinemaChain) params.set('cinemaChain', cinemaChain);
    if (formatId) params.set('formatId', formatId);

    api.get(`/public/theatres?${params.toString()}`)
      .then((res) => setTheatresData(res.data))
      .catch(() => setTheatresData({ items: [], totalCount: 0, totalPages: 1 }))
      .finally(() => setLoading(false));
  }, [statesLoaded, stateId, cityId, search, cinemaChain, formatId, page]);

  const selectedList = Object.values(selectedMap);

  const toggleTheatre = (theatre) => {
    setSelectedMap((prev) => {
      const next = { ...prev };
      if (next[theatre.id]) delete next[theatre.id];
      else next[theatre.id] = theatre;
      return next;
    });
  };

  const selectAllVisible = () => {
    setSelectedMap((prev) => {
      const next = { ...prev };
      theatresData.items.forEach((t) => { next[t.id] = t; });
      return next;
    });
  };

  const clearSelection = () => setSelectedMap({});

  const openEnquiryForSingle = (theatre) => {
    setModalTheatres([theatre]);
    setModalOpen(true);
  };

  const openEnquiryForSelected = () => {
    if (selectedList.length === 0) return;
    setModalTheatres(selectedList);
    setModalOpen(true);
  };

  const resetFilters = () => {
    setStateId('');
    setCityId('');
    setSearch('');
    setCinemaChain('');
    setFormatId('');
    setPage(1);
  };

  return (
    <>
      <SeoHead
        title="Explore Theatres"
        description="Search cinema theatres across India by state, city, cinema chain, and advertising format to request advertising rate quotations."
      />

      <section className="hero-cinema py-4">
        <div className="container py-3">
          <h1 className="fw-bold mb-1">Explore Theatres Across India</h1>
          <p className="text-light text-opacity-75 mb-0">
            Follow the guided search below to shortlist theatres and request customized advertising rates.
          </p>
        </div>
      </section>

      <section className="py-3 bg-light border-bottom">
        <div className="container">
          <div className="card search-bar-highlight text-white rounded-4 p-3">
            <div className="row g-3 align-items-end">
            <div className="col-md-6 col-lg-3">
              <label className="form-label small fw-bold d-flex align-items-center gap-2">
                <span className="step-pill">1</span> Select State
              </label>
              <select
                className="form-select"
                value={stateId}
                onChange={(e) => { setStateId(e.target.value); setCityId(''); setPage(1); }}
              >
                <option value="">All States</option>
                {states.map((s) => (
                  <option key={s.id} value={s.id}>{s.name} ({s.theatreCount})</option>
                ))}
              </select>
            </div>

            <div className="col-md-6 col-lg-3">
              <label className="form-label small fw-bold d-flex align-items-center gap-2">
                <span className="step-pill">2</span> Select City
              </label>
              <select
                className="form-select"
                value={cityId}
                disabled={!stateId}
                onChange={(e) => { setCityId(e.target.value); setPage(1); }}
              >
                <option value="">{stateId ? 'All Cities in State' : 'Select State First'}</option>
                {cities.map((c) => (
                  <option key={c.id} value={c.id}>{c.name} ({c.theatreCount})</option>
                ))}
              </select>
            </div>

            <div className="col-md-6 col-lg-3">
              <label className="form-label small fw-bold d-flex align-items-center gap-2">
                <span className="step-pill">3</span> Theatre Name / Search
              </label>
              <input
                type="text"
                className="form-control"
                placeholder="Search theatre or address..."
                value={search}
                onChange={(e) => { setSearch(e.target.value); setPage(1); }}
              />
            </div>

            <div className="col-md-6 col-lg-3">
              <label className="form-label small fw-bold">Cinema Chain (Optional)</label>
              <select
                className="form-select"
                value={cinemaChain}
                onChange={(e) => { setCinemaChain(e.target.value); setPage(1); }}
              >
                <option value="">All Cinema Chains</option>
                {chains.map((ch) => (
                  <option key={ch} value={ch}>{ch}</option>
                ))}
              </select>
            </div>

            <div className="col-md-6 col-lg-3">
              <label className="form-label small fw-bold">Ad Format</label>
              <select
                className="form-select"
                value={formatId}
                onChange={(e) => { setFormatId(e.target.value); setPage(1); }}
              >
                <option value="">All Advertising Formats</option>
                {formats.map((f) => (
                  <option key={f.id} value={f.id}>{f.name}</option>
                ))}
              </select>
            </div>

            <div className="col-md-6 col-lg-9 d-flex flex-wrap justify-content-lg-end align-items-center gap-2">
              <button type="button" className="btn btn-outline-light btn-sm" onClick={resetFilters}>
                <i className="bi bi-arrow-counterclockwise me-1"></i>Reset Filters
              </button>
              <button
                type="button"
                className="btn btn-outline-warning btn-sm"
                onClick={selectAllVisible}
                disabled={theatresData.items.length === 0}
              >
                <i className="bi bi-check2-all me-1"></i>Select All ({theatresData.items.length})
              </button>
              <button
                type="button"
                className="btn btn-outline-danger btn-sm"
                onClick={clearSelection}
                disabled={selectedList.length === 0}
              >
                <i className="bi bi-x-circle me-1"></i>Clear Selection
              </button>
              {selectedList.length > 0 && (
                <button type="button" className="btn btn-gold btn-sm px-3" onClick={openEnquiryForSelected}>
                  <i className="bi bi-megaphone-fill me-1"></i>ASK FOR RATE ({selectedList.length})
                </button>
              )}
            </div>
            </div>
          </div>
        </div>
      </section>

      <section className="py-4">
        <div className="container">
          <div className="mb-3">
            <CinemaShowcaseBanner />
          </div>
          <div className="d-flex flex-wrap justify-content-between align-items-center mb-3 gap-2">
            <div className="small text-muted">
              Showing <strong>{theatresData.items.length}</strong> of <strong>{theatresData.totalCount}</strong> active theatres
            </div>
            <div className="btn-group btn-group-sm" role="group" aria-label="View mode">
              <button
                type="button"
                className={`btn ${viewMode === 'horizontal' ? 'btn-dark' : 'btn-outline-secondary'}`}
                onClick={() => setViewMode('horizontal')}
              >
                <i className="bi bi-list-ul me-1"></i>Horizontal
              </button>
              <button
                type="button"
                className={`btn ${viewMode === 'grid' ? 'btn-dark' : 'btn-outline-secondary'}`}
                onClick={() => setViewMode('grid')}
              >
                <i className="bi bi-grid-3x3-gap me-1"></i>Cards
              </button>
            </div>
          </div>

          {loading ? (
            <div className="text-center py-5">
              <div className="spinner-border text-warning" role="status"></div>
              <p className="text-muted mt-2">Loading theatres...</p>
            </div>
          ) : theatresData.items.length === 0 ? (
            <div className="text-center py-5 bg-white rounded-4 border p-4">
              <i className="bi bi-film fs-1 text-muted"></i>
              <h5 className="mt-3 fw-bold">No Theatres Match Your Filters</h5>
              <p className="text-muted mb-3">Try clearing one or more filters to explore all available cinema screens.</p>
              <button type="button" className="btn btn-gold" onClick={resetFilters}>Show All Theatres</button>
            </div>
          ) : viewMode === 'horizontal' ? (
            <div className="d-grid gap-2">
              {theatresData.items.map((t) => (
                <TheatreCard
                  key={t.id}
                  theatre={t}
                  viewMode="horizontal"
                  isSelected={Boolean(selectedMap[t.id])}
                  onToggleSelect={toggleTheatre}
                  onAskForRate={openEnquiryForSingle}
                />
              ))}
            </div>
          ) : (
            <div className="row g-4">
              {theatresData.items.map((t) => (
                <div className="col-md-6 col-lg-4" key={t.id}>
                  <TheatreCard
                    theatre={t}
                    viewMode="grid"
                    isSelected={Boolean(selectedMap[t.id])}
                    onToggleSelect={toggleTheatre}
                    onAskForRate={openEnquiryForSingle}
                  />
                </div>
              ))}
            </div>
          )}

          {theatresData.totalPages > 1 && (
            <nav className="mt-4 d-flex justify-content-center">
              <ul className="pagination">
                <li className={`page-item ${page <= 1 ? 'disabled' : ''}`}>
                  <button className="page-link" onClick={() => setPage((p) => p - 1)}>Previous</button>
                </li>
                {Array.from({ length: theatresData.totalPages }, (_, i) => i + 1)
                  .filter((p) => p === 1 || p === theatresData.totalPages || Math.abs(p - page) <= 2)
                  .map((p, idx, arr) => (
                    <span className="d-flex" key={p}>
                      {idx > 0 && p - arr[idx - 1] > 1 && (
                        <li className="page-item disabled"><span className="page-link">...</span></li>
                      )}
                      <li className={`page-item ${page === p ? 'active' : ''}`}>
                        <button className="page-link" onClick={() => setPage(p)}>{p}</button>
                      </li>
                    </span>
                  ))}
                <li className={`page-item ${page >= theatresData.totalPages ? 'disabled' : ''}`}>
                  <button className="page-link" onClick={() => setPage((p) => p + 1)}>Next</button>
                </li>
              </ul>
            </nav>
          )}
        </div>
      </section>

      {/* Sticky Multi-Theatre Selection Bar */}
      {selectedList.length > 0 && (
        <div className="selection-sticky-bar d-flex flex-column flex-sm-row align-items-sm-center justify-content-between gap-2">
          <div>
            <div className="fw-bold text-warning">
              <i className="bi bi-check2-square me-2"></i>
              {selectedList.length} Theatre{selectedList.length > 1 ? 's' : ''} Selected
            </div>
            <div className="small text-light text-opacity-75 text-truncate" style={{ maxWidth: 420 }}>
              {selectedList.map((t) => t.name).join(', ')}
            </div>
          </div>
          <div className="d-flex gap-2">
            <button type="button" className="btn btn-outline-light btn-sm" onClick={clearSelection}>Clear</button>
            <button type="button" className="btn btn-gold btn-sm px-3" onClick={openEnquiryForSelected}>
              ASK FOR RATE ({selectedList.length})
            </button>
          </div>
        </div>
      )}

      <AskForRateModal
        show={modalOpen}
        onClose={() => setModalOpen(false)}
        initialTheatres={modalTheatres}
        onSuccessClear={clearSelection}
      />
    </>
  );
}
