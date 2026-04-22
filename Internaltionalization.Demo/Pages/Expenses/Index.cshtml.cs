using Internaltionalization.Demo.Services;
using Internationalization.Demo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Internaltionalization.Demo.Pages.Expenses
{
    public class IndexModel : PageModel
    {
        private readonly ExpenseService _expenseService;

        public IndexModel(ExpenseService expenseService)
        {
            _expenseService = expenseService;
        }

        public IReadOnlyList<Expense> Expenses { get; private set; } = new List<Expense>();

        public decimal Total { get; private set; }

        public void OnGet()
        {
            Expenses = _expenseService.GetAll();
            Total = _expenseService.GetTotal();
        }
    }
}