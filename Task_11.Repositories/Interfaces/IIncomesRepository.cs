using System;
using System.Collections.Generic;
using Task_11.Entities;

namespace Task_11.Repositories.Interfaces
{
    public interface IIncomesRepository
    {
        public IReadOnlyList<IncomeEntity> GetAll();
        public IReadOnlyList<IncomeEntity> Find(Func<IncomeEntity, bool> func);
        public void Add(IncomeEntity income);
        public void Update(IncomeEntity income);
        public void Delete(IncomeEntity income);
    }
}
