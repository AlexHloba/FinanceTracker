namespace FinanceTracker.ViewModels
{
    public class TransactionsIndexViewModel
    {
        public IEnumerable<IncomeItemViewModel> Incomes { get; set; } = Enumerable.Empty<IncomeItemViewModel>();
        public IEnumerable<ExpenseItemViewModel> Expenses { get; set; } = Enumerable.Empty<ExpenseItemViewModel>();
    }
}