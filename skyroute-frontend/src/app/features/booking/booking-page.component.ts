import { Component, OnInit, inject } from '@angular/core';
import { Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import {
  ReactiveFormsModule,
  FormBuilder,
  Validators,
  AbstractControl,
  ValidationErrors
} from '@angular/forms';
import { BookingService } from '../../core/services/booking.service';
import { BookingState, DocumentType } from '../../core/models/booking.model';
import { DurationPipe } from '../../shared/pipes/duration.pipe';
import { MoneyPipe } from '../../shared/pipes/money.pipe';

// International: alphanumeric 6-9 chars (passport)
const PASSPORT_REGEX = /^[A-Z0-9]{6,9}$/i;
// Domestic: numeric 7-10 digits (national ID)
const NATIONAL_ID_REGEX = /^\d{7,10}$/;

function passportValidator(control: AbstractControl): ValidationErrors | null {
  if (!control.value) return null;
  return PASSPORT_REGEX.test(control.value) ? null : { invalidPassport: true };
}

function nationalIdValidator(control: AbstractControl): ValidationErrors | null {
  if (!control.value) return null;
  return NATIONAL_ID_REGEX.test(control.value) ? null : { invalidNationalId: true };
}

@Component({
  selector: 'app-booking-page',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, DurationPipe, MoneyPipe],
  templateUrl: './booking-page.component.html',
  styleUrl: './booking-page.component.scss'
})
export class BookingPageComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly bookingService = inject(BookingService);
  private readonly router = inject(Router);

  booking!: BookingState;
  submitting = false;
  errorMessage: string | null = null;

  readonly form = this.fb.group({
    fullName: ['', [Validators.required, Validators.minLength(2)]],
    email: ['', [Validators.required, Validators.email]],
    documentNumber: ['', Validators.required]
  });

  get isInternational(): boolean { return this.booking?.isInternational ?? false; }
  get documentLabel(): string { return this.isInternational ? 'Passport Number' : 'National ID'; }
  get documentType(): DocumentType { return this.isInternational ? 'Passport' : 'NationalId'; }

  ngOnInit(): void {
    const pending = this.bookingService.pendingBooking();
    if (!pending) {
      this.router.navigate(['/search']);
      return;
    }
    this.booking = pending;
    this.applyDocumentValidator();
  }

  private applyDocumentValidator(): void {
    const docControl = this.form.get('documentNumber')!;
    docControl.clearValidators();
    docControl.setValidators([
      Validators.required,
      this.isInternational ? passportValidator : nationalIdValidator
    ]);
    docControl.updateValueAndValidity();
  }

  get docError(): string | null {
    const ctrl = this.form.get('documentNumber');
    if (!ctrl?.touched || ctrl.valid) return null;
    if (ctrl.errors?.['required']) return `${this.documentLabel} is required.`;
    if (ctrl.errors?.['invalidPassport'])
      return 'Passport must be 6–9 alphanumeric characters.';
    if (ctrl.errors?.['invalidNationalId'])
      return 'National ID must be 7–10 digits.';
    return null;
  }

  onSubmit(): void {
    if (this.form.invalid) return;
    const v = this.form.value;
    this.submitting = true;
    this.errorMessage = null;

    const { flight, passengers } = this.booking;

    this.bookingService.createBooking({
      flight: {
        provider: flight.provider,
        flightNumber: flight.flightNumber,
        origin: flight.origin,
        destination: flight.destination,
        departureTime: flight.departureTime,
        arrivalTime: flight.arrivalTime,
        cabinClass: flight.cabinClass,
        pricePerPassenger: flight.pricePerPassenger
      },
      passengerCount: passengers,
      passengers: [{
        fullName: v.fullName!,
        email: v.email!,
        documentNumber: v.documentNumber!,
        documentType: this.documentType
      }]
    }).subscribe({
      next: confirmation => {
        this.bookingService.lastConfirmation.set(confirmation);
        this.router.navigate(['/confirmation']);
      },
      error: err => {
        this.submitting = false;
        this.errorMessage = err?.error?.title ?? 'Booking failed. Please try again.';
      }
    });
  }

  goBack(): void {
    this.router.navigate(['/search']);
  }
}
