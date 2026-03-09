# 📋 Feature Documentation

## Overview
This document details the 3 implemented features from the Library Management System requirements.

---

## 🎯 Feature FE-02: Book Searching and Browsing

### Purpose
Enable users to search for books and view detailed book information, including availability and basic descriptions.

### User Stories
- As a user, I want to browse all books in the library catalog
- As a user, I want to search for books by title, author, ISBN, or category
- As a user, I want to filter books by category
- As a user, I want to view detailed information about a specific book
- As a user, I want to see if a book is available for borrowing

### Technical Implementation

#### **Entities (Business Layer)**
```csharp
public class Book
{
    public int Id { get; set; }
    public string ISBN { get; set; }
    public string Title { get; set; }
    public string Author { get; set; }
    public string Publisher { get; set; }
    public int PublicationYear { get; set; }
    public string Category { get; set; }
    public string Description { get; set; }
    public int TotalCopies { get; set; }
    public int AvailableCopies { get; set; }
    public BookStatus Status { get; set; }
    
    public bool IsAvailable() => AvailableCopies > 0 && Status == BookStatus.Available;
}
```

#### **Repository Methods (Data Layer)**
- `GetAllAsync()` - Retrieve all books
- `GetByIdAsync(id)` - Get specific book details
- `SearchAsync(searchTerm)` - Search across title, author, ISBN, category
- `GetByCategoryAsync(category)` - Filter by category

#### **Service Methods (Application Layer)**
- `GetAllBooksAsync()` - Business logic for listing books
- `GetBookDetailsAsync(id)` - Get book with full information
- `SearchBooksAsync(searchTerm)` - Handle search requests
- `GetBooksByCategoryAsync(category)` - Category filtering
- `GetAllCategoriesAsync()` - Get unique categories for dropdown

#### **Controller Actions (Presentation Layer)**
- `GET /Books` - Display book catalog
- `GET /Books?searchTerm=...` - Search results
- `GET /Books?category=...` - Filtered results
- `GET /Books/Details/5` - Book detail page

### User Interface
- **Books Catalog Page:** Card-based layout showing all books
- **Search Box:** Real-time search across multiple fields
- **Category Filter:** Dropdown with all available categories
- **Availability Badges:** Color-coded status indicators
- **Book Detail Page:** Complete information display

### Business Rules
1. Search is case-insensitive and searches across:
   - Book title
   - Author name
   - ISBN number
   - Category name
2. Availability shown as: `Available (X/Y copies)` or status badge
3. Books sorted alphabetically by title
4. Categories are dynamically generated from existing books

---

## 📚 Feature FE-03: Book Borrowing, Returning, and Renewal Management

### Purpose
Allow Members to borrow books, return them, and request loan extensions, with Librarians handling approval and processing.

### User Stories
- As a Member, I want to borrow an available book
- As a Member, I want to return a borrowed book
- As a Member, I want to renew my loan before the due date
- As a Member, I want to view my borrowing history
- As a Librarian, I want to see all active loans
- As a Librarian, I want to identify overdue loans
- As a Librarian, I want to process loan returns and approvals

### Technical Implementation

#### **Entities (Business Layer)**
```csharp
public class Loan
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public string MemberName { get; set; }
    public string MemberEmail { get; set; }
    public DateTime BorrowDate { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime? ReturnDate { get; set; }
    public LoanStatus Status { get; set; }
    public int RenewalCount { get; set; }
    public int MaxRenewals { get; set; } = 2;
    
    public bool IsOverdue() => Status == LoanStatus.Active && DateTime.Now > DueDate;
    public bool CanRenew() => Status == LoanStatus.Active && RenewalCount < MaxRenewals && !IsOverdue();
    public int GetDaysOverdue() => IsOverdue() ? (DateTime.Now - DueDate).Days : 0;
}
```

#### **Repository Methods (Data Layer)**
- `GetAllAsync()` - All loans with book details
- `GetByIdAsync(id)` - Specific loan details
- `GetActiveLoansAsync()` - Currently borrowed books
- `GetOverdueLoansAsync()` - Past due date loans
- `GetLoansByMemberEmailAsync(email)` - Member history
- `GetLoansByBookIdAsync(bookId)` - Book loan history

