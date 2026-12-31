import { Component, OnInit, inject, signal } from '@angular/core';
import {
  AbstractControl,
  NonNullableFormBuilder,
  ReactiveFormsModule,
  ValidationErrors,
  Validators,
} from '@angular/forms';
import { TICKET_STATUS_LABELS } from './models/ticket';
import { TicketService } from './services/ticket.service';

function requiredText(control: AbstractControl): ValidationErrors | null {
  const value: unknown = control.value;
  return typeof value === 'string' && value.trim().length > 0 ? null : { required: true };
}

function containsLetter(control: AbstractControl): ValidationErrors | null {
  const value: unknown = control.value;
  return typeof value === 'string' && /\p{L}/u.test(value) ? null : { containsLetter: true };
}

@Component({
  selector: 'app-root',
  imports: [ReactiveFormsModule],
  templateUrl: './app.html',
  styleUrl: './app.css',
})
export class App implements OnInit {
  private readonly formBuilder = inject(NonNullableFormBuilder);
  protected readonly ticketService = inject(TicketService);
  protected readonly statusLabels = TICKET_STATUS_LABELS;

  protected readonly ticketForm = this.formBuilder.group({
    title: ['', [requiredText, Validators.maxLength(120), containsLetter]],
    description: ['', [requiredText, Validators.maxLength(2000), containsLetter]],
  });

  protected readonly saving = signal(false);
  protected readonly submitError = signal<string | null>(null);

  ngOnInit(): void {
    this.ticketService.loadTickets();
  }

  protected onSubmit(): void {
    this.ticketForm.markAllAsTouched();
    if (this.ticketForm.invalid || this.saving()) {
      return;
    }

    const { title, description } = this.ticketForm.getRawValue();
    this.saving.set(true);
    this.submitError.set(null);

    this.ticketService
      .createTicket({ title: title.trim(), description: description.trim() })
      .subscribe({
        next: () => {
          this.ticketForm.reset();
          this.saving.set(false);
        },
        error: () => {
          this.submitError.set('No se pudo crear el ticket. Intentá nuevamente.');
          this.saving.set(false);
        },
      });
  }
}
