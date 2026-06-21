import type {
  ApiError,
  Attendee,
  CreateEventPayload,
  Event,
  UpdateEventPayload,
} from '../types';

const API_BASE_URL = import.meta.env.VITE_API_URL ?? 'http://localhost:5000/api';

async function parseError(response: Response): Promise<string> {
  try {
    const data = (await response.json()) as ApiError;

    if (data.errors) {
      const messages = Object.values(data.errors).flat();
      if (messages.length > 0) {
        return messages.join(' ');
      }
    }

    return data.message ?? data.title ?? 'An unexpected error occurred.';
  } catch {
    return 'An unexpected error occurred.';
  }
}

async function request<T>(path: string, options?: RequestInit): Promise<T> {
  const response = await fetch(`${API_BASE_URL}${path}`, {
    headers: {
      'Content-Type': 'application/json',
      ...(options?.headers ?? {}),
    },
    ...options,
  });

  if (!response.ok) {
    throw new Error(await parseError(response));
  }

  if (response.status === 204) {
    return undefined as T;
  }

  return (await response.json()) as T;
}

export const eventApi = {
  getAll(): Promise<Event[]> {
    return request<Event[]>('/events');
  },

  getById(id: string): Promise<Event> {
    return request<Event>(`/events/${id}`);
  },

  create(payload: CreateEventPayload): Promise<Event> {
    return request<Event>('/events', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

  update(id: string, payload: UpdateEventPayload): Promise<Event> {
    return request<Event>(`/events/${id}`, {
      method: 'PUT',
      body: JSON.stringify(payload),
    });
  },
};

export const registrationApi = {
  getAttendees(eventId: string): Promise<Attendee[]> {
    return request<Attendee[]>(`/events/${eventId}/registrations`);
  },

  register(eventId: string, userEmail: string): Promise<Attendee> {
    return request<Attendee>(`/events/${eventId}/registrations`, {
      method: 'POST',
      body: JSON.stringify({ userEmail }),
    });
  },

  unregister(eventId: string, userEmail: string): Promise<void> {
    return request<void>(
      `/events/${eventId}/registrations/${encodeURIComponent(userEmail)}`,
      { method: 'DELETE' },
    );
  },
};
