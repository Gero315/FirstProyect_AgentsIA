export type TicketStatus = 'New' | 'InProgress' | 'Resolved' | 'Closed';

export interface Ticket {
  id: number;
  title: string;
  description: string;
  status: TicketStatus;
  createdAt: string;
  updatedAt: string;
}

export interface CreateTicketRequest {
  title: string;
  description: string;
}

export const TICKET_STATUS_LABELS: Record<TicketStatus, string> = {
  New: 'Nuevo',
  InProgress: 'En progreso',
  Resolved: 'Resuelto',
  Closed: 'Cerrado',
};
