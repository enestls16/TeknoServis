using System;

namespace TeknoServis.Application.DTOs
{
    public class CreateServiceTransactionDto
    {
        public int ServiceRequestId { get; set; }

        public string Description { get; set; }

        public decimal Price { get; set; }

        public DateTime TransactionDate { get; set; }
            = DateTime.Now;
    }
}