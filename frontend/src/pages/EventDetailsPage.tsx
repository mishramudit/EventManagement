import { type FormEvent, useCallback, useEffect, useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import { ErrorAlert } from '../components/ErrorAlert';
import { LoadingSpinner } from '../components/LoadingSpinner';
import { eventApi, registrationApi } from '../services/api';
import type { Attendee, Event } from '../types';
import { formatDateTime } from '../utils/date';

export function EventDetailsPage() {
  const { id } = useParams<{ id: string }>();
  const [event, setEvent] = useState<Event | null>(null);
  const [attendees, setAttendees] = useState<Attendee[]>([]);
  const [email, setEmail] = useState('');
  const [loading, setLoading] = useState(true);
  const [actionLoading, setActionLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const loadData = useCallback(async () => {
    if (!id) {
      return;
    }

    setLoading(true);
    setError(null);

    try {
      const [eventData, attendeeData] = await Promise.all([
        eventApi.getById(id),
        registrationApi.getAttendees(id),
      ]);
      setEvent(eventData);
      setAttendees(attendeeData);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to load event details.');
    } finally {
      setLoading(false);
    }
  }, [id]);

  useEffect(() => {
    void loadData();
  }, [loadData]);

  async function handleRegister(formEvent: FormEvent<HTMLFormElement>) {
    formEvent.preventDefault();
    if (!id) {
      return;
    }

    setActionLoading(true);
    setError(null);

    try {
      await registrationApi.register(id, email.trim());
      setEmail('');
      await loadData();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to register user.');
    } finally {
      setActionLoading(false);
    }
  }

  async function handleUnregister(userEmail: string) {
    if (!id) {
      return;
    }

    setActionLoading(true);
    setError(null);

    try {
      await registrationApi.unregister(id, userEmail);
      await loadData();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to unregister user.');
    } finally {
      setActionLoading(false);
    }
  }

  if (loading) {
    return <LoadingSpinner />;
  }

  if (!event) {
    return (
      <section>
        <ErrorAlert message={error ?? 'Event not found.'} />
        <Link to="/" className="button button-secondary">
          Back to Events
        </Link>
      </section>
    );
  }

  const registrationDisabled =
    event.isPast || event.availableSpots === 0 || actionLoading;

  return (
    <section>
      <div className="page-header">
        <div>
          <Link to="/" className="back-link">
            ← Back to Events
          </Link>
          <h1>{event.title}</h1>
          <p className="subtitle">{event.description}</p>
        </div>
        <Link to={`/events/${event.id}/edit`} className="button button-secondary">
          Edit Event
        </Link>
      </div>

      {error && <ErrorAlert message={error} onDismiss={() => setError(null)} />}

      <div className="details-grid">
        <article className="card">
          <h2>Event Details</h2>
          <dl className="meta-list vertical">
            <div>
              <dt>Date</dt>
              <dd>{formatDateTime(event.date)}</dd>
            </div>
            <div>
              <dt>Status</dt>
              <dd>{event.isPast ? 'Past event' : 'Upcoming event'}</dd>
            </div>
            <div>
              <dt>Capacity</dt>
              <dd>
                {event.registeredCount} / {event.maxCapacity} registered
              </dd>
            </div>
            <div>
              <dt>Available Spots</dt>
              <dd>{event.availableSpots}</dd>
            </div>
          </dl>
        </article>

        <article className="card">
          <h2>Register Attendee</h2>
          {event.isPast ? (
            <p className="helper-text">Registration is closed for past events.</p>
          ) : event.availableSpots === 0 ? (
            <p className="helper-text">This event is at full capacity.</p>
          ) : (
            <form className="register-form" onSubmit={handleRegister}>
              <div className="form-field">
                <label htmlFor="email">Email</label>
                <input
                  id="email"
                  type="email"
                  value={email}
                  onChange={(e) => setEmail(e.target.value)}
                  placeholder="attendee@example.com"
                  required
                  disabled={registrationDisabled}
                />
              </div>
              <button
                type="submit"
                className="button button-primary"
                disabled={registrationDisabled}
              >
                {actionLoading ? 'Processing...' : 'Register'}
              </button>
            </form>
          )}
        </article>
      </div>

      <article className="card attendees-card">
        <div className="card-header">
          <h2>Attendees</h2>
          <span className="badge badge-muted">{attendees.length} total</span>
        </div>

        {attendees.length === 0 ? (
          <p className="helper-text">No attendees registered yet.</p>
        ) : (
          <ul className="attendee-list">
            {attendees.map((attendee) => (
              <li key={attendee.registrationId} className="attendee-item">
                <div>
                  <strong>{attendee.userEmail}</strong>
                  <span className="helper-text">
                    Registered {formatDateTime(attendee.registeredAt)}
                  </span>
                </div>
                <button
                  type="button"
                  className="button button-danger"
                  onClick={() => void handleUnregister(attendee.userEmail)}
                  disabled={actionLoading}
                >
                  Unregister
                </button>
              </li>
            ))}
          </ul>
        )}
      </article>
    </section>
  );
}
