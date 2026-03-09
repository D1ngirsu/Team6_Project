using LibraryManagementSystem.Business.Entities;

namespace LibraryManagementSystem.Application.Services
{
    /// <summary>
    /// Service interface for Book operations
    /// Application Layer - Features FE-02 and FE-04
    /// </summary>
    public interface IBookService
    {
        // FE-02: Book searching and browsing
        Task<IEnumerable<Book>> GetAllBooksAsync();
        Task<Book?> GetBookDetailsAsync(int id);
        Task<IEnumerable<Book>> SearchBooksAsync(string searchTerm);
        Task<IEnumerable<Book>> GetBooksByCategoryAsync(string category);
        Task<IEnumerable<string>> GetAllCategoriesAsync();

        // FE-04: Library resource management
        Task<Book> AddBookAsync(Book book);
        Task<bool> UpdateBookAsync(Book book);
        Task<bool> DeleteBookAsync(int id);
        Task<bool> MarkBookAsLostAsync(int bookId);
        Task<bool> UpdateInventoryStatusAsync(int bookId, int totalCopies, int availableCopies);
    }
}
