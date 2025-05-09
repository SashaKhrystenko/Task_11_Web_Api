using System;
using System.Collections.Generic;
using Task_11.Entities;
using Task_11.Models;
using Task_11.Repositories.Interfaces;
using Task_11.Services.Interfaces;
using Task_11.Services.Mappers;

namespace Task_11.Services
{
    public class ExpenseCategoryService : IExpenseCategoryService
    {
        private readonly IExpenseCategoryRepository _expenseCategoryRepository;

        private readonly ExpenseCategoryMapper _expenseCategoryMapper;

        public ExpenseCategoryService(IExpenseCategoryRepository expenseCategoryRepository)
        {
            if (expenseCategoryRepository == null)
            {
                throw new ArgumentNullException(nameof(expenseCategoryRepository), $"{nameof(expenseCategoryRepository)} is null.");
            }

            _expenseCategoryRepository = expenseCategoryRepository;
            _expenseCategoryMapper = new ExpenseCategoryMapper();
        }

        public IReadOnlyList<ExpenseCategoryModel> GetAll()
        {
            return _expenseCategoryMapper.GetModels(_expenseCategoryRepository.GetAll());
        }

        public void Add(ExpenseCategoryModel expenseCategoryModel)
        {
            if (expenseCategoryModel == null)
            {
                throw new ArgumentNullException(nameof(expenseCategoryModel), $"{nameof(expenseCategoryModel)} is null.");
            }

            _expenseCategoryRepository.Add(_expenseCategoryMapper.GetEntity(expenseCategoryModel));
        }

        public void Delete(ExpenseCategoryModel expenseCategoryModel)
        {
            if (expenseCategoryModel == null)
            {
                throw new ArgumentNullException(nameof(expenseCategoryModel), $"{nameof(expenseCategoryModel)} is null.");
            }

            ExpenseCategoryEntity expenseCategoryEntity = _expenseCategoryRepository.FirstOrDefault(entity => entity.Id == expenseCategoryModel.Id);

            if (expenseCategoryEntity == null)
            {
                throw new ArgumentException($"Expense category '{expenseCategoryModel.Name}' doesn't exist.", nameof(expenseCategoryModel)); //TODO: замінити на підходяще виключення
            }

            _expenseCategoryRepository.Delete(expenseCategoryEntity);
        }

        public void Update(ExpenseCategoryModel expenseCategoryModel)
        {
            if (expenseCategoryModel == null)
            {
                throw new ArgumentNullException(nameof(expenseCategoryModel), $"{nameof(expenseCategoryModel)} is null.");
            }

            ExpenseCategoryEntity expenseCategoryEntity = _expenseCategoryRepository.FirstOrDefault(entity => entity.Id == expenseCategoryModel.Id);

            if (expenseCategoryEntity == null)
            {
                throw new ArgumentException($"Expense category '{expenseCategoryModel.Name}' doesn't exist.", nameof(expenseCategoryModel)); //TODO: замінити на підходяще виключення
            }

            expenseCategoryEntity.Name = expenseCategoryModel.Name;

            _expenseCategoryRepository.Update(expenseCategoryEntity);
        }
    }
}
