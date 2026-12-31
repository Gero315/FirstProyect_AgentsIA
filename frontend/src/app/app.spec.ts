import { signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { App } from './app';
import { Ticket } from './models/ticket';
import { TicketService } from './services/ticket.service';

describe('App', () => {
  const tickets = signal<Ticket[]>([]);
  const loading = signal(false);
  const error = signal<string | null>(null);
  const loadTickets = vi.fn();
  const fakeTicketService = {
    tickets: tickets.asReadonly(),
    loading: loading.asReadonly(),
    error: error.asReadonly(),
    loadTickets,
  };

  beforeEach(async () => {
    tickets.set([]);
    loading.set(false);
    error.set(null);
    loadTickets.mockClear();

    await TestBed.configureTestingModule({
      imports: [App],
      providers: [{ provide: TicketService, useValue: fakeTicketService }],
    }).compileComponents();
  });

  it('should create the app and load tickets', () => {
    const fixture = TestBed.createComponent(App);
    fixture.detectChanges();

    expect(fixture.componentInstance).toBeTruthy();
    expect(loadTickets).toHaveBeenCalled();
  });

  it('should render the heading and the empty state', async () => {
    const fixture = TestBed.createComponent(App);
    await fixture.whenStable();
    const compiled = fixture.nativeElement as HTMLElement;

    expect(compiled.querySelector('h1')?.textContent).toContain('Tickets de soporte');
    expect(compiled.textContent).toContain('No hay tickets todavía.');
  });
});
