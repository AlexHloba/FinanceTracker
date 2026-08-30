using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using FinanceTracker.Data;
using FinanceTracker.Models;
using FinanceTracker.ViewModels;

namespace FinanceTracker.Controllers
{
    public class TransactionsController : Controller
    {
        public IActionResult Index()
        {
            var incomes = FinanceData.GetIncomes().Select(i => new IncomeItemViewModel
            {
                Id = i.Id,
                Amount = i.Amount,
                Category = i.Category.ToString(),
                Date = i.Date,
                Description = i.Description
            });

            var expenses = FinanceData.GetExpenses().Select(e => new ExpenseItemViewModel
            {
                Id = e.Id,
                Amount = e.Amount,
                Category = e.Category.ToString(),
                Date = e.Date,
                Description = e.Description
            });

            var model = new TransactionsIndexViewModel
            {
                Incomes = incomes,
                Expenses = expenses
            };
            return View(model);
        }

        [HttpGet]
        public IActionResult AddIncome()
        {
            PopulateIncomeCategories();
            return View(new AddIncomeViewModel());
        }

        [HttpPost]
        
        public IActionResult AddIncome(AddIncomeViewModel model)
        {
            if (ModelState.IsValid)
            {
                var income = new IncomeItem
                {
                    Amount = model.Amount,
                    Category = Enum.Parse<IncomeCategory>(model.Category),
                    Date = model.Date,
                    Description = model.Description
                };
                FinanceData.AddIncome(income);
                return RedirectToAction(nameof(Index));
            }
            PopulateIncomeCategories();
            return View(model);
        }

        [HttpGet]
        public IActionResult AddExpense()
        {
            PopulateExpenseCategories();
            return View(new AddExpenseViewModel());
        }

        [HttpPost]
     
        public IActionResult AddExpense(AddExpenseViewModel model)
        {
            if (ModelState.IsValid)
            {
                var expense = new ExpenseItem
                {
                    Amount = model.Amount,
                    Category = Enum.Parse<ExpenseCategory>(model.Category),
                    Date = model.Date,
                    Description = model.Description
                };
                FinanceData.AddExpense(expense);
                return RedirectToAction(nameof(Index));
            }
            PopulateExpenseCategories();
            return View(model);
        }

        private void PopulateIncomeCategories()
        {
            ViewBag.Categories = Enum.GetValues<IncomeCategory>()
                .Select(c => new SelectListItem { Value = c.ToString(), Text = c.ToString() })
                .ToList();
        }

        private void PopulateExpenseCategories()
        {
            ViewBag.Categories = Enum.GetValues<ExpenseCategory>()
                .Select(c => new SelectListItem { Value = c.ToString(), Text = c.ToString() })
                .ToList();
        }
    }
}