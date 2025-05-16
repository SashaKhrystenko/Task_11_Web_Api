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

        [HttpGet("get-all-expenses")]
        public IReadOnlyList<ExpenseModel> GetAllIncomes()
        {
            return _expenseService.GetAll();
        }

        [HttpPost("add-income")]
        public IActionResult AddIncome([FromForm] ExpenseModel model)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model), $"{nameof(model)} is null.");
            }

            _expenseService.Add(model);

            return Ok("Expense was added.");
        }

        [HttpPatch("update-expense")]
        public IActionResult UpdateIncome([FromBody] ExpenseModel model)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model), $"{nameof(model)} is null.");
            }

            _expenseService.Update(model);

            return Ok("Expense was updated.");
        }

        [HttpDelete("delete-expense")]
        public IActionResult DeleteIncome([FromBody] ExpenseModel model)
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
