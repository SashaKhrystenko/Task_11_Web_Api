using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using Task_11.Enums.SortFiters;
using Task_11.Models;
using Task_11.Services.Interfaces;

namespace Task_11.Controllers
{
    [Route("expenses")]
    [ApiController]
    [Authorize]
    public class ExpenseController : ControllerBase
    {
        private readonly IExpenseService _expenseService;
        private readonly IExpenseCategoryService _expenseCategoryService;

        public ExpenseController(IExpenseService expenseService, IExpenseCategoryService expenseCategoryService)
        {
            if (expenseService == null)
            {
                throw new ArgumentNullException(nameof(expenseService), $"{nameof(expenseService)} is null.");
            }

            if (expenseCategoryService == null)
            {
                throw new ArgumentNullException(nameof(expenseCategoryService), $"{nameof(expenseCategoryService)} is null.");
            }

            _expenseService = expenseService;
            _expenseCategoryService = expenseCategoryService;
        }

        /// <summary>
        /// Retrieves all expenses.
        /// </summary>
        /// <returns>A list of expense records.</returns>
        /// <response code="200">Returns the list of expenses.</response>
        /// <response code="401">Client isn't authorized.</response>
        /// <response code="500">Internal server error.</response>
        [ProducesResponseType(typeof(IReadOnlyList<ExpenseModel>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpGet("get-all-expenses")]
        public IActionResult GetAllExpenses()
        {
            return Ok(_expenseService.GetAll());
        }

        /// <summary>
        /// Retrieves sorted expenses.
        /// </summary>
        /// <returns>A list of sorted of expense records.</returns>
        /// <response code="200">Returns the list of sorted expenses.</response>
        /// <response code="401">Client isn't authorized.</response>
        /// <response code="500">Internal server error.</response>
        [ProducesResponseType(typeof(IReadOnlyList<ExpenseModel>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpGet("get-sorted-expenses")]
        public IActionResult GetSortedExpenses(ExpenseFilter expenseFilter, bool byDescending)
        {
            IReadOnlyList<ExpenseModel> expenses = _expenseService.GetAll();

            IEnumerable<ExpenseModel> sortedExpenses = expenseFilter switch
            {
                ExpenseFilter.None => expenses,
                ExpenseFilter.Date => expenses.OrderBy(expense => expense.Date),
                ExpenseFilter.Category => expenses.OrderBy(expense => expense.Category),
                ExpenseFilter.Amount => expenses.OrderBy(expense => expense.Amount),
                _ => throw new NotImplementedException()
            };

            if (byDescending)
            {
                return Ok(sortedExpenses.Reverse());
            }

            return Ok(sortedExpenses);
        }

        /// <summary>
        /// Retrieves expense by id.
        /// </summary>
        /// <returns>Returns expense by id.</returns>
        /// <response code="200">Returns expense by id.</response>
        /// <response code="400">Expense with that id doesn't exist.</response>
        /// <response code="401">Client isn't authorized.</response>
        /// <response code="500">Internal server error.</response>
        [ProducesResponseType(typeof(ExpenseModel), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpGet("get-expense-by-id")]
        public IActionResult GetExpenseById(Guid id)
        {
            ExpenseModel expense = _expenseService.GetByIdOrDefault(id);

            if (expense == null)
            {
                return BadRequest($"Expense with '{id}' id doesn't exist.");
            }

            return Ok(expense);
        }

        /// <summary>
        /// Adds a new expense.
        /// </summary>
        /// <param name="category">The expense category.</param>
        /// <param name="amount">The amount of spent monney.</param>
        /// <returns>A success message if the expense was added.</returns>
        /// <response code="200">The expense was successfully added.</response>
        /// <response code="400">Entered invalid data.</response>
        /// <response code="401">Client isn't authorized.</response>
        /// <response code="500">Internal server error.</response>
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpPost("add-expense")]
        public IActionResult AddExpense([FromForm] string category, [FromForm] decimal amount)
        {
            if (string.IsNullOrWhiteSpace(category))
            {
                return BadRequest($"{nameof(category)} is null or white space.");
            }

            if (!_expenseCategoryService.Exist(category))
            {
                return BadRequest($"Category {category} doesn't exist.");
            }

            if (amount <= 0)
            {
                return BadRequest($"{nameof(amount)} can't be less than zero.");
            }

            ExpenseModel model = new()
            {
                Id = Guid.NewGuid(),
                Date = DateOnly.FromDateTime(DateTime.Now),
                Amount = amount,
                Category = category
            };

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
        /// <response code="401">Client isn't authorized.</response>
        /// <response code="500">Internal server error.</response>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpPatch("update-expense")]
        public IActionResult UpdateExpense([FromBody] ExpenseModel model)
        {
            if (model == null)
            {
                return BadRequest($"{nameof(model)} is null.");
            }

            if (string.IsNullOrWhiteSpace(model.Category))
            {
                return BadRequest($"{nameof(model.Category)} is null or white space.");
            }

            if (!_expenseCategoryService.Exist(model.Category))
            {
                return BadRequest($"Category {model.Category} doesn't exist.");
            }

            if (model.Amount <= 0)
            {
                return BadRequest($"{nameof(model.Amount)} can't be less than zero.");
            }

            _expenseService.Update(model);

            return Ok("Expense was updated.");
        }

        /// <summary>
        /// Deletes an expense.
        /// </summary>
        /// <param name="id">The expense id to delete.</param>
        /// <returns>A success message if the expense was deleted.</returns>
        /// <response code="200">The expense was successfully deleted.</response>
        /// <response code="400">The model is null.</response>
        /// <response code="401">Client isn't authorized.</response>
        /// <response code="500">Internal server error.</response>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpDelete("delete-expense/{id:Guid}")]
        public IActionResult DeleteExpense(Guid id)
        {
            if (id == default)
            {
                return BadRequest($"{nameof(id)} is default.");
            }

            _expenseService.DeleteById(id);

            return Ok("Expense was deleted.");
        }
    }
}
