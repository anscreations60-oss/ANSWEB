export default function CinemaShowcaseBanner() {
  return (
    <div className="cinema-showcase-banner rounded-4 overflow-hidden shadow-sm border border-warning border-opacity-25">
      <img
        src="/images/cinema-audience.svg"
        alt="Cinema auditorium with audience seating"
        className="cinema-audience-bg"
      />
      <div className="cinema-screen-frame cinema-screen-showcase">
        <div className="cinema-screen-kicker">
          <i className="bi bi-stars me-1"></i>Cinema Screen
        </div>
        <div className="cinema-screen-promo-lg">
          YOUR BRAND / WISHES<br />WILL BE HERE
        </div>
      </div>
    </div>
  );
}
