using System;

namespace HelpDeskSolution.Core
{
    // Representa un ticket de soporte inmutable (Clean Code: Data Integrity)
    public class SupportTicket
    {
        public int Id { get; }
        public string CustomerName { get; }
        public string IssueDescription { get; }
        public DateTime CreatedAt { get; }
        public DateTime? ResolvedAt { get; private set; }

        public SupportTicket(int id, string customer, string issue)
        {
            Id = id;
            CustomerName = customer;
            IssueDescription = issue;
            CreatedAt = DateTime.Now;
            ResolvedAt = null;
        }

        public void MarkAsResolved()
        {
            ResolvedAt = DateTime.Now;
        }

        public override string ToString()
        {
            return $"[#{Id}] {CustomerName}: {IssueDescription}";
        }
    }
}