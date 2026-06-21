import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { ErrorAlert } from '../components/ErrorAlert';
import { LoadingSpinner } from '../components/LoadingSpinner';
import { eventApi } from '../services/api';
import type { Event } from '../types';
import { formatDateTime } from '../utils/date';

export function EventListPage() {
  const [events, setEvents] = useState<Event[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    let cancelled = false;

    async function loadEvents() {
      setLoading(true);
      setError(null);

      try {
        const data = await eventApi.getAll();
        if (!cancelled) {
          setEvents(data);
        }
      } catch (err) {
        if (!cancelled) {
          setError(err instanceof Error ? err.message : 'Failed to load events.');
        }
      } finally {
        if (!cancelled) {
          setLoading(false);
        }
      }
    }

    void loadEvents();

    return () => {
      cancelled = true;
    };
  }, []);

  if (loading) {
    return <LoadingSpinner />;
  }

  return (
    <section>
      <div className="page-header">
        <div>
          <h1>Events</h1>
          <p className="subtitle">Browse upcoming and past events.</p>
        </div>
      </div>

      {error && <ErrorAlert message={error} onDismiss={() => setError(null)} />}

      {events.length === 0 ? (
        <div className="empty-state">
          <h2>No events yet</h2>
          <p>Create your first event to get started.</p>
          <Link to="/events/new" className="button button-primary">
            Create Event
          </Link>
        </div>
      ) : (
        <div className="event-grid">
          {events.map((event) => (
            <article key={event.id} className="card event-card">
              <div className="card-header">
                <h2>{event.title}</h2>
                {event.isPast ? (
                  <span className="badge badge-muted">Past</span>
                ) : (
                  <span className="badge badge-success">Upcoming</span>
                )}
              </div>
              <p className="card-description">{event.description}</p>
              <dl className="meta-list">
                <div>
                  <dt>Date</dt>
                  <dd>{formatDateTime(event.date)}</dd>
                </div>
                <div>
                  <dt>Capacity</dt>
                  <dd>
                    {event.registeredCount} / {event.maxCapacity}
                  </dd>
                </div>
                <div>
                  <dt>Available</dt>
                  <dd>{event.availableSpots}</dd>
                </div>
              </dl>
              <div className="card-actions">
                <Link to={`/events/${event.id}`} className="button button-secondary">
                  View Details
                </Link>
                <Link to={`/events/${event.id}/edit`} className="button button-ghost">
                  Edit
                </Link>
              </div>
            </article>
          ))}
        </div>
      )}
    </section>
  );
}
