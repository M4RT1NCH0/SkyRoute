import { FlightResult } from './flight.model';

export type DocumentType = 'Passport' | 'NationalId';

export interface Passenger {
  fullName: string;
  email: string;
  documentNumber: string;
  documentType: DocumentType;
}

export interface CreateBookingRequest {
  flight: {
    provider: string;
    flightNumber: string;
    origin: string;
    destination: string;
    departureTime: string;
    arrivalTime: string;
    cabinClass: string;
    pricePerPassenger: number;
  };
  passengerCount: number;
  passengers: Passenger[];
}

export interface BookingConfirmation {
  bookingReference: string;
  totalPrice: number;
  currency: string;
  createdAt: string;
}

export interface BookingState {
  flight: FlightResult;
  passengers: number;
  isInternational: boolean;
}
