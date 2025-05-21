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

        /// <summary>
        /// Retrieves all expense categories.
        /// </summary>
        /// <returns>A list of expense categories.</returns>
        /// <response code="200">Returns the list of expense categories.</response>
        [HttpGet("get-all-expense-categories")]
        public IReadOnlyList<ExpenseCategoryModel> GetAllExpenseCategories()
        {
            return _expenseCategoryService.GetAll();
        }

        /// <summary>
        /// Adds a new expense category.
        /// </summary>
        /// <param name="model">The expense category model to add.</param>
        /// <returns>A success message if the category was added.</returns>
        /// <response code="200">The expense category was successfully added.</response>
        /// <response code="400">The model is null or invalid.</response>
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

        /// <summary>
        /// Updates an existing expense category.
        /// </summary>
        /// <param name="model">The updated expense category model.</param>
        /// <returns>A success message if the category was updated.</returns>
        /// <response code="200">The expense category was successfully updated.</response>
        /// <response code="400">The model is null or invalid.</response>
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

        /// <summary>
        /// Deletes an expense category.
        /// </summary>
        /// <param name="model">The expense category model to delete.</param>
        /// <returns>A success message if the category was deleted.</returns>
        /// <response code="200">The expense category was successfully deleted.</response>
        /// <response code="400">The model is null or invalid.</response>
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
