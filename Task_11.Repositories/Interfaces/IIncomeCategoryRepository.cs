using System.Collections.Generic;
using Task_11.Entities;

namespace Task_11.Repositories.Interfaces
{
    public interface IIncomeCategoryRepository
    {
        public IReadOnlyList<IncomeCategoryEntity> GetAll();
        public void Add(IncomeCategoryEntity incomeCategory);
        public void Update(IncomeCategoryEntity incomeCategory);
        public void Delete(IncomeCategoryEntity incomeCategory);
    }
}
