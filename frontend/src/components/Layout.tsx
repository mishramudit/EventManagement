import { Link, Outlet } from 'react-router-dom';

export function Layout() {
  return (
    <div className="app-shell">
      <header className="app-header">
        <div className="container header-content">
          <Link to="/" className="brand">
            Event Management
          </Link>
          <nav>
            <Link to="/" className="nav-link">
              Events
            </Link>
            <Link to="/events/new" className="button button-primary">
              Create Event
            </Link>
          </nav>
        </div>
      </header>
      <main className="container main-content">
        <Outlet />
      </main>
    </div>
  );
}
