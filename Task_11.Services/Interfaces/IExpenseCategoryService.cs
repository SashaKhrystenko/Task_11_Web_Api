using System;
using System.Collections.Generic;
using Task_11.Models;

namespace Task_11.Services.Interfaces
{
    public interface IExpenseCategoryService
    {
        public IReadOnlyList<ExpenseCategoryModel> GetAll();
        public ExpenseCategoryModel GetByIdOrDefault(Guid id);
        public bool Exist(string categoryName);
        public void Add(ExpenseCategoryModel expenseCategoryModel);
        public void Update(ExpenseCategoryModel expenseCategoryModel);
        public void Delete(ExpenseCategoryModel expenseCategoryModel);
    }
}
