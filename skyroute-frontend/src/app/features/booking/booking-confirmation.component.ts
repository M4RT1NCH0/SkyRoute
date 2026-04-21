import { Component, OnInit, inject } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { CommonModule } from '@angular/common';
import { BookingService } from '../../core/services/booking.service';
import { BookingConfirmation } from '../../core/models/booking.model';
import { MoneyPipe } from '../../shared/pipes/money.pipe';

@Component({
  selector: 'app-booking-confirmation',
  standalone: true,
  imports: [CommonModule, RouterLink, MoneyPipe],
  templateUrl: './booking-confirmation.component.html',
  styleUrl: './booking-confirmation.component.scss'
})
export class BookingConfirmationComponent implements OnInit {
  private readonly bookingService = inject(BookingService);
  private readonly router = inject(Router);

  confirmation: BookingConfirmation | null = null;

  ngOnInit(): void {
    const conf = this.bookingService.lastConfirmation();
    if (!conf) {
      this.router.navigate(['/search']);
      return;
    }
    this.confirmation = conf;
  }
}
