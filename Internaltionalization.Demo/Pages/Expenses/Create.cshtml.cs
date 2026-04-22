using Internaltionalization.Demo.Services;
using Internationalization.Demo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Internaltionalization.Demo.Pages.Expenses
{
    public class CreateModel : PageModel
    {
        private readonly ExpenseService _expenseService;

        public CreateModel(ExpenseService expenseService)
        {
            _expenseService = expenseService;
        }

        [BindProperty]
        public Expense Expense { get; set; } = new();

        public void OnGet()
        {
            Expense.Date = DateTime.Today;
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _expenseService.AddExpense(Expense);
            return RedirectToPage("Index");
        }
    }
}