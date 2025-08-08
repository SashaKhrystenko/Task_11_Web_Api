using System;
using System.Collections.Generic;
using Task_11.Models;

namespace Task_11.Services.Interfaces
{
    public interface IIncomeCategoryService
    {
        public IReadOnlyList<IncomeCategoryModel> GetAll();
        public IncomeCategoryModel GetByIdOrDefault(Guid id);
        public bool Exist(string categoryName);
        public void Add(IncomeCategoryModel incomeCategoryModel);
        public void Update(IncomeCategoryModel incomeCategoryModel);
        public void Delete(IncomeCategoryModel incomeCategoryModel);
    }
}
