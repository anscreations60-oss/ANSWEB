import { useEffect, useState } from 'react';
import { Link, useLocation } from 'react-router-dom';
import api from '../../api/client';
import AskForRateModal from '../../components/AskForRateModal';
import CinemaShowcaseBanner from '../../components/CinemaShowcaseBanner';
import SeoHead from '../../components/SeoHead';
import TheatreCard from '../../components/TheatreCard';
import { useSiteSettings } from '../../context/SiteSettingsContext';

export default function HomePage() {
  const { siteSettings } = useSiteSettings();
  const location = useLocation();
  const [stats, setStats] = useState({ totalTheatres: 0, totalCities: 0, totalStates: 0, totalFormats: 0, totalScreens: 0 });
  const [formats, setFormats] = useState([]);
  const [moviePosters, setMoviePosters] = useState([]);
  const [states, setStates] = useState([]);
  const [cities, setCities] = useState([]);
  const [chains, setChains] = useState([]);

  // Interactive Search & Requirement filters right on the default customer page
  const [stateId, setStateId] = useState('');
  const [cityId, setCityId] = useState('');
  const [search, setSearch] = useState('');
  const [cinemaChain, setCinemaChain] = useState('');
  const [formatId, setFormatId] = useState('');
  const [page, setPage] = useState(1);

  const [theatresData, setTheatresData] = useState({ items: [], totalCount: 0, totalPages: 1 });
  const [loadingTheatres, setLoadingTheatres] = useState(true);
  const [loadingMore, setLoadingMore] = useState(false);
  const [viewMode, setViewMode] = useState('horizontal');
  const [statesLoaded, setStatesLoaded] = useState(false);

  const [selectedMap, setSelectedMap] = useState({});
  const [modalOpen, setModalOpen] = useState(false);
  const [modalTheatres, setModalTheatres] = useState([]);
  const [modalInitialMessage, setModalInitialMessage] = useState('');
  const [pendingMovieBanner, setPendingMovieBanner] = useState('');
  const [previewPoster, setPreviewPoster] = useState(null);

  useEffect(() => {
    if (location.hash === '#search-theatres') {
      setTimeout(() => {
        document.getElementById('search-theatres')?.scrollIntoView({ behavior: 'smooth' });
      }, 150);
    }
  }, [location.hash]);

  useEffect(() => {
    Promise.all([
      api.get('/public/stats'),
      api.get('/public/formats'),
      api.get('/public/states'),
      api.get('/public/movie-posters').catch(() => ({ data: [] }))
    ]).then(([stRes, fRes, sRes, pRes]) => {
      setStats(stRes.data);
      setFormats(fRes.data);
      setStates(sRes.data);
      setMoviePosters(pRes.data || []);
      const mh = sRes.data.find((s) => s.name.trim().toLowerCase() === 'maharashtra');
      if (mh) setStateId(String(mh.id));
    }).catch(() => {})
      .finally(() => setStatesLoaded(true));
  }, []);

  useEffect(() => {
    if (!stateId) {
      setCities([]);
      setCityId('');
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
    const isInitialPage = page === 1;
    if (isInitialPage) setLoadingTheatres(true);
    else setLoadingMore(true);

    const params = new URLSearchParams({ page: String(page), pageSize: '6' });
    if (stateId) params.set('stateId', stateId);
    if (cityId) params.set('cityId', cityId);
    if (search.trim()) params.set('search', search.trim());
    if (cinemaChain) params.set('cinemaChain', cinemaChain);
    if (formatId) params.set('formatId', formatId);

    api.get(`/public/theatres?${params.toString()}`)
      .then((res) => {
        if (isInitialPage) {
          setTheatresData(res.data);
        } else {
          setTheatresData((prev) => ({
            ...res.data,
            items: [...prev.items, ...res.data.items]
          }));
        }
      })
      .catch(() => {
        if (isInitialPage) setTheatresData({ items: [], totalCount: 0, totalPages: 1 });
      })
      .finally(() => {
        setLoadingTheatres(false);
        setLoadingMore(false);
      });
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

  const formatReleaseDate = (iso) => {
    if (!iso) return '';
    return new Date(iso).toLocaleDateString('en-IN', { day: '2-digit', month: 'short', year: 'numeric' });
  };

  const openEnquiryForSingle = (theatre) => {
    setModalTheatres([theatre]);
    setModalInitialMessage(pendingMovieBanner || '');
    setModalOpen(true);
  };

  const openEnquiryForSelected = () => {
    if (selectedList.length === 0) return;
    setModalTheatres(selectedList);
    setModalInitialMessage(pendingMovieBanner || '');
    setModalOpen(true);
  };

  const openEnquiryForPoster = (poster) => {
    const note = `Interested in On-Screen Cinema Advertising during "${poster.title}" (Release Date: ${formatReleaseDate(poster.releaseDate)}).`;
    setPreviewPoster(null);
    if (selectedList.length > 0) {
      setModalTheatres(selectedList);
      setModalInitialMessage(note);
      setModalOpen(true);
    } else {
      setPendingMovieBanner(note);
      scrollToSearch();
    }
  };

  const resetFilters = () => {
    setStateId('');
    setCityId('');
    setSearch('');
    setCinemaChain('');
    setFormatId('');
    setPage(1);
  };

  const scrollToSearch = () => {
    document.getElementById('search-theatres')?.scrollIntoView({ behavior: 'smooth' });
  };

  const reasons = [
    {
      icon: 'bi-eye-fill',
      title: '100% Captive Audience',
      desc: 'Zero ad-skipping or second-screen distraction inside darkened auditoriums with full-attention viewership.'
    },
    {
      icon: 'bi-volume-up-fill',
      title: 'Larger-Than-Life Impact',
      desc: '4K projection and Dolby surround sound create unmatched brand recall compared to mobile or print media.'
    },
    {
      icon: 'bi-geo-alt-fill',
      title: 'Hyper-Local to Pan-India Targeting',
      desc: 'Pick a single neighbourhood multiplex or run synchronized campaigns across multiple states and cities.'
    },
    {
      icon: 'bi-people-fill',
      title: 'High-Spending Urban Demographic',
      desc: 'Reach young professionals, families, and decision-makers at premium malls and cinema hubs.'
    },
    {
      icon: 'bi-layers-fill',
      title: 'End-to-End Services',
      desc: 'From Video Shoot, Designing, and CBFC Censor Certificate to Screen, Stairs, Walls, and Tubs branding.'
    },
    {
      icon: 'bi-lightning-charge-fill',
      title: 'Fast Rate Quotes & Execution',
      desc: 'Shortlist theatres online in minutes and receive customized media plans directly from our desk.'
    }
  ];

  return (
    <>
      <SeoHead
        title="Advertise on the Big Screen"
        description="Search theatres across India by state and city, explore cinema advertising services, and submit your advertising requirement online."
      />

      {/* Compact Hero: Row 1 = Left Title/CTA + Right Cinema Screen & Audience, Row 2 = 4 Stat Tabs */}
      <section className="hero-cinema py-3">
        <div className="container">
          <div className="row align-items-center g-3">
            <div className="col-lg-6">
              <h1 className="h2 fw-bold mb-1 lh-sm">
                Advertise on the <span className="text-warning">Big Screen.</span>
              </h1>
              <p className="small text-light text-opacity-75 mb-3">
                Reach Your Audience Across Multiple Cities and States. Search theatres below and submit your campaign requirement directly.
              </p>
              <div className="d-flex flex-wrap gap-2">
                <button type="button" onClick={scrollToSearch} className="btn btn-book-red btn-sm px-3 py-2">
                  <i className="bi bi-megaphone-fill me-1"></i>Book Your Advertisement
                </button>
                <Link to="/formats" className="btn btn-outline-light btn-sm px-3 py-2">
                  Explore Services
                </Link>
              </div>
            </div>

            {/* Cinema Screen + Audience Seating Image */}
            <div className="col-lg-6">
              <CinemaShowcaseBanner />
            </div>
          </div>

          {/* Theatre Count Tabs in One Horizontal Row Below Hero Banner */}
          <div className="row g-2 pt-3 mt-3 border-top border-light border-opacity-10">
            <div className="col-6 col-lg-3">
              <div className="hero-stat-tab primary">
                <i className="bi bi-building-fill text-warning fs-2"></i>
                <div>
                  <div className="hero-stat-value text-warning">{stats.totalTheatres}</div>
                  <div className="hero-stat-label">Total Theatres</div>
                </div>
              </div>
            </div>
            <div className="col-6 col-lg-3">
              <div className="hero-stat-tab">
                <i className="bi bi-geo-alt-fill text-warning fs-2"></i>
                <div>
                  <div className="hero-stat-value">{stats.totalCities}</div>
                  <div className="hero-stat-label">Cities Covered</div>
                </div>
              </div>
            </div>
            <div className="col-6 col-lg-3">
              <div className="hero-stat-tab">
                <i className="bi bi-map-fill text-warning fs-2"></i>
                <div>
                  <div className="hero-stat-value">{stats.totalStates}</div>
                  <div className="hero-stat-label">States Covered</div>
                </div>
              </div>
            </div>
            <div className="col-6 col-lg-3">
              <div className="hero-stat-tab">
                <i className="bi bi-easel2-fill text-warning fs-2"></i>
                <div>
                  <div className="hero-stat-value">{stats.totalFormats}</div>
                  <div className="hero-stat-label">Services &amp; Formats</div>
                </div>
              </div>
            </div>
          </div>
        </div>
      </section>

      {/* End-Customer Search & Requirement Workspace visible directly on 1st page */}
      <section id="search-theatres" className="py-3 bg-light border-bottom">
        <div className="container">
          <div className="d-flex flex-wrap justify-content-between align-items-center mb-2 gap-2">
            <h2 className="h5 fw-bold mb-0">
              <i className="bi bi-search text-warning me-2"></i>Search Theatres &amp; Put Your Requirement
            </h2>
            <div className="d-flex flex-wrap align-items-center gap-2">
              <button type="button" className="btn btn-outline-secondary btn-sm py-0 px-2" onClick={resetFilters}>
                <i className="bi bi-arrow-counterclockwise me-1"></i>Reset
              </button>
              <button
                type="button"
                className="btn btn-outline-dark btn-sm py-0 px-2"
                onClick={selectAllVisible}
                disabled={theatresData.items.length === 0}
              >
                <i className="bi bi-check2-all me-1"></i>Select All ({theatresData.items.length})
              </button>
              <button
                type="button"
                className="btn btn-outline-danger btn-sm py-0 px-2"
                onClick={clearSelection}
                disabled={selectedList.length === 0}
              >
                <i className="bi bi-x-circle me-1"></i>Clear
              </button>
              {selectedList.length > 0 && (
                <button type="button" className="btn btn-gold btn-sm py-0 px-3" onClick={openEnquiryForSelected}>
                  <i className="bi bi-megaphone-fill me-1"></i>ASK FOR RATE ({selectedList.length})
                </button>
              )}
              <Link to="/theatres" className="btn btn-dark btn-sm py-0 px-2">
                Full Explorer
              </Link>
            </div>
          </div>

          {/* All Search Controls Highlighted in One Line */}
          <div className="card search-bar-highlight rounded-3 p-3 mb-3">
            <div className="row g-2 align-items-center">
              <div className="col-6 col-md-4 col-lg">
                <select
                  className={`form-select form-select-sm ${stateId ? 'filter-active' : 'filter-next'}`}
                  value={stateId}
                  onChange={(e) => { setStateId(e.target.value); setCityId(''); setPage(1); }}
                >
                  <option value="">1. Select State</option>
                  {states.map((s) => (
                    <option key={s.id} value={s.id}>{s.name} ({s.theatreCount})</option>
                  ))}
                </select>
              </div>

              <div className="col-6 col-md-4 col-lg">
                <select
                  className={`form-select form-select-sm ${cityId ? 'filter-active' : stateId ? 'filter-next' : ''}`}
                  value={cityId}
                  disabled={!stateId}
                  onChange={(e) => { setCityId(e.target.value); setPage(1); }}
                >
                  <option value="">{stateId ? '2. Select City' : '2. Select State First'}</option>
                  {cities.map((c) => (
                    <option key={c.id} value={c.id}>{c.name} ({c.theatreCount})</option>
                  ))}
                </select>
              </div>

              <div className="col-12 col-md-4 col-lg">
                <input
                  type="text"
                  className={`form-control form-control-sm ${search ? 'filter-active' : ''}`}
                  placeholder="3. Search theatre name..."
                  value={search}
                  onChange={(e) => { setSearch(e.target.value); setPage(1); }}
                />
              </div>

              <div className="col-6 col-md-6 col-lg">
                <select
                  className={`form-select form-select-sm ${formatId ? 'filter-active' : ''}`}
                  value={formatId}
                  onChange={(e) => { setFormatId(e.target.value); setPage(1); }}
                >
                  <option value="">All Services</option>
                  {formats.map((f) => (
                    <option key={f.id} value={f.id}>{f.name}</option>
                  ))}
                </select>
              </div>

              <div className="col-6 col-md-6 col-lg">
                <select
                  className={`form-select form-select-sm ${cinemaChain ? 'filter-active' : ''}`}
                  value={cinemaChain}
                  onChange={(e) => { setCinemaChain(e.target.value); setPage(1); }}
                >
                  <option value="">All Cinema Chains</option>
                  {chains.map((ch) => (
                    <option key={ch} value={ch}>{ch}</option>
                  ))}
                </select>
              </div>
            </div>
          </div>

          {pendingMovieBanner && (
            <div className="alert alert-warning d-flex align-items-center justify-content-between py-2 px-3 mb-3 small rounded-3">
              <div>
                <i className="bi bi-camera-reels-fill me-2"></i>
                <strong>Selected Release:</strong> {pendingMovieBanner} Select one or more theatres below and click <strong>ASK FOR RATE</strong>.
              </div>
              <button type="button" className="btn-close btn-sm" onClick={() => setPendingMovieBanner('')} aria-label="Dismiss"></button>
            </div>
          )}

          <div className="d-flex justify-content-between align-items-center mb-2 small text-muted">
            <span>Showing <strong>{theatresData.items.length}</strong> of <strong>{theatresData.totalCount}</strong> active theatres</span>
            <div className="btn-group btn-group-sm" role="group" aria-label="View mode">
              <button
                type="button"
                className={`btn ${viewMode === 'horizontal' ? 'btn-dark' : 'btn-outline-secondary'}`}
                onClick={() => setViewMode('horizontal')}
                title="Horizontal List View"
              >
                <i className="bi bi-list-ul me-1"></i>Horizontal
              </button>
              <button
                type="button"
                className={`btn ${viewMode === 'grid' ? 'btn-dark' : 'btn-outline-secondary'}`}
                onClick={() => setViewMode('grid')}
                title="Card Grid View"
              >
                <i className="bi bi-grid-3x3-gap me-1"></i>Cards
              </button>
            </div>
          </div>

          {/* Theatre Results (Horizontal list by default for compact viewing, toggleable to Cards) */}
          {loadingTheatres ? (
            <div className="text-center py-4"><div className="spinner-border text-warning"></div></div>
          ) : theatresData.items.length === 0 ? (
            <div className="text-center py-5 bg-white rounded-4 border">
              <p className="text-muted mb-2">No theatres matched your filters.</p>
              <button type="button" className="btn btn-gold btn-sm" onClick={resetFilters}>Show All Theatres</button>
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
            <div className="row g-3">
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

          {page < theatresData.totalPages && (
            <div className="mt-4 d-flex justify-content-center gap-2">
              <button
                type="button"
                className="btn btn-gold px-4"
                disabled={loadingMore}
                onClick={() => setPage((p) => p + 1)}
              >
                {loadingMore ? (
                  <><span className="spinner-border spinner-border-sm me-2"></span>Loading...</>
                ) : (
                  <><i className="bi bi-plus-circle me-2"></i>Load More Theatres ({Math.min(6, theatresData.totalCount - theatresData.items.length)} more)</>
                )}
              </button>
              <Link to="/theatres" className="btn btn-outline-dark px-4">
                Explore All ({theatresData.totalCount})
              </Link>
            </div>
          )}
        </div>
      </section>

      {/* Upcoming & Screening Movie Posters Showcase */}
      {moviePosters.length > 0 && (
        <section id="movie-posters" className="py-5 bg-dark text-white">
          <div className="container py-2">
            <div className="d-flex flex-column flex-md-row justify-content-between align-items-md-end mb-4 gap-2">
              <div>
                <span className="text-uppercase text-warning fw-bold small">
                  <i className="bi bi-camera-reels me-1"></i> Showcase Your Advertisement on Screen
                </span>
                <h2 className="fw-bold mt-1 mb-1">Upcoming &amp; Featured Movie Releases</h2>
                <p className="text-light text-opacity-75 small mb-0">
                  Target packed cinema halls around blockbuster movie releases. Select a movie below to book your on-screen ad slot.
                </p>
              </div>
              <button
                type="button"
                className="btn btn-gold btn-sm px-3 fw-semibold align-self-start align-self-md-auto"
                onClick={scrollToSearch}
              >
                <i className="bi bi-search me-1"></i>Pick Theatres First
              </button>
            </div>

            <div className="row g-4">
              {moviePosters.map((poster) => (
                <div className="col-12 col-sm-6 col-md-4 col-lg-3" key={poster.id}>
                  <div className="card h-100 bg-black text-white border border-secondary border-opacity-25 rounded-4 overflow-hidden shadow">
                    <div
                      className="position-relative bg-dark"
                      style={{ aspectRatio: '3 / 4', cursor: 'pointer' }}
                      onClick={() => setPreviewPoster(poster)}
                      title="Click to enlarge movie poster"
                    >
                      {poster.posterUrl ? (
                        <img
                          src={poster.posterUrl}
                          alt={poster.title}
                          className="w-100 h-100"
                          style={{ objectFit: 'cover' }}
                        />
                      ) : (
                        <div className="w-100 h-100 d-flex flex-column align-items-center justify-content-center text-warning p-3 text-center">
                          <i className="bi bi-film display-4 mb-2"></i>
                          <div className="fw-bold">{poster.title}</div>
                        </div>
                      )}
                      <span
                        className="badge bg-danger position-absolute top-0 start-0 m-2 px-2 py-1 shadow-sm"
                        style={{ fontSize: '0.75rem' }}
                      >
                        <i className="bi bi-calendar-event me-1"></i>
                        Release: {formatReleaseDate(poster.releaseDate)}
                      </span>
                      <span
                        className="badge bg-dark bg-opacity-75 position-absolute bottom-0 end-0 m-2"
                        title="Zoom poster"
                      >
                        <i className="bi bi-arrows-fullscreen"></i>
                      </span>
                    </div>

                    <div className="card-body p-3 d-flex flex-column">
                      <h6 className="fw-bold text-warning mb-1">{poster.title}</h6>
                      {(poster.language || poster.genre) && (
                        <div className="small text-light text-opacity-75 mb-2">
                          {[poster.language, poster.genre].filter(Boolean).join(' • ')}
                        </div>
                      )}
                      {poster.description && (
                        <p className="small text-light text-opacity-75 mb-3 flex-grow-1" style={{ lineHeight: 1.4 }}>
                          {poster.description}
                        </p>
                      )}
                      <button
                        type="button"
                        className="btn btn-gold btn-sm w-100 fw-semibold mt-auto"
                        onClick={() => openEnquiryForPoster(poster)}
                      >
                        <i className="bi bi-megaphone-fill me-1"></i> Book Screen Ad
                      </button>
                    </div>
                  </div>
                </div>
              ))}
            </div>
          </div>
        </section>
      )}

      {/* Our Services & Advertising Formats Section */}
      <section className="py-5 bg-white">
        <div className="container py-3">
          <div className="d-flex flex-column flex-md-row justify-content-between align-items-md-end mb-4">
            <div>
              <span className="text-uppercase text-warning fw-bold small">Complete Cinema Media Suite</span>
              <h2 className="fw-bold mt-1 mb-0">Our Services &amp; Advertising Formats</h2>
            </div>
            <Link to="/formats" className="btn btn-outline-dark btn-sm mt-3 mt-md-0">
              View All Services <i className="bi bi-arrow-right ms-1"></i>
            </Link>
          </div>

          <div className="row g-4">
            {formats.slice(0, 7).map((fmt) => (
              <div className="col-md-6 col-lg-4" key={fmt.id}>
                <div className="card h-100 border-0 shadow-sm rounded-4 overflow-hidden d-flex flex-column">
                  {fmt.sampleImageUrl ? (
                    <div className="bg-dark" style={{ height: 165 }}>
                      <img src={fmt.sampleImageUrl} alt={`${fmt.name} sample`} className="w-100 h-100 object-fit-cover" />
                    </div>
                  ) : (
                    <div className="bg-dark text-warning d-flex align-items-center justify-content-center" style={{ height: 120 }}>
                      <i className={`bi ${fmt.iconName || 'bi-film'} fs-2`}></i>
                    </div>
                  )}
                  <div className="p-4 d-flex flex-column flex-grow-1">
                    <div className="d-flex align-items-center gap-2 mb-2">
                      <i className={`bi ${fmt.iconName || 'bi-film'} text-warning fs-5`}></i>
                      <h5 className="fw-bold mb-0">{fmt.name}</h5>
                    </div>
                    <p className="text-muted small mb-3 flex-grow-1">{fmt.description}</p>
                    <div className="d-flex justify-content-between align-items-center pt-2 border-top">
                      <span className="small text-muted">{fmt.theatreCount} Active Theatres</span>
                      <button
                        type="button"
                        className="btn btn-link p-0 small fw-semibold text-decoration-none text-dark"
                        onClick={() => { setFormatId(String(fmt.id)); setPage(1); scrollToSearch(); }}
                      >
                        Filter Theatres <i className="bi bi-chevron-right"></i>
                      </button>
                    </div>
                  </div>
                </div>
              </div>
            ))}
          </div>
        </div>
      </section>

      {/* Why Advertise With Us */}
      <section className="py-5 bg-light">
        <div className="container py-3">
          <div className="text-center mx-auto mb-5" style={{ maxWidth: 700 }}>
            <span className="text-uppercase text-warning fw-bold small">Why Cinema Media</span>
            <h2 className="fw-bold mt-1">Why Advertise With Us</h2>
            <p className="text-muted">Turn every blockbuster screening into a memorable brand moment with end-to-end campaign planning.</p>
          </div>

          <div className="row g-4">
            {reasons.map((item, idx) => (
              <div className="col-md-6 col-lg-4" key={idx}>
                <div className="bg-white rounded-4 p-4 h-100 border shadow-sm">
                  <div className="text-warning fs-3 mb-3"><i className={`bi ${item.icon}`}></i></div>
                  <h5 className="fw-bold">{item.title}</h5>
                  <p className="text-muted small mb-0">{item.desc}</p>
                </div>
              </div>
            ))}
          </div>
        </div>
      </section>

      {/* Contact Information & CTA */}
      <section className="py-5" style={{ background: '#0b0f19', color: '#fff' }}>
        <div className="container py-3">
          <div className="row align-items-center g-4">
            <div className="col-lg-7">
              <h2 className="fw-bold mb-2">Ready to Launch Your Cinema Campaign?</h2>
              <p className="text-light text-opacity-75 mb-4">
                Select theatres across your target states and cities, choose your campaign dates, and request custom rates with zero obligation.
              </p>
              <div className="row g-3 small text-light text-opacity-75">
                <div className="col-sm-4">
                  <i className="bi bi-telephone-fill text-warning me-2"></i>{siteSettings.phone}
                </div>
                <div className="col-sm-4">
                  <i className="bi bi-envelope-fill text-warning me-2"></i>{siteSettings.contactEmail}
                </div>
                <div className="col-sm-4">
                  <i className="bi bi-clock-fill text-warning me-2"></i>{siteSettings.businessHours || 'Mon–Sat, 9:30 AM – 7:00 PM'}
                </div>
              </div>
            </div>
            <div className="col-lg-5 text-lg-end">
              <button type="button" onClick={scrollToSearch} className="btn btn-gold btn-lg px-4 me-2 mb-2">
                Select Theatres &amp; Ask For Rate
              </button>
              <Link to="/contact" className="btn btn-outline-light btn-lg px-4 mb-2">
                Contact Us
              </Link>
            </div>
          </div>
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
        initialMessage={modalInitialMessage}
        onSuccessClear={() => { clearSelection(); setPendingMovieBanner(''); }}
      />

      {previewPoster && (
        <div
          className="modal d-block"
          tabIndex="-1"
          style={{ backgroundColor: 'rgba(10, 14, 23, 0.85)', zIndex: 1060 }}
          onClick={() => setPreviewPoster(null)}
        >
          <div className="modal-dialog modal-dialog-centered modal-md" onClick={(e) => e.stopPropagation()}>
            <div className="modal-content bg-dark text-white border border-secondary rounded-4 overflow-hidden">
              <div className="modal-header border-secondary py-2 px-3">
                <div>
                  <h6 className="modal-title fw-bold text-warning mb-0">{previewPoster.title}</h6>
                  <small className="text-light text-opacity-75">
                    Release Date: {formatReleaseDate(previewPoster.releaseDate)}
                    {previewPoster.language ? ` • ${previewPoster.language}` : ''}
                  </small>
                </div>
                <button
                  type="button"
                  className="btn-close btn-close-white"
                  onClick={() => setPreviewPoster(null)}
                ></button>
              </div>
              <div className="modal-body p-0 bg-black text-center">
                {previewPoster.posterUrl && (
                  <img
                    src={previewPoster.posterUrl}
                    alt={previewPoster.title}
                    className="img-fluid"
                    style={{ maxHeight: '68vh', objectFit: 'contain' }}
                  />
                )}
              </div>
              <div className="modal-footer border-secondary justify-content-between py-2 px-3">
                <small className="text-light text-opacity-75">
                  {previewPoster.description || 'Showcase your brand ad on cinema screens for this release.'}
                </small>
                <button
                  type="button"
                  className="btn btn-gold btn-sm fw-semibold"
                  onClick={() => openEnquiryForPoster(previewPoster)}
                >
                  Book Screen Ad
                </button>
              </div>
            </div>
          </div>
        </div>
      )}
    </>
  );
}
