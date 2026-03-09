using LibraryManagementSystem.Business.Entities;
using LibraryManagementSystem.Database;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Data.Repositories
{
    /// <summary>
    /// Repository implementation for Loan entity
    /// Data Layer - Feature FE-03
    /// </summary>
    public class LoanRepository : ILoanRepository
    {
        private readonly LibraryDbContext _context;

        public LoanRepository(LibraryDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Loan>> GetAllAsync()
        {
            return await _context.Loans
                .Include(l => l.Book)
                .OrderByDescending(l => l.BorrowDate)
                .ToListAsync();
        }

        public async Task<Loan?> GetByIdAsync(int id)
        {
            return await _context.Loans
                .Include(l => l.Book)
                .FirstOrDefaultAsync(l => l.Id == id);
        }

        public async Task<IEnumerable<Loan>> GetActiveLoansAsync()
        {
            return await _context.Loans
                .Include(l => l.Book)
                .Where(l => l.Status == LoanStatus.Active)
                .OrderBy(l => l.DueDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Loan>> GetOverdueLoansAsync()
        {
            var now = DateTime.Now;
            return await _context.Loans
                .Include(l => l.Book)
                .Where(l => l.Status == LoanStatus.Active && l.DueDate < now)
                .OrderBy(l => l.DueDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Loan>> GetLoansByMemberEmailAsync(string email)
        {
            return await _context.Loans
                .Include(l => l.Book)
                .Where(l => l.MemberEmail == email)
                .OrderByDescending(l => l.BorrowDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Loan>> GetLoansByBookIdAsync(int bookId)
        {
            return await _context.Loans
                .Include(l => l.Book)
                .Where(l => l.BookId == bookId)
                .OrderByDescending(l => l.BorrowDate)
                .ToListAsync();
        }

        public async Task<Loan> AddAsync(Loan loan)
        {
            loan.CreatedAt = DateTime.Now;
            loan.UpdatedAt = DateTime.Now;
            _context.Loans.Add(loan);
            await _context.SaveChangesAsync();
            return loan;
        }

        public async Task UpdateAsync(Loan loan)
        {
            loan.UpdatedAt = DateTime.Now;
            _context.Loans.Update(loan);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var loan = await _context.Loans.FindAsync(id);
            if (loan != null)
            {
                _context.Loans.Remove(loan);
                await _context.SaveChangesAsync();
            }
        }
    }
}
