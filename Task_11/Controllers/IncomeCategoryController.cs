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
    [Route("income-categories")]
    [Authorize]
    public class IncomeCategoryController : ControllerBase
    {
        private readonly IIncomeCategoryService _incomeCategoryService;

        public IncomeCategoryController(IIncomeCategoryService incomeCategoryService)
        {
            if (incomeCategoryService == null)
            {
                throw new ArgumentNullException(nameof(incomeCategoryService), $"{nameof(incomeCategoryService)} is null.");
            }

            _incomeCategoryService = incomeCategoryService;
        }

        /// <summary>
        /// Retrieves all income categories.
        /// </summary>
        /// <returns>A list of income categories.</returns>
        /// <response code="200">Returns the list of income categories.</response>
        /// <response code="401">Client isn't authorized.</response>
        /// <response code="500">Internal server error.</response>
        [ProducesResponseType(typeof(IReadOnlyList<IncomeCategoryModel>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpGet("get-all-income-categories")]
        public IActionResult GetAllExpenseCategories()
        {
            return Ok(_incomeCategoryService.GetAll());
        }

        /// <summary>
        /// Retrieves sorted expense categories.
        /// </summary>
        /// <returns>A list of sorted expense categories.</returns>
        /// <response code="200">Returns the list of sorted expense categories.</response>
        /// <response code="401">Client isn't authorized.</response>
        /// <response code="500">Internal server error.</response>
        [ProducesResponseType(typeof(IReadOnlyList<IncomeCategoryModel>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpGet("get-sorted-income-categories")]
        public IActionResult GetSortedIncomeCategories(IncomeCategoryFilter incomeCategoryFilter, bool byDescending)
        {
            IReadOnlyList<IncomeCategoryModel> incomeCategories = _incomeCategoryService.GetAll();

            IEnumerable<IncomeCategoryModel> sortedIncomeCategories = incomeCategoryFilter switch
            {
                IncomeCategoryFilter.None => incomeCategories,
                IncomeCategoryFilter.Name => incomeCategories.OrderBy(incomeCategory => incomeCategory.Name),
                _ => throw new NotImplementedException()
            };

            if (byDescending)
            {
                return Ok(sortedIncomeCategories.Reverse());
            }

            return Ok(sortedIncomeCategories);
        }

        /// <summary>
        /// Retrieves income category by id.
        /// </summary>
        /// <returns>Returns income category by id.</returns>
        /// <response code="200">Returns income category by id.</response>
        /// <response code="400">Income category with that id doesn't exist.</response>
        /// <response code="401">Client isn't authorized.</response>
        /// <response code="500">Internal server error.</response>
        [ProducesResponseType(typeof(IncomeCategoryModel), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpGet("get-income-category-by-id")]
        public IActionResult GetIncomeCategoryById(Guid id)
        {
            IncomeCategoryModel incomeCategory = _incomeCategoryService.GetByIdOrDefault(id);

            if (incomeCategory == null)
            {
                return BadRequest($"Income category with '{id}' id doesn't exist.");
            }

            return Ok(incomeCategory);
        }

        /// <summary>
        /// Adds a new income category.
        /// </summary>
        /// <param name="name">The income category name.</param>
        /// <returns>A success message if the category was added.</returns>
        /// <response code="200">The income category was successfully added.</response>
        /// <response code="400">Entered invalid data</response>
        /// <response code="401">Client isn't authorized.</response>
        /// <response code="500">Internal server error.</response>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpPost("add-income-category")]
        public IActionResult AddExpenseCategory([FromForm] string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return BadRequest($"{nameof(name)} is null or white space.");
            }

            if (_incomeCategoryService.Exist(name))
            {
                return BadRequest($"Category {name} is already exists.");
            }

            IncomeCategoryModel model = new()
            {
                Id = Guid.NewGuid(),
                Name = name
            };

            _incomeCategoryService.Add(model);

            return Ok("Income category was added");
        }

        /// <summary>
        /// Updates an existing income category.
        /// </summary>
        /// <param name="model">The updated income category model.</param>
        /// <returns>A success message if the category was updated.</returns>
        /// <response code="200">The income category was successfully updated.</response>
        /// <response code="400">The model is null or invalid.</response>
        /// <response code="401">Client isn't authorized.</response>
        /// <response code="500">Internal server error.</response>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpPatch("update-income-category")]
        public IActionResult UpdateExpenseCategory([FromBody] IncomeCategoryModel model)
        {
            if (model == null)
            {
                return BadRequest($"{nameof(model)} is null.");
            }

            if (string.IsNullOrWhiteSpace(model.Name))
            {
                return BadRequest($"{model.Name} is null or white space.");
            }

            if (_incomeCategoryService.Exist(model.Name))
            {
                return BadRequest($"Category {model.Name} is already exists.");
            }

            _incomeCategoryService.Update(model);

            return Ok("Income category was updated");
        }

        /// <summary>
        /// Deletes an income category.
        /// </summary>
        /// <param name="id">The id of income category model to delete.</param>
        /// <returns>A success message if the category was deleted.</returns>
        /// <response code="200">The income category was successfully deleted.</response>
        /// <response code="400">The model is null.</response>
        /// <response code="401">Client isn't authorized.</response>
        /// <response code="500">Internal server error.</response>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpDelete("delete-income-category/{id:guid}")]
        public IActionResult DeleteExpenseCategory(Guid id)
        {
            if (id == default)
            {
                return BadRequest($"{nameof(id)} is default.");
            }

            _incomeCategoryService.DeleteById(id);

            return Ok("Income category was deleted");
        }
    }
}
