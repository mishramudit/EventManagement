import { type FormEvent, useEffect, useState } from 'react';
import { Link, useNavigate, useParams } from 'react-router-dom';
import { ErrorAlert } from '../components/ErrorAlert';
import { LoadingSpinner } from '../components/LoadingSpinner';
import { eventApi } from '../services/api';
import {
  defaultFutureDateTimeLocal,
  fromDateTimeLocalValue,
  toDateTimeLocalValue,
} from '../utils/date';

interface EventFormState {
  title: string;
  description: string;
  date: string;
  maxCapacity: string;
}

export function EventFormPage() {
  const { id } = useParams();
  const isEditMode = Boolean(id);
  const navigate = useNavigate();

  const [form, setForm] = useState<EventFormState>({
    title: '',
    description: '',
    date: defaultFutureDateTimeLocal(),
    maxCapacity: '50',
  });
  const [loading, setLoading] = useState(isEditMode);
  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (!id) {
      return;
    }

    let cancelled = false;

    async function loadEvent() {
      setLoading(true);
      setError(null);

      try {
        const event = await eventApi.getById(id!);
        if (!cancelled) {
          setForm({
            title: event.title,
            description: event.description,
            date: toDateTimeLocalValue(event.date),
            maxCapacity: String(event.maxCapacity),
          });
        }
      } catch (err) {
        if (!cancelled) {
          setError(err instanceof Error ? err.message : 'Failed to load event.');
        }
      } finally {
        if (!cancelled) {
          setLoading(false);
        }
      }
    }

    void loadEvent();

    return () => {
      cancelled = true;
    };
  }, [id]);

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setSubmitting(true);
    setError(null);

    const maxCapacity = Number(form.maxCapacity);
    if (!Number.isInteger(maxCapacity) || maxCapacity < 1) {
      setError('Max capacity must be a whole number of at least 1.');
      setSubmitting(false);
      return;
    }

    const payload = {
      title: form.title.trim(),
      description: form.description.trim(),
      date: fromDateTimeLocalValue(form.date),
      maxCapacity,
    };

    try {
      const saved = isEditMode
        ? await eventApi.update(id!, payload)
        : await eventApi.create(payload);

      navigate(`/events/${saved.id}`);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to save event.');
    } finally {
      setSubmitting(false);
    }
  }

  if (loading) {
    return <LoadingSpinner />;
  }

  return (
    <section className="form-page">
      <div className="page-header">
        <div>
          <h1>{isEditMode ? 'Edit Event' : 'Create Event'}</h1>
          <p className="subtitle">
            {isEditMode
              ? 'Update event details and capacity.'
              : 'Add a new event for attendee registration.'}
          </p>
        </div>
      </div>

      {error && <ErrorAlert message={error} onDismiss={() => setError(null)} />}

      <form className="card form-card" onSubmit={handleSubmit}>
        <div className="form-field">
          <label htmlFor="title">Title</label>
          <input
            id="title"
            value={form.title}
            onChange={(e) => setForm((current) => ({ ...current, title: e.target.value }))}
            required
            maxLength={200}
          />
        </div>

        <div className="form-field">
          <label htmlFor="description">Description</label>
          <textarea
            id="description"
            value={form.description}
            onChange={(e) => setForm((current) => ({ ...current, description: e.target.value }))}
            required
            rows={5}
            maxLength={2000}
          />
        </div>

        <div className="form-row">
          <div className="form-field">
            <label htmlFor="date">Date & Time</label>
            <input
              id="date"
              type="datetime-local"
              value={form.date}
              onChange={(e) => setForm((current) => ({ ...current, date: e.target.value }))}
              required
            />
          </div>

          <div className="form-field">
            <label htmlFor="maxCapacity">Max Capacity</label>
            <input
              id="maxCapacity"
              type="number"
              min={1}
              value={form.maxCapacity}
              onChange={(e) => setForm((current) => ({ ...current, maxCapacity: e.target.value }))}
              required
            />
          </div>
        </div>

        <div className="form-actions">
          <button type="submit" className="button button-primary" disabled={submitting}>
            {submitting ? 'Saving...' : isEditMode ? 'Save Changes' : 'Create Event'}
          </button>
          <Link to={isEditMode ? `/events/${id}` : '/'} className="button button-ghost">
            Cancel
          </Link>
        </div>
      </form>
    </section>
  );
}
