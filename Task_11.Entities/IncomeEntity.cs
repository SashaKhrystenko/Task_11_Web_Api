using System;

namespace Task_11.Entities
{
    public class IncomeEntity
    {
        public Guid Id { get; set; }
        public DateOnly Date { get; set; }
        public string IncomeCategory { get; set; }
        public decimal Amount { get; set; }

        public IncomeCategoryEntity Category { get; set; }
    }
}
