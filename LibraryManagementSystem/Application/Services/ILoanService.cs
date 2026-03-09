using LibraryManagementSystem.Business.Entities;

namespace LibraryManagementSystem.Application.Services
{
    /// <summary>
    /// Service interface for Loan operations
    /// Application Layer - Feature FE-03
    /// </summary>
    public interface ILoanService
    {
        // FE-03: Book borrowing, returning, and renewal management
        Task<Loan?> BorrowBookAsync(int bookId, string memberName, string memberEmail);
        Task<bool> ReturnBookAsync(int loanId);
        Task<bool> RenewLoanAsync(int loanId);
        Task<IEnumerable<Loan>> GetActiveLoansAsync();
        Task<IEnumerable<Loan>> GetOverdueLoansAsync();
        Task<IEnumerable<Loan>> GetMemberLoanHistoryAsync(string memberEmail);
        Task<Loan?> GetLoanDetailsAsync(int loanId);
        Task<bool> ProcessLoanApprovalAsync(int loanId, bool approved, string? notes);
    }
}
