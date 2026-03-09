using LibraryManagementSystem.Application.Services;
using LibraryManagementSystem.Business.Entities;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.Presentation.Controllers
{
    /// <summary>
    /// Controller for Book operations
    /// Presentation Layer - Features FE-02 and FE-04
    /// </summary>
    public class BooksController : Controller
    {
        private readonly IBookService _bookService;

        public BooksController(IBookService bookService)
        {
            _bookService = bookService;
        }

        // FE-02: Book searching and browsing
        // GET: Books
        public async Task<IActionResult> Index(string searchTerm, string category)
        {
            IEnumerable<Book> books;

            if (!string.IsNullOrEmpty(searchTerm))
            {
                books = await _bookService.SearchBooksAsync(searchTerm);
                ViewBag.SearchTerm = searchTerm;
            }
            else if (!string.IsNullOrEmpty(category))
            {
                books = await _bookService.GetBooksByCategoryAsync(category);
                ViewBag.Category = category;
            }
            else
            {
                books = await _bookService.GetAllBooksAsync();
            }

            ViewBag.Categories = await _bookService.GetAllCategoriesAsync();
            return View(books);
        }

        // GET: Books/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var book = await _bookService.GetBookDetailsAsync(id);
            if (book == null)
            {
                return NotFound();
            }
            return View(book);
        }

        // FE-04: Library resource management
        // GET: Books/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Books/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Book book)
        {
            if (ModelState.IsValid)
            {
                await _bookService.AddBookAsync(book);
                TempData["Success"] = "Book added successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(book);
        }

        // GET: Books/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var book = await _bookService.GetBookDetailsAsync(id);
            if (book == null)
            {
                return NotFound();
            }
            return View(book);
        }

        // POST: Books/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Book book)
        {
            if (id != book.Id)
            {
                return BadRequest();
            }

            if (ModelState.IsValid)
            {
                var success = await _bookService.UpdateBookAsync(book);
                if (success)
                {
                    TempData["Success"] = "Book updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
                TempData["Error"] = "Failed to update book.";
            }
            return View(book);
        }

        // GET: Books/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var book = await _bookService.GetBookDetailsAsync(id);
            if (book == null)
            {
                return NotFound();
            }
            return View(book);
        }

        // POST: Books/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var success = await _bookService.DeleteBookAsync(id);
            if (success)
            {
                TempData["Success"] = "Book deleted successfully!";
            }
            else
            {
                TempData["Error"] = "Cannot delete book with active loans.";
            }
            return RedirectToAction(nameof(Index));
        }

        // POST: Books/MarkAsLost/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAsLost(int id)
        {
            var success = await _bookService.MarkBookAsLostAsync(id);
            if (success)
            {
                TempData["Success"] = "Book marked as lost and inventory updated.";
            }
            else
            {
                TempData["Error"] = "Failed to mark book as lost.";
            }
            return RedirectToAction(nameof(Details), new { id });
        }

        // POST: Books/UpdateInventory/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateInventory(int id, int totalCopies, int availableCopies)
        {
            var success = await _bookService.UpdateInventoryStatusAsync(id, totalCopies, availableCopies);
            if (success)
            {
                TempData["Success"] = "Inventory updated successfully!";
            }
            else
            {
                TempData["Error"] = "Invalid inventory values.";
            }
            return RedirectToAction(nameof(Details), new { id });
        }
    }
}
