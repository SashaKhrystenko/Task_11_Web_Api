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

        [HttpGet("get-all-income-categories")]
        public IReadOnlyList<IncomeCategoryModel> GetAllExpenseCategories()
        {
            return _incomeCategoryService.GetAll();
        }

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
