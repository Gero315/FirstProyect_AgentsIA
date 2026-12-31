import { Component, OnInit, inject } from '@angular/core';
import { TICKET_STATUS_LABELS } from './models/ticket';
import { TicketService } from './services/ticket.service';

@Component({
  selector: 'app-root',
  imports: [],
  templateUrl: './app.html',
  styleUrl: './app.css',
})
export class App implements OnInit {
  protected readonly ticketService = inject(TicketService);
  protected readonly statusLabels = TICKET_STATUS_LABELS;

  ngOnInit(): void {
    this.ticketService.loadTickets();
  }
}
