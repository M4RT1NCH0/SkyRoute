import { Injectable, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { BookingConfirmation, BookingState, CreateBookingRequest } from '../models/booking.model';

@Injectable({ providedIn: 'root' })
export class BookingService {
  private readonly http = inject(HttpClient);

  // Holds the flight the user selected so the booking page can read it without a re-fetch
  readonly pendingBooking = signal<BookingState | null>(null);
  readonly lastConfirmation = signal<BookingConfirmation | null>(null);

  createBooking(request: CreateBookingRequest): Observable<BookingConfirmation> {
    return this.http.post<BookingConfirmation>('/api/bookings', request);
  }
}
