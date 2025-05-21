using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using Task_11.Models;
using Task_11.Services.Interfaces;

namespace Task_11.Controllers
{
    [ApiController]
    [Route("income-categories")]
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
        [HttpGet("get-all-income-categories")]
        public IReadOnlyList<IncomeCategoryModel> GetAllExpenseCategories()
        {
            return _incomeCategoryService.GetAll();
        }

        /// <summary>
        /// Adds a new income category.
        /// </summary>
        /// <param name="model">The income category model to add.</param>
        /// <returns>A success message if the category was added.</returns>
        /// <response code="200">The income category was successfully added.</response>
        /// <response code="400">The model is null or invalid.</response>
        [HttpPost("add-income-category")]
        public IActionResult AddExpenseCategory([FromForm] IncomeCategoryModel model)
        {
            if (model == null)
            {
                throw new ArgumentException(nameof(model), $"{nameof(model)} is null.");
            }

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
        [HttpPatch("update-income-category")]
        public IActionResult UpdateExpenseCategory([FromBody] IncomeCategoryModel model)
        {
            if (model == null)
            {
                throw new ArgumentException(nameof(model), $"{nameof(model)} is null.");
            }

            _incomeCategoryService.Update(model);

            return Ok("Income category was updated");
        }

        /// <summary>
        /// Deletes an income category.
        /// </summary>
        /// <param name="model">The income category model to delete.</param>
        /// <returns>A success message if the category was deleted.</returns>
        /// <response code="200">The income category was successfully deleted.</response>
        /// <response code="400">The model is null or invalid.</response>
        [HttpDelete("delete-income-category")]
        public IActionResult DeleteExpenseCategory([FromBody] IncomeCategoryModel model)
        {
            if (model == null)
            {
                throw new ArgumentException(nameof(model), $"{nameof(model)} is null.");
            }

            _incomeCategoryService.Delete(model);

            return Ok("Income category was deleted");
        }
    }
}
