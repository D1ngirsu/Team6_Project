using LibraryManagementSystem.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.Presentation.Controllers
{
    /// <summary>
    /// Controller for Loan operations
    /// Presentation Layer - Feature FE-03
    /// </summary>
    public class LoansController : Controller
    {
        private readonly ILoanService _loanService;
        private readonly IBookService _bookService;

        public LoansController(ILoanService loanService, IBookService bookService)
        {
            _loanService = loanService;
            _bookService = bookService;
        }

        // FE-03: Book borrowing, returning, and renewal management
        // GET: Loans
        public async Task<IActionResult> Index()
        {
            var loans = await _loanService.GetActiveLoansAsync();
            return View(loans);
        }

        // GET: Loans/Overdue
        public async Task<IActionResult> Overdue()
        {
            var loans = await _loanService.GetOverdueLoansAsync();
            return View(loans);
        }

        // GET: Loans/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var loan = await _loanService.GetLoanDetailsAsync(id);
            if (loan == null)
            {
                return NotFound();
            }
            return View(loan);
        }

        // GET: Loans/Borrow/5
        public async Task<IActionResult> Borrow(int bookId)
        {
            var book = await _bookService.GetBookDetailsAsync(bookId);
            if (book == null || !book.IsAvailable())
            {
                TempData["Error"] = "Book is not available for borrowing.";
                return RedirectToAction("Index", "Books");
            }
            
            ViewBag.Book = book;
            return View();
        }

        // POST: Loans/Borrow
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Borrow(int bookId, string memberName, string memberEmail)
        {
            if (string.IsNullOrWhiteSpace(memberName) || string.IsNullOrWhiteSpace(memberEmail))
            {
                TempData["Error"] = "Member name and email are required.";
                return RedirectToAction(nameof(Borrow), new { bookId });
            }

            var loan = await _loanService.BorrowBookAsync(bookId, memberName, memberEmail);
            if (loan != null)
            {
                TempData["Success"] = "Book borrowed successfully! Due date: " + loan.DueDate.ToShortDateString();
                return RedirectToAction(nameof(Details), new { id = loan.Id });
            }

            TempData["Error"] = "Failed to borrow book. It may not be available.";
            return RedirectToAction("Details", "Books", new { id = bookId });
        }

        // POST: Loans/Return/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Return(int id)
        {
            var success = await _loanService.ReturnBookAsync(id);
            if (success)
            {
                TempData["Success"] = "Book returned successfully!";
            }
            else
            {
                TempData["Error"] = "Failed to return book.";
            }
            return RedirectToAction(nameof(Index));
        }

        // POST: Loans/Renew/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Renew(int id)
        {
            var success = await _loanService.RenewLoanAsync(id);
            if (success)
            {
                TempData["Success"] = "Loan renewed successfully!";
            }
            else
            {
                TempData["Error"] = "Cannot renew loan. It may be overdue or renewal limit reached.";
            }
            return RedirectToAction(nameof(Details), new { id });
        }

        // GET: Loans/MemberHistory
        public async Task<IActionResult> MemberHistory(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return View(new List<Business.Entities.Loan>());
            }

            var loans = await _loanService.GetMemberLoanHistoryAsync(email);
            ViewBag.Email = email;
            return View(loans);
        }

        // POST: Loans/ProcessApproval/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProcessApproval(int id, bool approved, string? notes)
        {
            var success = await _loanService.ProcessLoanApprovalAsync(id, approved, notes);
            if (success)
            {
                TempData["Success"] = approved ? "Loan approved!" : "Loan cancelled.";
            }
            else
            {
                TempData["Error"] = "Failed to process loan approval.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
