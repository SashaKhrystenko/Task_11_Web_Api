using System;

namespace Task_11.Entities
{
    public class ExpenseEntity
    {
        public Guid Id { get; set; }
        public DateOnly Date { get; set; }
        public string ExpenseCategory { get; set; }
        public decimal Amount { get; set; }

        public ExpenseCategoryEntity Category { get; set; }
    }
}
