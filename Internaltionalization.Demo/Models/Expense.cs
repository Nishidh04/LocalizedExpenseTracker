using System.Xml;

namespace Internationalization.Demo.Models
{
    public class Expense
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public decimal Amount { get; set; }

        public DateTime Date { get; set; }

        // Store category as a CODE, not display text
        public ExpenseCategory Category { get; set; }
    }

    public enum ExpenseCategory
    {
        Food,
        Travel,
        Office,
        Misc
    }
}


//decimal for money
//DateTime for date
//enum for category(language‑neutral)
//No formatting logic