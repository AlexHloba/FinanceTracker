using FinanceTracker.Models;

namespace FinanceTracker.Data
{
    public static class FinanceData
    {
        private static readonly List<IncomeItem> Incomes = new();
        private static readonly List<ExpenseItem> Expenses = new();
        private static int _nextId = 1;

        public static IEnumerable<IncomeItem> GetIncomes() => Incomes.ToList();

        public static IEnumerable<ExpenseItem> GetExpenses() => Expenses.ToList();

        public static void AddIncome(IncomeItem item)
        {
            item.Id = _nextId++;
            Incomes.Add(item);
        }

        public static void AddExpense(ExpenseItem item)
        {
            item.Id = _nextId++;
            Expenses.Add(item);
        }

        public static decimal GetBalance() =>
            Incomes.Sum(i => i.Amount) - Expenses.Sum(e => e.Amount);

        public static decimal GetTotalIncome() => Incomes.Sum(i => i.Amount);
        public static decimal GetTotalExpense() => Expenses.Sum(e => e.Amount);
    }
}
