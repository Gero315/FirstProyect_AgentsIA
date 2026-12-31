import { signal } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Subject, of, throwError } from 'rxjs';
import { App } from './app';
import { Ticket } from './models/ticket';
import { TicketService } from './services/ticket.service';

describe('App', () => {
  const tickets = signal<Ticket[]>([]);
  const loading = signal(false);
  const error = signal<string | null>(null);
  const loadTickets = vi.fn();
  const createTicket = vi.fn();
  const fakeTicketService = {
    tickets: tickets.asReadonly(),
    loading: loading.asReadonly(),
    error: error.asReadonly(),
    loadTickets,
    createTicket,
  };

  const newTicket: Ticket = {
    id: 1,
    title: 'Título nuevo',
    description: 'Descripción nueva',
    status: 'New',
    createdAt: '2026-12-31T00:00:00Z',
    updatedAt: '2026-12-31T00:00:00Z',
  };

  beforeEach(async () => {
    tickets.set([]);
    loading.set(false);
    error.set(null);
    loadTickets.mockClear();
    createTicket.mockReset();

    await TestBed.configureTestingModule({
      imports: [App],
      providers: [{ provide: TicketService, useValue: fakeTicketService }],
    }).compileComponents();
  });

  function setFieldValue(fixture: ComponentFixture<App>, selector: string, value: string): void {
    const field = fixture.nativeElement.querySelector(selector) as HTMLInputElement | HTMLTextAreaElement;
    field.value = value;
    field.dispatchEvent(new Event('input'));
    fixture.detectChanges();
  }

  function submitForm(fixture: ComponentFixture<App>): void {
    const form = fixture.nativeElement.querySelector('form') as HTMLFormElement;
    form.dispatchEvent(new Event('submit'));
    fixture.detectChanges();
  }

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

  it('should not call the API and should show errors when the form is empty', () => {
    const fixture = TestBed.createComponent(App);
    fixture.detectChanges();

    submitForm(fixture);

    expect(createTicket).not.toHaveBeenCalled();
    expect(fixture.nativeElement.textContent).toContain('El título es obligatorio.');
    expect(fixture.nativeElement.textContent).toContain('La descripción es obligatoria.');
  });

  it('should reject whitespace-only values', () => {
    const fixture = TestBed.createComponent(App);
    fixture.detectChanges();

    setFieldValue(fixture, '#title', '   ');
    setFieldValue(fixture, '#description', '   ');
    submitForm(fixture);

    expect(createTicket).not.toHaveBeenCalled();
    expect(fixture.nativeElement.textContent).toContain('El título es obligatorio.');
    expect(fixture.nativeElement.textContent).toContain('La descripción es obligatoria.');
  });

  it('should reject titles with only numbers or symbols', () => {
    const fixture = TestBed.createComponent(App);
    fixture.detectChanges();
    createTicket.mockReturnValue(of(newTicket));

    setFieldValue(fixture, '#title', '001');
    setFieldValue(fixture, '#description', 'Descripción válida');
    submitForm(fixture);

    expect(createTicket).not.toHaveBeenCalled();
    expect(fixture.nativeElement.textContent).toContain(
      'El título debe contener al menos una letra.',
    );

    setFieldValue(fixture, '#title', '@@@');
    submitForm(fixture);

    expect(createTicket).not.toHaveBeenCalled();
    expect(fixture.nativeElement.textContent).toContain(
      'El título debe contener al menos una letra.',
    );
  });

  it('should reject descriptions with only numbers or symbols', () => {
    const fixture = TestBed.createComponent(App);
    fixture.detectChanges();

    setFieldValue(fixture, '#title', 'Título válido');
    setFieldValue(fixture, '#description', '12345');
    submitForm(fixture);

    expect(createTicket).not.toHaveBeenCalled();
    expect(fixture.nativeElement.textContent).toContain(
      'La descripción debe contener al menos una letra.',
    );
  });

  it('should accept texts with letters, numbers and symbols', () => {
    createTicket.mockReturnValue(of(newTicket));
    const fixture = TestBed.createComponent(App);
    fixture.detectChanges();

    setFieldValue(fixture, '#title', 'Error 001 @soporte');
    setFieldValue(fixture, '#description', 'Revisar caso #42 (urgente)');
    submitForm(fixture);

    expect(createTicket).toHaveBeenCalledWith({
      title: 'Error 001 @soporte',
      description: 'Revisar caso #42 (urgente)',
    });
  });

  it('should reject values over the backend limits', () => {
    const fixture = TestBed.createComponent(App);
    fixture.detectChanges();

    setFieldValue(fixture, '#title', 'a'.repeat(121));
    setFieldValue(fixture, '#description', 'b'.repeat(2001));
    submitForm(fixture);

    expect(createTicket).not.toHaveBeenCalled();
    expect(fixture.nativeElement.textContent).toContain(
      'El título no puede superar los 120 caracteres.',
    );
    expect(fixture.nativeElement.textContent).toContain(
      'La descripción no puede superar los 2000 caracteres.',
    );
  });

  it('should disable the button while saving, send trimmed values and reset the form', () => {
    const response = new Subject<Ticket>();
    createTicket.mockReturnValue(response.asObservable());
    const fixture = TestBed.createComponent(App);
    fixture.detectChanges();

    setFieldValue(fixture, '#title', '  Título nuevo  ');
    setFieldValue(fixture, '#description', '  Descripción nueva  ');
    submitForm(fixture);

    expect(createTicket).toHaveBeenCalledWith({
      title: 'Título nuevo',
      description: 'Descripción nueva',
    });

    const button = fixture.nativeElement.querySelector('button[type="submit"]') as HTMLButtonElement;
    expect(button.disabled).toBe(true);
    expect(button.textContent).toContain('Guardando…');

    response.next(newTicket);
    response.complete();
    fixture.detectChanges();

    expect(button.disabled).toBe(false);
    expect((fixture.nativeElement.querySelector('#title') as HTMLInputElement).value).toBe('');
    expect(
      (fixture.nativeElement.querySelector('#description') as HTMLTextAreaElement).value,
    ).toBe('');
  });

  it('should keep the form values and show an error when creation fails', () => {
    createTicket.mockReturnValue(throwError(() => new Error('fallo')));
    const fixture = TestBed.createComponent(App);
    fixture.detectChanges();

    setFieldValue(fixture, '#title', 'Título nuevo');
    setFieldValue(fixture, '#description', 'Descripción nueva');
    submitForm(fixture);

    expect(fixture.nativeElement.textContent).toContain(
      'No se pudo crear el ticket. Intentá nuevamente.',
    );
    expect((fixture.nativeElement.querySelector('#title') as HTMLInputElement).value).toBe(
      'Título nuevo',
    );
    const button = fixture.nativeElement.querySelector('button[type="submit"]') as HTMLButtonElement;
    expect(button.disabled).toBe(false);
  });
});
