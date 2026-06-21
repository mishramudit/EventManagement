export interface Event {
  id: string;
  title: string;
  description: string;
  date: string;
  maxCapacity: number;
  registeredCount: number;
  availableSpots: number;
  isPast: boolean;
}

export interface Attendee {
  registrationId: string;
  userEmail: string;
  registeredAt: string;
}

export interface CreateEventPayload {
  title: string;
  description: string;
  date: string;
  maxCapacity: number;
}

export interface UpdateEventPayload extends CreateEventPayload {}

export interface ApiError {
  message?: string;
  errors?: Record<string, string[]>;
  title?: string;
}
