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

        [HttpGet("get-all-incomes")]
        public IReadOnlyList<IncomeModel> GetAllIncomes()
        {
            return _incomeService.GetAll();
        }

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
