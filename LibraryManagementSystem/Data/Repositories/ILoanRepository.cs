using LibraryManagementSystem.Business.Entities;

namespace LibraryManagementSystem.Data.Repositories
{
    /// <summary>
    /// Repository interface for Loan entity
    /// Data Layer - Feature FE-03
    /// </summary>
    public interface ILoanRepository
    {
        Task<IEnumerable<Loan>> GetAllAsync();
        Task<Loan?> GetByIdAsync(int id);
        Task<IEnumerable<Loan>> GetActiveLoansAsync();
        Task<IEnumerable<Loan>> GetOverdueLoansAsync();
        Task<IEnumerable<Loan>> GetLoansByMemberEmailAsync(string email);
        Task<IEnumerable<Loan>> GetLoansByBookIdAsync(int bookId);
        Task<Loan> AddAsync(Loan loan);
        Task UpdateAsync(Loan loan);
        Task DeleteAsync(int id);
    }
}
