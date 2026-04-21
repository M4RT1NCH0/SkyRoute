import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators, AbstractControl, ValidationErrors } from '@angular/forms';
import { AirportService } from '../../core/services/airport.service';
import { FlightService } from '../../core/services/flight.service';
import { BookingService } from '../../core/services/booking.service';
import { Airport } from '../../core/models/airport.model';
import { FlightResult, FlightSearchResponse } from '../../core/models/flight.model';
import { DurationPipe } from '../../shared/pipes/duration.pipe';
import { MoneyPipe } from '../../shared/pipes/money.pipe';

type SortKey = 'price-asc' | 'price-desc' | 'duration-asc' | 'departure-asc';

function futureDateValidator(control: AbstractControl): ValidationErrors | null {
  if (!control.value) return null;
  const today = new Date();
  today.setHours(0, 0, 0, 0);
  const selected = new Date(control.value);
  return selected >= today ? null : { pastDate: true };
}

function originDestinationValidator(control: AbstractControl): ValidationErrors | null {
  const origin = control.get('origin')?.value;
  const destination = control.get('destination')?.value;
  return origin && destination && origin === destination ? { sameAirport: true } : null;
}

@Component({
  selector: 'app-search-page',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, DurationPipe, MoneyPipe],
  templateUrl: './search-page.component.html',
  styleUrl: './search-page.component.scss'
})
export class SearchPageComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly airportService = inject(AirportService);
  private readonly flightService = inject(FlightService);
  private readonly bookingService = inject(BookingService);
  private readonly router = inject(Router);

  airports = signal<Airport[]>([]);
  loading = signal(false);
  errorMessage = signal<string | null>(null);
  searchResponse = signal<FlightSearchResponse | null>(null);
  sortKey = signal<SortKey>('price-asc');
  passengers = signal(1);

  readonly sortedResults = computed(() => {
    const response = this.searchResponse();
    if (!response) return [];
    const results = [...response.results];
    switch (this.sortKey()) {
      case 'price-asc':    return results.sort((a, b) => a.totalPrice - b.totalPrice);
      case 'price-desc':   return results.sort((a, b) => b.totalPrice - a.totalPrice);
      case 'duration-asc': return results.sort((a, b) => a.durationMinutes - b.durationMinutes);
      case 'departure-asc': return results.sort((a, b) =>
        new Date(a.departureTime).getTime() - new Date(b.departureTime).getTime());
    }
  });

  readonly todayISO = new Date().toISOString().split('T')[0];

  readonly form = this.fb.group({
    origin: ['', Validators.required],
    destination: ['', Validators.required],
    departureDate: ['', [Validators.required, futureDateValidator]],
    passengers: [1, [Validators.required, Validators.min(1), Validators.max(9)]],
    cabinClass: ['Economy', Validators.required]
  }, { validators: originDestinationValidator });

  ngOnInit(): void {
    this.airportService.getAll().subscribe({
      next: airports => this.airports.set(airports),
      error: () => this.errorMessage.set('Failed to load airports. Is the backend running?')
    });
  }

  onSearch(): void {
    if (this.form.invalid) return;
    const v = this.form.value;
    this.loading.set(true);
    this.errorMessage.set(null);
    this.searchResponse.set(null);
    this.passengers.set(v.passengers!);

    this.flightService.search({
      origin: v.origin!,
      destination: v.destination!,
      departureDate: v.departureDate!,
      passengers: v.passengers!,
      cabinClass: v.cabinClass as any
    }).subscribe({
      next: response => {
        this.searchResponse.set(response);
        this.loading.set(false);
      },
      error: err => {
        this.loading.set(false);
        this.errorMessage.set(err?.error?.title ?? 'Search failed. Please try again.');
      }
    });
  }

  selectFlight(flight: FlightResult): void {
    const response = this.searchResponse()!;
    this.bookingService.pendingBooking.set({
      flight,
      passengers: this.passengers(),
      isInternational: response.isInternational
    });
    this.router.navigate(['/booking']);
  }

  onSortChange(event: Event): void {
    this.sortKey.set((event.target as HTMLSelectElement).value as SortKey);
  }
}
