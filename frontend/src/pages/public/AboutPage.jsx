import { Link } from 'react-router-dom';
import SeoHead from '../../components/SeoHead';

export default function AboutPage() {
  return (
    <>
      <SeoHead
        title="About Us"
        description="Learn how CineReach Media helps brands and agencies plan, book, and manage cinema advertising across India."
      />
      <section className="hero-cinema py-5">
        <div className="container py-4">
          <span className="badge bg-warning text-dark mb-2">About CineReach Media</span>
          <h1 className="display-5 fw-bold">Connecting Brands with India&apos;s Cinema Audiences</h1>
          <p className="lead text-light text-opacity-75 col-lg-8 mb-0">
            We are a full-service theatre advertising &amp; media planning partner enabling businesses, regional retailers, and national agencies to run impactful cinema campaigns seamlessly.
          </p>
        </div>
      </section>

      <section className="py-5 bg-white">
        <div className="container">
          <div className="row g-5 align-items-center">
            <div className="col-lg-6">
              <h2 className="fw-bold mb-3">Built for Agencies &amp; Direct Advertisers</h2>
              <p className="text-muted">
                Navigating theatre inventory across dozens of multiplex chains and independent single-screen cinemas traditionally required weeks of phone calls. CineReach streamlines discovery by state, city, and screen count in one transparent portal.
              </p>
              <p className="text-muted">
                Because cinema advertising rates depend on screen tier, movie seasonality, ad duration, and campaign length, we provide tailored quotations rather than rigid generic rate cards—ensuring optimal ROI for every campaign.
              </p>
              <Link to="/theatres" className="btn btn-gold px-4 py-2 mt-2">
                Explore Theatres Across India
              </Link>
            </div>
            <div className="col-lg-6">
              <div className="row g-3">
                {[
                  { step: '01', title: 'Discover Locations', desc: 'Filter active theatres by State, City, Cinema Chain, and supported ad formats.' },
                  { step: '02', title: 'Shortlist Cinemas', desc: 'Select one or multiple theatres across a city for unified campaign planning.' },
                  { step: '03', title: 'Submit Campaign Dates', desc: 'Enter your start and end dates with auto-calculated duration and ad format.' },
                  { step: '04', title: 'Receive Custom Quote', desc: 'Our media team responds swiftly with screen availability and competitive rates.' }
                ].map((item) => (
                  <div className="col-sm-6" key={item.step}>
                    <div className="p-4 rounded-4 bg-light border h-100">
                      <span className="badge bg-dark text-warning mb-2">Step {item.step}</span>
                      <h5 className="fw-bold">{item.title}</h5>
                      <p className="small text-muted mb-0">{item.desc}</p>
                    </div>
                  </div>
                ))}
              </div>
            </div>
          </div>
        </div>
      </section>
    </>
  );
}
