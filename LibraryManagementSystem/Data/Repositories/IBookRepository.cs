using LibraryManagementSystem.Business.Entities;

namespace LibraryManagementSystem.Data.Repositories
{
    /// <summary>
    /// Repository interface for Book entity
    /// Data Layer - Feature FE-02 and FE-04
    /// </summary>
    public interface IBookRepository
    {
        Task<IEnumerable<Book>> GetAllAsync();
        Task<Book?> GetByIdAsync(int id);
        Task<IEnumerable<Book>> SearchAsync(string searchTerm);
        Task<IEnumerable<Book>> GetByCategoryAsync(string category);
        Task<Book> AddAsync(Book book);
        Task UpdateAsync(Book book);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}
