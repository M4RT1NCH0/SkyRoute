import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, shareReplay } from 'rxjs';
import { Airport } from '../models/airport.model';

@Injectable({ providedIn: 'root' })
export class AirportService {
  private readonly http = inject(HttpClient);
  private readonly airports$ = this.http
    .get<Airport[]>('/api/airports')
    .pipe(shareReplay(1));

  getAll(): Observable<Airport[]> {
    return this.airports$;
  }
}