#### **Service Methods (Application Layer)**
- `BorrowBookAsync(bookId, memberName, memberEmail)` - Create new loan
- `ReturnBookAsync(loanId)` - Process book return
- `RenewLoanAsync(loanId)` - Extend due date
- `GetActiveLoansAsync()` - List active loans
- `GetOverdueLoansAsync()` - List overdue loans
- `GetMemberLoanHistoryAsync(email)` - Member's borrowing history
- `ProcessLoanApprovalAsync(loanId, approved, notes)` - Librarian approval

#### **Controller Actions (Presentation Layer)**
- `GET /Loans` - Active loans list
- `GET /Loans/Overdue` - Overdue loans list
- `GET /Loans/Details/5` - Loan details
- `GET /Loans/Borrow/5` - Borrow form for book
- `POST /Loans/Borrow` - Process borrowing
- `POST /Loans/Return/5` - Process return
- `POST /Loans/Renew/5` - Process renewal
- `GET /Loans/MemberHistory?email=...` - Member history
- `POST /Loans/ProcessApproval/5` - Approve/reject loan

### User Interface
- **Active Loans Page:** Table view of all current loans
- **Overdue Loans Page:** Highlighted overdue items
- **Borrow Form:** Book info + member details
- **Loan Details:** Complete loan information and actions
- **Member History:** Search by email to see past loans

### Business Rules
1. **Borrowing:**
   - Can only borrow books with `AvailableCopies > 0`
   - Default loan period: 14 days
   - System automatically updates book availability
   - Requires member name and email

2. **Returning:**
   - Only active loans can be returned
   - System records return date
   - Status changes to "Returned" or "Overdue"
   - Book availability automatically increased

3. **Renewal:**
   - Maximum 2 renewals per loan
   - Cannot renew overdue loans
   - Cannot renew loans that already reached max renewals
   - Each renewal extends due date by 14 days
   - Renewal count increments

4. **Overdue Detection:**
   - Automatic status check when viewing loans
   - Calculates days overdue
   - Visual highlighting in UI (red background)

5. **Inventory Updates:**
   - Borrowing: `AvailableCopies--`, status → OutOfStock if 0
   - Returning: `AvailableCopies++`, status → Available if > 0

---

## 🔧 Feature FE-04: Library Resource Management

### Purpose
Allow Librarians to add, update, delete, and manage books, as well as confirm lost books and manage inventory status.

### User Stories
- As a Librarian, I want to add new books to the catalog
- As a Librarian, I want to update book information
- As a Librarian, I want to delete books that are no longer in circulation
- As a Librarian, I want to mark books as lost
- As a Librarian, I want to update inventory counts (total/available copies)
- As a Librarian, I want to prevent deletion of books with active loans

### Technical Implementation

#### **Service Methods (Application Layer)**
```csharp
// Adding Books
Task<Book> AddBookAsync(Book book)
- Initialize Status = Available
- Set AvailableCopies = TotalCopies
- Set CreatedAt and UpdatedAt timestamps

// Updating Books
Task<bool> UpdateBookAsync(Book book)
- Validate AvailableCopies <= TotalCopies
- Auto-update status based on availability
- Update timestamp

// Deleting Books
Task<bool> DeleteBookAsync(int id)
- Check for active loans
- Prevent deletion if active loans exist
- Remove from database if safe

// Mark as Lost
Task<bool> MarkBookAsLostAsync(int bookId)
- Decrease AvailableCopies by 1
- Decrease TotalCopies by 1
- Update status if now OutOfStock

// Update Inventory
Task<bool> UpdateInventoryStatusAsync(int bookId, int total, int available)
- Validate: available <= total
- Validate: both >= 0
- Update counts
- Auto-adjust status
```

#### **Controller Actions (Presentation Layer)**
- `GET /Books/Create` - Add book form
- `POST /Books/Create` - Save new book
- `GET /Books/Edit/5` - Edit book form
- `POST /Books/Edit/5` - Update book
- `GET /Books/Delete/5` - Confirm deletion
- `POST /Books/Delete/5` - Delete book
- `POST /Books/MarkAsLost/5` - Mark as lost
- `POST /Books/UpdateInventory/5` - Update counts

### User Interface
- **Add Book Form:** All fields for new book entry
- **Edit Book Form:** Pre-filled form with existing data
- **Delete Confirmation:** Warning page before deletion
- **Inventory Modal:** Quick update dialog for copies
- **Mark as Lost Button:** One-click lost book processing
- **Success/Error Messages:** TempData notifications

### Business Rules
1. **Adding Books:**
   - All fields required except Notes
   - `AvailableCopies` initialized to `TotalCopies`
   - `Status` automatically set to `Available`
   - Timestamps auto-generated

