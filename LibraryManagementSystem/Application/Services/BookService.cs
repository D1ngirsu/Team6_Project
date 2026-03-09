using LibraryManagementSystem.Business.Entities;
using LibraryManagementSystem.Data.Repositories;

namespace LibraryManagementSystem.Application.Services
{
    /// <summary>
    /// Service implementation for Book operations
    /// Application Layer - Features FE-02 and FE-04
    /// </summary>
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;

        public BookService(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }

        // FE-02: Book searching and browsing
        public async Task<IEnumerable<Book>> GetAllBooksAsync()
        {
            return await _bookRepository.GetAllAsync();
        }

        public async Task<Book?> GetBookDetailsAsync(int id)
        {
            return await _bookRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Book>> SearchBooksAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return await GetAllBooksAsync();
            }
            return await _bookRepository.SearchAsync(searchTerm);
        }

        public async Task<IEnumerable<Book>> GetBooksByCategoryAsync(string category)
        {
            return await _bookRepository.GetByCategoryAsync(category);
        }

        public async Task<IEnumerable<string>> GetAllCategoriesAsync()
        {
            var books = await _bookRepository.GetAllAsync();
            return books.Select(b => b.Category).Distinct().OrderBy(c => c);
        }

        // FE-04: Library resource management
        public async Task<Book> AddBookAsync(Book book)
        {
            // Business logic: Initialize book properties
            book.Status = BookStatus.Available;
            book.AvailableCopies = book.TotalCopies;
            
            return await _bookRepository.AddAsync(book);
        }

        public async Task<bool> UpdateBookAsync(Book book)
        {
            var existingBook = await _bookRepository.GetByIdAsync(book.Id);
            if (existingBook == null)
            {
                return false;
            }

            // Business logic: Maintain available copies integrity
            if (book.AvailableCopies > book.TotalCopies)
            {
                book.AvailableCopies = book.TotalCopies;
            }

            // Update status based on availability
            if (book.AvailableCopies == 0)
            {
                book.Status = BookStatus.OutOfStock;
            }
            else if (book.Status == BookStatus.OutOfStock && book.AvailableCopies > 0)
            {
                book.Status = BookStatus.Available;
            }

            await _bookRepository.UpdateAsync(book);
            return true;
        }

        public async Task<bool> DeleteBookAsync(int id)
        {
            var book = await _bookRepository.GetByIdAsync(id);
            if (book == null)
            {
                return false;
            }

            // Business logic: Check if book has active loans
            if (book.Loans.Any(l => l.Status == LoanStatus.Active))
            {
                return false; // Cannot delete books with active loans
            }

            await _bookRepository.DeleteAsync(id);
            return true;
        }

        public async Task<bool> MarkBookAsLostAsync(int bookId)
        {
            var book = await _bookRepository.GetByIdAsync(bookId);
            if (book == null)
            {
                return false;
            }

            // Business logic: Decrease available copies
            if (book.AvailableCopies > 0)
            {
                book.AvailableCopies--;
            }
            if (book.TotalCopies > 0)
            {
                book.TotalCopies--;
            }

            if (book.AvailableCopies == 0)
            {
                book.Status = BookStatus.OutOfStock;
            }

            await _bookRepository.UpdateAsync(book);
            return true;
        }

        public async Task<bool> UpdateInventoryStatusAsync(int bookId, int totalCopies, int availableCopies)
        {
            var book = await _bookRepository.GetByIdAsync(bookId);
            if (book == null)
            {
                return false;
            }

            // Business logic: Validate inventory numbers
            if (totalCopies < 0 || availableCopies < 0 || availableCopies > totalCopies)
            {
                return false;
            }

            book.TotalCopies = totalCopies;
            book.AvailableCopies = availableCopies;
            book.Status = availableCopies > 0 ? BookStatus.Available : BookStatus.OutOfStock;

            await _bookRepository.UpdateAsync(book);
            return true;
        }
    }
}
