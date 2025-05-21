using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using Task_11.Models;
using Task_11.Services.Interfaces;

namespace Task_11.Controllers
{
    [Route("expenses")]
    [ApiController]
    public class ExpenseController : ControllerBase
    {
        private readonly IExpenseService _expenseService;

        public ExpenseController(IExpenseService expenseService)
        {
            if (expenseService == null)
            {
                throw new ArgumentNullException(nameof(expenseService), $"{nameof(expenseService)} is null.");
            }

            _expenseService = expenseService;
        }

        /// <summary>
        /// Retrieves all expenses.
        /// </summary>
        /// <returns>A list of expense records.</returns>
        /// <response code="200">Returns the list of expenses.</response>
        [HttpGet("get-all-expenses")]
        public IReadOnlyList<ExpenseModel> GetAllExpenses()
        {
            return _expenseService.GetAll();
        }

        /// <summary>
        /// Adds a new expense.
        /// </summary>
        /// <param name="model">The expense model to add.</param>
        /// <returns>A success message if the expense was added.</returns>
        /// <response code="200">The expense was successfully added.</response>
        /// <response code="400">The model is null or invalid.</response>
        [HttpPost("add-expense")]
        public IActionResult AddExpense([FromForm] ExpenseModel model)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model), $"{nameof(model)} is null.");
            }

            _expenseService.Add(model);

            return Ok("Expense was added.");
        }

        /// <summary>
        /// Updates an existing expense.
        /// </summary>
        /// <param name="model">The updated expense model.</param>
        /// <returns>A success message if the expense was updated.</returns>
        /// <response code="200">The expense was successfully updated.</response>
        /// <response code="400">The model is null or invalid.</response>
        [HttpPatch("update-expense")]
        public IActionResult UpdateExpense([FromBody] ExpenseModel model)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model), $"{nameof(model)} is null.");
            }

            _expenseService.Update(model);

            return Ok("Expense was updated.");
        }

        /// <summary>
        /// Deletes an expense.
        /// </summary>
        /// <param name="model">The expense model to delete.</param>
        /// <returns>A success message if the expense was deleted.</returns>
        /// <response code="200">The expense was successfully deleted.</response>
        /// <response code="400">The model is null or invalid.</response>
        [HttpDelete("delete-expense")]
        public IActionResult DeleteExpense([FromBody] ExpenseModel model)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model), $"{nameof(model)} is null.");
            }

            _expenseService.Delete(model);

            return Ok("Expense was deleted.");
        }
    }
}
