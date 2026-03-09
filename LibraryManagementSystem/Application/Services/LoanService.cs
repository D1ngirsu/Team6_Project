using LibraryManagementSystem.Business.Entities;
using LibraryManagementSystem.Data.Repositories;

namespace LibraryManagementSystem.Application.Services
{
    /// <summary>
    /// Service implementation for Loan operations
    /// Application Layer - Feature FE-03
    /// </summary>
    public class LoanService : ILoanService
    {
        private readonly ILoanRepository _loanRepository;
        private readonly IBookRepository _bookRepository;
        private const int DEFAULT_LOAN_DAYS = 14;

        public LoanService(ILoanRepository loanRepository, IBookRepository bookRepository)
        {
            _loanRepository = loanRepository;
            _bookRepository = bookRepository;
        }

        // FE-03: Book borrowing, returning, and renewal management
        public async Task<Loan?> BorrowBookAsync(int bookId, string memberName, string memberEmail)
        {
            // Business logic: Check if book is available
            var book = await _bookRepository.GetByIdAsync(bookId);
            if (book == null || !book.IsAvailable())
            {
                return null; // Book not available
            }

            // Create new loan
            var loan = new Loan
            {
                BookId = bookId,
                MemberName = memberName,
                MemberEmail = memberEmail,
                BorrowDate = DateTime.Now,
                DueDate = DateTime.Now.AddDays(DEFAULT_LOAN_DAYS),
                Status = LoanStatus.Active,
                RenewalCount = 0
            };

            // Update book availability
            book.AvailableCopies--;
            if (book.AvailableCopies == 0)
            {
                book.Status = BookStatus.OutOfStock;
            }
            await _bookRepository.UpdateAsync(book);

            // Save loan
            return await _loanRepository.AddAsync(loan);
        }

        public async Task<bool> ReturnBookAsync(int loanId)
        {
            var loan = await _loanRepository.GetByIdAsync(loanId);
            if (loan == null || loan.Status != LoanStatus.Active)
            {
                return false;
            }

            // Business logic: Update loan status
            loan.ReturnDate = DateTime.Now;
            loan.Status = loan.IsOverdue() ? LoanStatus.Overdue : LoanStatus.Returned;
            
            // Update book availability
            var book = await _bookRepository.GetByIdAsync(loan.BookId);
            if (book != null)
            {
                book.AvailableCopies++;
                if (book.AvailableCopies > 0 && book.Status == BookStatus.OutOfStock)
                {
                    book.Status = BookStatus.Available;
                }
                await _bookRepository.UpdateAsync(book);
            }

            await _loanRepository.UpdateAsync(loan);
            return true;
        }

        public async Task<bool> RenewLoanAsync(int loanId)
        {
            var loan = await _loanRepository.GetByIdAsync(loanId);
            if (loan == null)
            {
                return false;
            }

            // Business logic: Check if renewal is allowed
            if (!loan.CanRenew())
            {
                return false;
            }

            // Extend due date
            loan.DueDate = loan.DueDate.AddDays(DEFAULT_LOAN_DAYS);
            loan.RenewalCount++;
            
            await _loanRepository.UpdateAsync(loan);
            return true;
        }

        public async Task<IEnumerable<Loan>> GetActiveLoansAsync()
        {
            var loans = await _loanRepository.GetActiveLoansAsync();
            
            // Business logic: Update overdue status
            foreach (var loan in loans.Where(l => l.IsOverdue()))
            {
                loan.Status = LoanStatus.Overdue;
                await _loanRepository.UpdateAsync(loan);
            }
            
            return loans;
        }

        public async Task<IEnumerable<Loan>> GetOverdueLoansAsync()
        {
            return await _loanRepository.GetOverdueLoansAsync();
        }

        public async Task<IEnumerable<Loan>> GetMemberLoanHistoryAsync(string memberEmail)
        {
            return await _loanRepository.GetLoansByMemberEmailAsync(memberEmail);
        }

        public async Task<Loan?> GetLoanDetailsAsync(int loanId)
        {
            return await _loanRepository.GetByIdAsync(loanId);
        }

        public async Task<bool> ProcessLoanApprovalAsync(int loanId, bool approved, string? notes)
        {
            var loan = await _loanRepository.GetByIdAsync(loanId);
            if (loan == null)
            {
                return false;
            }

            // Business logic: Librarian approval process
            if (approved)
            {
                loan.Notes = notes;
                await _loanRepository.UpdateAsync(loan);
            }
            else
            {
                // Cancel loan and restore book availability
                var book = await _bookRepository.GetByIdAsync(loan.BookId);
                if (book != null)
                {
                    book.AvailableCopies++;
                    if (book.Status == BookStatus.OutOfStock && book.AvailableCopies > 0)
                    {
                        book.Status = BookStatus.Available;
                    }
                    await _bookRepository.UpdateAsync(book);
                }
                await _loanRepository.DeleteAsync(loanId);
            }

            return true;
        }
    }
}
