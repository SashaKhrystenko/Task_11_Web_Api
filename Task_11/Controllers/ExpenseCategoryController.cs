using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using Task_11.Models;
using Task_11.Services.Interfaces;

namespace Task_11.Controllers
{
    [Route("expense-categories")]
    public class ExpenseCategoryController : ControllerBase
    {
        private readonly IExpenseCategoryService _expenseCategoryService;

        public ExpenseCategoryController(IExpenseCategoryService expenseCategoryService)
        {
            if (expenseCategoryService == null)
            {
                throw new ArgumentNullException(nameof(expenseCategoryService), $"{nameof(expenseCategoryService)} is null.");
            }

            _expenseCategoryService = expenseCategoryService;
        }

        [HttpGet("get-all-expense-categories")]
        public IReadOnlyList<ExpenseCategoryModel> GetAllExpenseCategories()
        {
            return _expenseCategoryService.GetAll();
        }

        [HttpPost("add-expense-category")]
        public IActionResult AddExpenseCategory([FromForm] ExpenseCategoryModel model)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model), $"{nameof(model)} is null.");
            }

            _expenseCategoryService.Add(model);

            return Ok("Expense category was added");
        }

        [HttpPatch("update-expense-category")]
        public IActionResult UpdateExpenseCategory([FromBody] ExpenseCategoryModel model)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model), $"{nameof(model)} is null.");
            }

            _expenseCategoryService.Update(model);

            return Ok("Expense category was updated");
        }

        [HttpDelete("delete-expense-category")]
        public IActionResult DeleteExpenseCategory([FromBody] ExpenseCategoryModel model)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model), $"{nameof(model)} is null.");
            }

            _expenseCategoryService.Delete(model);

            return Ok("Expense category was deleted");
        }
    }
}
