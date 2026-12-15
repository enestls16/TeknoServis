
using System;

namespace TeknoServis.Application.DTOs
{
    public class ServiceTransactionDto
    {
        public int Id { get; set; }

        public string Description { get; set; }

        public decimal Price { get; set; }

        public DateTime TransactionDate { get; set; }

        public string? PreviousStatus { get; set; }

        public string? NewStatus { get; set; }
    }
}
