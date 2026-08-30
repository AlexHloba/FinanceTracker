using Microsoft.AspNetCore.Mvc;
using FinanceTracker.Data;
using FinanceTracker.ViewModels;

namespace FinanceTracker.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var model = new HomeIndexViewModel
            {
                TotalIncome = FinanceData.GetTotalIncome(),
                TotalExpense = FinanceData.GetTotalExpense(),
                Balance = FinanceData.GetBalance()
            };
            return View(model);
        }
    }
}
