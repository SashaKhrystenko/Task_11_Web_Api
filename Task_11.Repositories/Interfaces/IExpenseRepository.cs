using System;
using System.Collections.Generic;
using Task_11.Entities;

namespace Task_11.Repositories.Interfaces
{
    public interface IExpenseRepository
    {
        public IReadOnlyList<ExpenseEntity> GetAll();
        public IReadOnlyList<ExpenseEntity> Find(Func<ExpenseEntity, bool> func);
        public void Add(ExpenseEntity expense);
        public void Update(ExpenseEntity expense);
        public void Delete(ExpenseEntity expense);
    }
}