2. **Updating Books:**
   - Cannot set `AvailableCopies > TotalCopies`
   - Status auto-updates:
     - `Available` if `AvailableCopies > 0`
     - `OutOfStock` if `AvailableCopies == 0`
   - `UpdatedAt` timestamp refreshed

3. **Deleting Books:**
   - **Cannot delete** if book has active loans
   - Soft validation before delete
   - Permanent deletion from database

4. **Marking as Lost:**
   - Decreases `AvailableCopies` by 1
   - Decreases `TotalCopies` by 1
   - Updates status if necessary
   - Cannot mark if already 0 copies

5. **Inventory Updates:**
   - Must provide valid numbers
   - `Available` cannot exceed `Total`
   - Both must be >= 0
   - Status adjusts automatically

### Validation Rules
```csharp
Book Validation:
- ISBN: Required, MaxLength(50)
- Title: Required, MaxLength(200)
- Author: Required, MaxLength(200)
- Publisher: Required, MaxLength(200)
- PublicationYear: Required, Integer
- Category: Required, MaxLength(100)
- Description: MaxLength(1000)
- TotalCopies: Required, >= 0
- AvailableCopies: Required, >= 0, <= TotalCopies
```

---

## 🔄 Feature Interaction Flow

### Scenario: Complete Book Lifecycle

```
1. Librarian adds book (FE-04)
   └─> Book created with Status=Available, AvailableCopies=TotalCopies

2. Member searches for book (FE-02)
   └─> Finds book in catalog, sees availability

3. Member borrows book (FE-03)
   └─> Loan created, Book.AvailableCopies decremented
   └─> Status may change to OutOfStock if last copy

4. Member renews loan (FE-03)
   └─> DueDate extended, RenewalCount incremented

5. Member returns book (FE-03)
   └─> Loan status=Returned, Book.AvailableCopies incremented
   └─> Status changes back to Available

6. Librarian updates inventory (FE-04)
   └─> TotalCopies and AvailableCopies adjusted
   └─> Status auto-updated

7. Book is lost (FE-04)
   └─> Both counts decremented
   └─> Status updated if needed

8. Librarian deletes book (FE-04)
   └─> Only if no active loans
   └─> Permanently removed from system
```

---

## 📊 Data Flow Through Layers

### Example: Borrowing a Book

```
User Action: Click "Borrow" button
    ↓
[PRESENTATION LAYER]
LoansController.Borrow(bookId, memberName, memberEmail)
    ↓
[APPLICATION LAYER]
LoanService.BorrowBookAsync()
    ├─> Check book availability (Business Layer)
    ├─> Create Loan entity (Business Layer)
    ├─> Update book availability (Business Layer)
    ↓
[DATA LAYER]
    ├─> BookRepository.GetByIdAsync()
    ├─> BookRepository.UpdateAsync()
    ├─> LoanRepository.AddAsync()
    ↓
[DATABASE LAYER]
LibraryDbContext
    ├─> Books table query
    ├─> Books table update
    ├─> Loans table insert
    ↓
[RETURN PATH]
Database → Repository → Service → Controller → View
    ↓
Success message displayed to user
```

---

## 🎯 Key Achievements

### Separation of Concerns ✅
- Each layer has distinct responsibility
- No layer skipping in data flow
- Clean interfaces between layers

### Business Logic Encapsulation ✅
- All business rules in Service layer
- Entities contain domain logic
- Controllers only handle HTTP concerns

### Data Access Abstraction ✅
- Repository pattern hides EF Core details
- Services work with interfaces
- Easy to swap data source

### User Experience ✅
- Intuitive navigation
- Clear feedback messages
- Responsive design
- Helpful validation messages

---

## 📈 Future Enhancements

### Potential Additions:
1. **Authentication & Authorization** (FE-01)
   - User login/registration
   - Role-based access control
   - Protected Librarian actions

2. **Email Notifications** (FE-06)
   - Borrow confirmation emails
   - Due date reminders
   - Overdue notifications

3. **Advanced Search**
   - Date range filters
   - Availability filters
   - Publisher filters
   - Multiple criteria search

4. **Reports & Analytics**
   - Most borrowed books
   - Member statistics
   - Inventory reports
   - Overdue analysis

5. **Book Reservations**
   - Reserve unavailable books
   - Queue management
   - Automatic notifications

---

**Document Version:** 1.0  
**Last Updated:** March 9, 2026  
**Features Implemented:** FE-02, FE-03, FE-04
