using Microsoft.AspNetCore.Mvc;
using System;
using Task_11.Services.Interfaces;
using Task_11.Structures;

namespace Task_11.Controllers
{
    [ApiController]
    public class MainController : ControllerBase
    {
        private readonly IIncomeService _incomeService;
        private readonly IExpenseService _expenseService;

        public MainController(IIncomeService incomeService, IExpenseService expenseService)
        {
            if (incomeService == null)
            {
                throw new ArgumentNullException(nameof(incomeService), $"{nameof(incomeService)} is null.");
            }

            if (expenseService == null)
            {
                throw new ArgumentNullException(nameof(expenseService), $"{nameof(expenseService)} is null.");
            }

            _incomeService = incomeService;
            _expenseService = expenseService;
        }

        [HttpGet("get-daily-report")]
        public FinancialReportResult GetDailyReport([FromQuery] DateOnly date)
        {
            FinancialReportResult i = new FinancialReportResult(
                incomes: _incomeService.GetIncomesByDate(date),
                expenses: _expenseService.GetExpensesByDate(date)
            );

            return new FinancialReportResult(
                incomes: _incomeService.GetIncomesByDate(date),
                expenses: _expenseService.GetExpensesByDate(date)
            );
        }

        [HttpGet("get-date-period-report")]
        public FinancialReportResult GetDatePeriodReport([FromQuery] DateOnly startDate, DateOnly endDate)
        {
            return new FinancialReportResult(
                incomes: _incomeService.GetIncomesByDateRange(startDate, endDate),
                expenses: _expenseService.GetExpensesByDateRange(startDate, endDate)
            );
        }
    }
}
