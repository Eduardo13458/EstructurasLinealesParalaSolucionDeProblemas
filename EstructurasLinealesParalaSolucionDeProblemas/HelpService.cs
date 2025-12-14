using System;
using System.Collections.Generic;
using System.Linq;

namespace HelpDeskSolution.Core
{
    public class HelpDeskService
    {
        // ESTRUCTURA 1: COLA (QUEUE)
        // Justificación: Garantiza que los clientes sean atendidos en orden de llegada.
        private readonly Queue<SupportTicket> _pendingTickets;

        // ESTRUCTURA 2: LISTA (LIST)
        // Justificación: Permite almacenar un historial creciente y acceder a él para reportes.
        private readonly List<SupportTicket> _resolvedHistory;

        private int _nextTicketId = 1;

        public HelpDeskService()
        {
            _pendingTickets = new Queue<SupportTicket>();
            _resolvedHistory = new List<SupportTicket>();
        }

        public int PendingCount => _pendingTickets.Count;

        // Caso de Uso: Cliente reporta un problema
        public SupportTicket CreateTicket(string customer, string issue)
        {
            if (string.IsNullOrWhiteSpace(customer) || string.IsNullOrWhiteSpace(issue))
                throw new ArgumentException("Customer name and issue description are required.");

            var newTicket = new SupportTicket(_nextTicketId++, customer, issue);

            // Linear Structure Operation: Enqueue
            _pendingTickets.Enqueue(newTicket);

            return newTicket;
        }

        // Caso de Uso: Agente atiende al siguiente cliente
        public SupportTicket ProcessNextTicket()
        {
            // Linear Structure Operation: Is Empty Check
            if (_pendingTickets.Count == 0)
            {
                throw new InvalidOperationException("No pending tickets to process.");
            }

            // Linear Structure Operation: Dequeue (FIFO)
            SupportTicket ticket = _pendingTickets.Dequeue();

            // Lógica de negocio
            ticket.MarkAsResolved();

            // Linear Structure Operation: Add to List
            _resolvedHistory.Add(ticket);

            return ticket; // Retornamos el objeto para que la UI decida qué mostrar
        }

        // Caso de Uso: Gerente pide reporte del día
        public IEnumerable<SupportTicket> GetResolvedHistory()
        {
            // Retornamos una copia o interfaz para proteger la lista interna
            return _resolvedHistory.ToList();
        }

        public SupportTicket PeekNextTicket()
        {
            if (_pendingTickets.Count == 0) return null;
            return _pendingTickets.Peek();
        }
    }
}
