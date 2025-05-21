using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using Task_11.Models;
using Task_11.Services.Interfaces;

namespace Task_11.Controllers
{
    [ApiController]
    [Route("incomes")]
    public class IncomeController : ControllerBase
    {
        private readonly IIncomeService _incomeService;

        public IncomeController(IIncomeService incomeService)
        {
            if (incomeService == null)
            {
                throw new ArgumentNullException(nameof(incomeService), $"{nameof(incomeService)} is null.");
            }

            _incomeService = incomeService;
        }

        /// <summary>
        /// Retrieves all incomes.
        /// </summary>
        /// <returns>A list of income records.</returns>
        /// <response code="200">Returns the list of incomes.</response>
        [HttpGet("get-all-incomes")]
        public IReadOnlyList<IncomeModel> GetAllIncomes()
        {
            return _incomeService.GetAll();
        }

        /// <summary>
        /// Adds a new income record.
        /// </summary>
        /// <param name="model">The income model to add.</param>
        /// <returns>A success message if the income was added.</returns>
        /// <response code="200">The income was successfully added.</response>
        /// <response code="400">The model is null or invalid.</response>
        [HttpPost("add-income")]
        public IActionResult AddIncome([FromForm] IncomeModel model)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model), $"{nameof(model)} is null.");
            }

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
        [HttpPatch("update-income")]
        public IActionResult UpdateIncome([FromBody] IncomeModel model)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model), $"{nameof(model)} is null.");
            }

            _incomeService.Update(model);

            return Ok("Income was updated.");
        }

        /// <summary>
        /// Deletes an income record.
        /// </summary>
        /// <param name="model">The income model to delete.</param>
        /// <returns>A success message if the income was deleted.</returns>
        /// <response code="200">The income was successfully deleted.</response>
        /// <response code="400">The model is null or invalid.</response>
        [HttpDelete("delete-income")]
        public IActionResult DeleteIncome([FromBody] IncomeModel model)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model), $"{nameof(model)} is null.");
            }

            _incomeService.Delete(model);

            return Ok("Income was deleted.");
        }
    }
}
