using System.ComponentModel.DataAnnotations;

namespace FinanceTracker.ViewModels
{
    public class AddExpenseViewModel
    {
        [Required(ErrorMessage = "Сумма обязательна")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Сумма должна быть положительной")]
        public decimal Amount { get; set; }

        [Required(ErrorMessage = "Выберите категорию")]
        public string Category { get; set; } = string.Empty;

        [Required(ErrorMessage = "Укажите дату")]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; } = DateTime.Today;

        [StringLength(200)]
        public string? Description { get; set; }
    }
}