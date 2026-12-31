import { HttpClient } from '@angular/common/http';
import { Injectable, inject, signal } from '@angular/core';
import { Observable, tap } from 'rxjs';
import { CreateTicketRequest, Ticket } from '../models/ticket';

@Injectable({ providedIn: 'root' })
export class TicketService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = '/api/tickets';

  private readonly ticketsState = signal<Ticket[]>([]);
  private readonly loadingState = signal(false);
  private readonly errorState = signal<string | null>(null);

  readonly tickets = this.ticketsState.asReadonly();
  readonly loading = this.loadingState.asReadonly();
  readonly error = this.errorState.asReadonly();

  loadTickets(): void {
    this.loadingState.set(true);
    this.errorState.set(null);

    this.http.get<Ticket[]>(this.apiUrl).subscribe({
      next: (tickets) => {
        this.ticketsState.set(tickets);
        this.loadingState.set(false);
      },
      error: () => {
        this.errorState.set('No se pudieron cargar los tickets. Intentá nuevamente.');
        this.loadingState.set(false);
      },
    });
  }

  createTicket(request: CreateTicketRequest): Observable<Ticket> {
    return this.http.post<Ticket>(this.apiUrl, request).pipe(
      tap((ticket) => {
        this.errorState.set(null);
        this.ticketsState.update((tickets) => [ticket, ...tickets]);
      }),
    );
  }
}
