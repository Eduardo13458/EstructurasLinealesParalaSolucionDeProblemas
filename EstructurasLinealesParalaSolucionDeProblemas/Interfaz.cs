using System;
using HelpDeskSolution.Core;

namespace HelpDeskSolution.App
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== SISTEMA DE GESTIÓN DE SOPORTE TÉCNICO ===\n");

            // Instanciamos el servicio (Logic)
            HelpDeskService supportService = new HelpDeskService();

            // 1. Simulación: Llegan tickets (Enqueue)
            Console.WriteLine("--- Recepción de Tickets (Queue: FIFO) ---");
            LogTicketCreation(supportService, "Juan Perez", "Internet lento");
            LogTicketCreation(supportService, "Maria Lopez", "No enciende PC");
            LogTicketCreation(supportService, "Carlos Ruiz", "Olvido de contraseña");

            Console.WriteLine($"\nTickets en espera: {supportService.PendingCount}");

            // 2. Simulación: Atendiendo tickets (Dequeue)
            Console.WriteLine("\n--- Procesando Tickets ---");
            ProcessOne(supportService); // Debería ser Juan
            ProcessOne(supportService); // Debería ser Maria

            // 3. Simulación: Llega uno urgente mientras se trabaja
            LogTicketCreation(supportService, "Ana Villa", "Servidor Caído (Urgente)");

            ProcessOne(supportService); // Debería ser Carlos (FIFO respetado)

            // 4. Reporte final (List iteration)
            Console.WriteLine("\n--- Historial de Resoluciones (List) ---");
            var history = supportService.GetResolvedHistory();
            foreach (var ticket in history)
            {
                Console.WriteLine($"[RESUELTO] {ticket.ResolvedAt:HH:mm:ss} -> {ticket.CustomerName}: {ticket.IssueDescription}");
            }

            Console.ReadKey();
        }

        // Métodos auxiliares de UI para no ensuciar el Main
        static void LogTicketCreation(HelpDeskService service, string user, string issue)
        {
            var t = service.CreateTicket(user, issue);
            Console.WriteLine($"[NUEVO] Ticket #{t.Id} creado para {t.CustomerName}.");
        }

        static void ProcessOne(HelpDeskService service)
        {
            try
            {
                var t = service.ProcessNextTicket();
                Console.WriteLine($" -> Atendiendo a: {t.CustomerName} ({t.IssueDescription})... ¡Resuelto!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] {ex.Message}");
            }
        }
    }
}