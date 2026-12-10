export default function TheatreCard({ theatre, isSelected, onToggleSelect, onAskForRate, viewMode = 'horizontal' }) {
  const validPin = theatre.pinCode && !/^0+$/.test(theatre.pinCode.trim()) ? ` - ${theatre.pinCode}` : '';

  if (viewMode === 'horizontal') {
    return (
      <div className={`theatre-row-card ${isSelected ? 'selected' : ''}`}>
        <div className="row g-2 align-items-center">
          {/* Select Checkbox + Screen Badge */}
          <div className="col-auto d-flex align-items-center gap-2">
            <input
              type="checkbox"
              className="form-check-input mt-0"
              style={{ width: 18, height: 18, cursor: 'pointer' }}
              checked={isSelected}
              onChange={() => onToggleSelect(theatre)}
              aria-label={`Select ${theatre.name}`}
            />
            {theatre.imageUrl ? (
              <img
                src={theatre.imageUrl}
                alt={theatre.name}
                className="rounded-2 object-fit-cover border"
                style={{ width: 48, height: 36 }}
              />
            ) : (
              <span
                className="rounded-2 bg-dark text-warning d-inline-flex align-items-center justify-content-center"
                style={{ width: 34, height: 34 }}
              >
                <i className="bi bi-film"></i>
              </span>
            )}
          </div>

          {/* Theatre Name & Chain */}
          <div className="col-12 col-sm-5 col-lg-4">
            <div className="fw-bold text-dark lh-sm">{theatre.name}</div>
            <div className="small text-warning fw-semibold" style={{ fontSize: '0.76rem' }}>
              {theatre.cinemaChain || 'Theatre Screen'} &middot; {theatre.theatreCode}
            </div>
          </div>

          {/* Location */}
          <div className="col-12 col-sm-7 col-lg">
            <div className="small text-muted">
              <i className="bi bi-geo-alt-fill text-danger me-1"></i>
              {theatre.address}, <strong>{theatre.cityName}</strong>, {theatre.stateName}{validPin}
            </div>
          </div>

          {/* Ask For Rate Action */}
          <div className="col-12 col-lg-auto text-lg-end">
            <button
              type="button"
              className="btn btn-gold btn-sm px-3 text-nowrap w-100 w-lg-auto"
              onClick={() => onAskForRate(theatre)}
            >
              <i className="bi bi-megaphone-fill me-1"></i>ASK FOR RATE
            </button>
          </div>
        </div>
      </div>
    );
  }

  return (
    <div className={`theatre-card h-100 d-flex flex-column ${isSelected ? 'selected' : ''}`}>
      {theatre.imageUrl ? (
        <div className="theatre-img-wrap" style={{ height: 150 }}>
          <img src={theatre.imageUrl} alt={theatre.name} />
          <div className="position-absolute top-0 end-0 m-2" style={{ zIndex: 3 }}>
            <label className="btn btn-sm btn-light shadow-sm d-flex align-items-center gap-1 mb-0" style={{ cursor: 'pointer' }}>
              <input
                type="checkbox"
                className="form-check-input mt-0"
                checked={isSelected}
                onChange={() => onToggleSelect(theatre)}
              />
              <span className="small fw-semibold">Select</span>
            </label>
          </div>
        </div>
      ) : (
        <div className="px-3 pt-3 pb-2 border-bottom bg-light d-flex justify-content-between align-items-center">
          <div className="d-flex align-items-center gap-2">
            <span className="rounded-2 bg-dark text-warning d-inline-flex align-items-center justify-content-center" style={{ width: 26, height: 26 }}>
              <i className="bi bi-film small"></i>
            </span>
            <span className="small text-muted fw-semibold">{theatre.theatreCode}</span>
          </div>
          <label className="btn btn-sm btn-white border shadow-sm d-flex align-items-center gap-1 mb-0 py-0 px-2" style={{ cursor: 'pointer' }}>
            <input
              type="checkbox"
              className="form-check-input mt-0"
              checked={isSelected}
              onChange={() => onToggleSelect(theatre)}
            />
            <span className="small fw-semibold">Select</span>
          </label>
        </div>
      )}

      <div className="p-3 d-flex flex-column flex-grow-1">
        <h6 className="fw-bold mb-1 fs-5">{theatre.name}</h6>
        <div className="small text-warning fw-semibold mb-1">
          {theatre.cinemaChain || 'Theatre Screen'}
        </div>
        <p className="small text-muted mb-3 flex-grow-1">
          <i className="bi bi-geo-alt-fill text-danger me-1"></i>
          {theatre.address}, {theatre.cityName}, {theatre.stateName}{validPin}
        </p>

        <div className="d-grid pt-2 border-top mt-auto">
          <button type="button" className="btn btn-gold btn-sm py-2" onClick={() => onAskForRate(theatre)}>
            <i className="bi bi-megaphone-fill me-2"></i>ASK FOR RATE
          </button>
        </div>
      </div>
    </div>
  );
}
