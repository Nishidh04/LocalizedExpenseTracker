using Internationalization.Demo.Models;
namespace Internaltionalization.Demo.Services
{
    public class ExpenseService
    {
        private readonly List<Expense> _expenses = new();
        private int _nextId = 1;

        public void AddExpense(Expense expense)
        {
            expense.Id = _nextId++;
            _expenses.Add(expense);
        }

        public IReadOnlyList<Expense> GetAll()
        {
            return _expenses;
        }

        public decimal GetTotal()
        {
            return _expenses.Sum(e => e.Amount);
        }
    }
}