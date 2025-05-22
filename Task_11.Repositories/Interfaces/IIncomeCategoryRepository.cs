using System;
using System.Collections.Generic;
using Task_11.Entities;

namespace Task_11.Repositories.Interfaces
{
    public interface IIncomeCategoryRepository
    {
        public IReadOnlyList<IncomeCategoryEntity> GetAll();
        public IncomeCategoryEntity FirstOrDefault(Func<IncomeCategoryEntity, bool> predicate);
        public void Add(IncomeCategoryEntity incomeCategory);
        public void Update(IncomeCategoryEntity incomeCategory);
        public void Delete(IncomeCategoryEntity incomeCategory);
    }
}
