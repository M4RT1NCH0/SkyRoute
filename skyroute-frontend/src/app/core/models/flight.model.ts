export type CabinClass = 'Economy' | 'Business' | 'First';
export type Provider = 'GlobalAir' | 'BudgetWings';

export interface FlightSearchRequest {
  origin: string;
  destination: string;
  departureDate: string;
  passengers: number;
  cabinClass: CabinClass;
}

export interface FlightResult {
  provider: Provider;
  flightNumber: string;
  origin: string;
  destination: string;
  departureTime: string;
  arrivalTime: string;
  durationMinutes: number;
  cabinClass: CabinClass;
  pricePerPassenger: number;
  totalPrice: number;
  currency: string;
}

export interface FlightSearchResponse {
  isInternational: boolean;
  currency: string;
  results: FlightResult[];
}
