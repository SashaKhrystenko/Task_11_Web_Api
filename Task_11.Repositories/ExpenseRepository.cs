using System;
using System.Collections.Generic;
using System.Linq;
using Task_11.Databases.Interfaces;
using Task_11.Entities;
using Task_11.Repositories.Interfaces;

namespace Task_11.Repositories
{
    public class ExpenseRepository : IExpenseRepository
    {
        private readonly ISelfFinanceDbContext _selfFinanceDbContext;

        public ExpenseRepository(ISelfFinanceDbContext selfFinanceDbContext)
        {
            if (selfFinanceDbContext == null)
            {
                throw new ArgumentNullException(nameof(selfFinanceDbContext), $"{nameof(selfFinanceDbContext)} is null.");
            }

            _selfFinanceDbContext = selfFinanceDbContext;
        }

        public IReadOnlyList<ExpenseEntity> GetAll()
        {
            return _selfFinanceDbContext.Expenses.ToArray();
        }

        public IReadOnlyList<ExpenseEntity> Find(Func<ExpenseEntity, bool> func)
        {
            if (func == null)
            {
                throw new ArgumentNullException(nameof(func), $"{nameof(func)} is null.");
            }

            return _selfFinanceDbContext.Expenses.Where(func).ToArray();
        }

        public void Add(ExpenseEntity expense)
        {
            if (expense == null)
            {
                throw new ArgumentNullException(nameof(expense), $"{nameof(expense)} is null.");
            }

            _selfFinanceDbContext.Expenses.Add(expense);
            _selfFinanceDbContext.SaveChanges();
        }

        public void Delete(ExpenseEntity expense)
        {
            if (expense == null)
            {
                throw new ArgumentNullException(nameof(expense), $"{nameof(expense)} is null.");
            }

            _selfFinanceDbContext.Expenses.Remove(expense);
            _selfFinanceDbContext.SaveChanges();
        }

        public void Update(ExpenseEntity expense)
        {
            if (expense == null)
            {
                throw new ArgumentNullException(nameof(expense), $"{nameof(expense)} is null.");
            }

            _selfFinanceDbContext.Expenses.Update(expense);
            _selfFinanceDbContext.SaveChanges();
        }
    }
}
