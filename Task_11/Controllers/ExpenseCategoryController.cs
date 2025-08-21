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
    [Route("expense-categories")]
    [Authorize]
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
        /// <response code="401">Client isn't authorized.</response>
        /// <response code="500">Internal server error.</response>
        [ProducesResponseType(typeof(IReadOnlyList<ExpenseCategoryModel>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpGet("get-all-expense-categories")]
        public IActionResult GetAllExpenseCategories()
        {
            return Ok(_expenseCategoryService.GetAll());
        }

        /// <summary>
        /// Retrieves sorted expense categories.
        /// </summary>
        /// <returns>A list of sorted expense categories.</returns>
        /// <response code="200">Returns the list of sorted expense categories.</response>4
        /// <response code="401">Client isn't authorized.</response>
        /// <response code="500">Internal server error.</response>
        [ProducesResponseType(typeof(IReadOnlyList<ExpenseCategoryModel>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpGet("get-sorted-expense-categories")]
        public IActionResult GetSortedExpenseCategories(ExpenseCategoryFilter expenseCategoryFilter, bool byDescending)
        {
            IReadOnlyList<ExpenseCategoryModel> expenseCategories = _expenseCategoryService.GetAll();

            IEnumerable<ExpenseCategoryModel> sortedExpenseCategories = expenseCategoryFilter switch
            {
                ExpenseCategoryFilter.None => expenseCategories,
                ExpenseCategoryFilter.Name => expenseCategories.OrderBy(expenseCategory => expenseCategory.Name),
                _ => throw new NotImplementedException()
            };

            if (byDescending)
            {
                return Ok(sortedExpenseCategories.Reverse());
            }

            return Ok(sortedExpenseCategories);
        }

        /// <summary>
        /// Retrieves expense category by id.
        /// </summary>
        /// <returns>Returns expense category by id.</returns>
        /// <response code="200">Returns expense category by id.</response>
        /// <response code="400">Expense category with that id doesn't exist.</response>
        /// <response code="401">Client isn't authorized.</response>
        /// <response code="500">Internal server error.</response>
        [ProducesResponseType(typeof(ExpenseCategoryModel), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpGet("get-expense-category-by-id")]
        public IActionResult GetExpenseCategoryById(Guid id)
        {
            ExpenseCategoryModel expenseCategory = _expenseCategoryService.GetByIdOrDefault(id);

            if (expenseCategory == null)
            {
                return BadRequest($"Expense category with '{id}' id doesn't exist.");
            }

            return Ok(expenseCategory);
        }

        /// <summary>
        /// Adds a new expense category.
        /// </summary>
        /// <param name="name">The expense category name.</param>
        /// <returns>A success message if the category was added.</returns>
        /// <response code="200">The expense category was successfully added.</response>
        /// <response code="400">The name is null or white space.</response>
        /// <response code="401">Client isn't authorized.</response>
        /// <response code="500">Internal server error.</response>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpPost("add-expense-category")]
        public IActionResult AddExpenseCategory([FromForm] string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return BadRequest($"{nameof(name)} is null or white space.");
            }

            if (_expenseCategoryService.Exist(name))
            {
                return BadRequest($"Category {name} is already exists.");
            }

            ExpenseCategoryModel model = new()
            {
                Id = Guid.NewGuid(),
                Name = name
            };

            _expenseCategoryService.Add(model);

            return Ok("Expense category was added");
        }

        /// <summary>
        /// Updates an existing expense category.
        /// </summary>
        /// <param name="model">The updated expense category model.</param>
        /// <returns>A success message if the category was updated.</returns>
        /// <response code="200">The expense category was successfully updated.</response>
        /// <response code="400">Enteread invalid data.</response>
        /// <response code="401">Client isn't authorized.</response>
        /// <response code="500">Internal server error.</response>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpPatch("update-expense-category")]
        public IActionResult UpdateExpenseCategory([FromBody] ExpenseCategoryModel model)
        {
            if (model == null)
            {
                return BadRequest($"{nameof(model)} is null.");
            }

            if (string.IsNullOrWhiteSpace(model.Name))
            {
                return BadRequest($"{nameof(model.Name)} is null or white space.");
            }

            if (_expenseCategoryService.Exist(model.Name))
            {
                return BadRequest($"Category {model.Name} is already exists.");
            }

            _expenseCategoryService.Update(model);

            return Ok("Expense category was updated");
        }

        /// <summary>
        /// Deletes an expense category.
        /// </summary>
        /// <param name="id">The id of expense category model to delete.</param>
        /// <returns>A success message if the category was deleted.</returns>
        /// <response code="200">The expense category was successfully deleted.</response>
        /// <response code="400">The id is default.</response>
        /// <response code="401">Client isn't authorized.</response>
        /// <response code="500">Internal server error.</response>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpDelete("delete-expense-category/{id:guid}")]
        public IActionResult DeleteExpenseCategory(Guid id)
        {
            if (id == default)
            {
                return BadRequest($"{nameof(id)} is default.");
            }

            _expenseCategoryService.DeleteById(id);

            return Ok("Expense category was deleted");
        }
    }
}
