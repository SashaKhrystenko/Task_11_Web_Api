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
    [ApiController]
    [Route("incomes")]
    [Authorize]
    public class IncomeController : ControllerBase
    {
        private readonly IIncomeService _incomeService;
        private readonly IIncomeCategoryService _incomeCategoryService;

        public IncomeController(IIncomeService incomeService, IIncomeCategoryService incomeCategoryService)
        {
            if (incomeService == null)
            {
                throw new ArgumentNullException(nameof(incomeService), $"{nameof(incomeService)} is null.");
            }

            if (incomeCategoryService == null)
            {
                throw new ArgumentNullException(nameof(incomeCategoryService), $"{nameof(incomeCategoryService)} is null.");
            }

            _incomeService = incomeService;
            _incomeCategoryService = incomeCategoryService;
        }

        /// <summary>
        /// Retrieves all incomes.
        /// </summary>
        /// <returns>A list of income records.</returns>
        /// <response code="200">Returns the list of incomes.</response>
        /// <response code="401">Client isn't authorized.</response>
        /// <response code="500">Internal server error.</response>
        [ProducesResponseType(typeof(IReadOnlyList<IncomeModel>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpGet("get-all-incomes")]
        public IActionResult GetAllIncomes()
        {
            return Ok(_incomeService.GetAll());
        }

        /// <summary>
        /// Retrieves sorted incomes.
        /// </summary>
        /// <returns>A list of sorted of income records.</returns>
        /// <response code="200">Returns the list of sorted incomes.</response>
        /// <response code="401">Client isn't authorized.</response>
        /// <response code="500">Internal server error.</response>
        [ProducesResponseType(typeof(IReadOnlyList<IncomeModel>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpGet("get-sorted-incomes")]
        public IActionResult GetSortedIncomes(IncomeFilter incomeFilter, bool byDescending)
        {
            IReadOnlyList<IncomeModel> incomes = _incomeService.GetAll();

            IEnumerable<IncomeModel> sortedExpenses = incomeFilter switch
            {
                IncomeFilter.None => incomes,
                IncomeFilter.Date => incomes.OrderBy(income => income.Date),
                IncomeFilter.Category => incomes.OrderBy(income => income.Category),
                IncomeFilter.Amount => incomes.OrderBy(income => income.Amount),
                _ => throw new NotImplementedException()
            };

            if (byDescending)
            {
                return Ok(sortedExpenses.Reverse());
            }

            return Ok(sortedExpenses);
        }

        /// <summary>
        /// Retrieves income by id.
        /// </summary>
        /// <returns>Returns income by id.</returns>
        /// <response code="200">Income by id.</response>
        /// <response code="400">Income with that id doesn't exist.</response>
        /// <response code="401">Client isn't authorized.</response>
        /// <response code="500">Internal server error.</response>
        [ProducesResponseType(typeof(IncomeModel), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpGet("get-income-by-id")]
        public IActionResult GetIncomeById(Guid id)
        {
            IncomeModel income = _incomeService.GetByIdOrDefault(id);

            if (income == null)
            {
                return BadRequest($"Income with '{id}' id doesn't exist.");
            }

            return Ok(income);
        }

        /// <summary>
        /// Adds a new income record.
        /// </summary>
        /// <param name="category">The income category.</param>
        /// <param name="amount">The amount of earned monney.</param>
        /// <returns>A success message if the income was added.</returns>
        /// <response code="200">The income was successfully added.</response>
        /// <response code="400">The model is null or invalid.</response>
        /// <response code="401">Client isn't authorized.</response>
        /// <response code="500">Internal server error.</response>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpPost("add-income")]
        public IActionResult AddIncome([FromForm] string category, decimal amount)
        {
            if (string.IsNullOrWhiteSpace(category))
            {
                return BadRequest($"{nameof(category)} is null or white space.");
            }

            if (!_incomeCategoryService.Exist(category))
            {
                return BadRequest($"Category {category} doesn't exist.");
            }

            if (amount <= 0)
            {
                return BadRequest($"{nameof(amount)} can't be less than zero.");
            }

            IncomeModel model = new()
            {
                Id = Guid.NewGuid(),
                Date = DateOnly.FromDateTime(DateTime.Now),
                Category = category,
                Amount = amount
            };

            _incomeService.Add(model);

            return Ok("Income was added.");
        }

        /// <summary>
        /// Updates an existing income record.
        /// </summary>
        /// <param name="model">The updated income model.</param>
        /// <returns>A success message if the income was updated.</returns>
        /// <response code="200">The income was successfully updated.</response>
        /// <response code="400">The model is null or invalid.</response>
        /// <response code="401">Client isn't authorized.</response>
        /// <response code="500">Internal server error.</response>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpPatch("update-income")]
        public IActionResult UpdateIncome([FromBody] IncomeModel model)
        {
            if (model == null)
            {
                return BadRequest($"{nameof(model)} is null.");
            }

            if (string.IsNullOrWhiteSpace(model.Category))
            {
                return BadRequest($"{nameof(model.Category)} is null or white space.");
            }

            if (!_incomeCategoryService.Exist(model.Category))
            {
                return BadRequest($"Category {model.Category} doesn't exist.");
            }

            if (model.Amount <= 0)
            {
                return BadRequest($"{nameof(model.Amount)} can't be less than zero.");
            }

            _incomeService.Update(model);

            return Ok("Income was updated.");
        }

        /// <summary>
        /// Deletes an income record.
        /// </summary>
        /// <param name="id">The id of income model to delete.</param>
        /// <returns>A success message if the income was deleted.</returns>
        /// <response code="200">The income was successfully deleted.</response>
        /// <response code="400">The model is null or invalid.</response>
        /// <response code="401">Client isn't authorized.</response>
        /// <response code="500">Internal server error.</response>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpDelete("delete-income/{id:guid}")]
        public IActionResult DeleteIncome(Guid id)
        {
            if (id == default)
            {
                return BadRequest($"{nameof(id)} is default.");
            }

            _incomeService.DeleteById(id);

            return Ok("Income was deleted.");
        }
    }
}
