using Microsoft.AspNetCore.Mvc;
using FinanceTracker.Data;
using FinanceTracker.ViewModels;
using System.Text.Json;

namespace FinanceTracker.Controllers
{
    public class BalanceController : Controller
    {
        private readonly IWebHostEnvironment _environment;

        public BalanceController(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public IActionResult ExportJson()
        {
            return View(new ExportJsonViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ExportJsonConfirmed()
        {
            var model = new ExportJsonViewModel();
            try
            {
                var balanceData = new
                {
                    Date = DateTime.Now,
                    TotalIncome = FinanceData.GetTotalIncome(),
                    TotalExpense = FinanceData.GetTotalExpense(),
                    Balance = FinanceData.GetBalance(),
                    Incomes = FinanceData.GetIncomes(),
                    Expenses = FinanceData.GetExpenses()
                };

                string json = JsonSerializer.Serialize(balanceData, new JsonSerializerOptions { WriteIndented = true });

                string exportPath = Path.Combine(_environment.WebRootPath, "exports");
                if (!Directory.Exists(exportPath))
                    Directory.CreateDirectory(exportPath);

                string fileName = $"balance_{DateTime.Now:yyyyMMdd_HHmmss}.json";
                string filePath = Path.Combine(exportPath, fileName);
                System.IO.File.WriteAllText(filePath, json);

                model.Message = $"Баланс успешно сохранён в файл: {fileName}";
            }
            catch (Exception ex)
            {
                model.Message = $"Ошибка при сохранении файла: {ex.Message}";
            }
            return View("ExportJson", model);
        }
    }
}