# 🚀 Quick Start Guide - Library Management System

## ⚡ Fast Setup (5 Minutes)

### Step 1: Navigate to Project
```powershell
cd "c:\Users\Admin\Documents\CODIN\ASP.net\Team6_Project\LibraryManagementSystem"
```

### Step 2: Restore NuGet Packages
```powershell
dotnet restore
```

### Step 3: Install EF Core Tools (if needed)
```powershell
dotnet tool install --global dotnet-ef
```

### Step 4: Create Database
```powershell
# Create initial migration
dotnet ef migrations add InitialCreate

# Apply migration to database
dotnet ef database update
```

### Step 5: Run the Application
```powershell
dotnet run
```

### Step 6: Open in Browser
- Navigate to: `https://localhost:5001` or `http://localhost:5000`
- You should see the home page with 3 feature cards

---

## 🎬 Demo Walkthrough

### Scenario 1: Book Browsing (FE-02)
1. Click "Browse Books" on home page
2. **Search Feature:** Type "Clean Code" in search box
3. **Filter Feature:** Select "Technology" from category dropdown
4. Click on any book card to see full details
5. Notice availability status and copy counts

### Scenario 2: Borrowing Process (FE-03)
1. From book catalog, find "1984" by George Orwell
2. Click "Borrow" button (green)
3. Enter:
   - Member Name: `John Doe`
   - Member Email: `john.doe@example.com`
4. Click "Confirm Borrowing"
5. Note the due date (14 days from now)
6. Click "View Loans" in navigation
7. See your active loan in the table

### Scenario 3: Loan Management (FE-03)
1. Go to "Loans" page
2. Find your active loan
3. **Renew:** Click "Renew" button (can renew up to 2 times)
4. Notice due date extends by 14 days
5. **Return:** Click "Return" button
6. Book status changes to "Returned"
7. Check Books page - available copies increased

### Scenario 4: Library Management (FE-04)
1. Click "Manage Books" or go to Books page
2. Click "Add New Book" (blue button)
3. Fill in book details:
   ```
   Title: Domain-Driven Design
   Author: Eric Evans
   ISBN: 978-0-321-12521-7
   Publisher: Addison-Wesley
   Year: 2003
   Category: Technology
   Total Copies: 3
   Description: Tackling Complexity in the Heart of Software
   ```
4. Click "Save Book"
5. Find your new book in the catalog
6. Click "Edit" to modify details
7. Try "Mark as Lost" feature - watch inventory decrease
8. Use "Update Inventory" modal to adjust copies

### Scenario 5: Advanced Features
1. **Search by ISBN:** Search for `978-0-553-21311-7`
2. **View Overdue:** Borrow a book, then manually check overdue view
3. **Member History:** Enter email to see all loans by that member
4. **Delete Book:** Try deleting a book (note: can't delete if has active loans)

---

## 📊 Architecture Demonstration

### 🔍 Trace a Request Flow

**Example: Borrowing a Book**

1. **Presentation Layer** (`LoansController.cs`)
   ```csharp
   [HttpPost]
   public async Task<IActionResult> Borrow(int bookId, string memberName, string memberEmail)
   ```
   - Receives HTTP POST request
   - Validates input
   - Calls Application Layer

2. **Application Layer** (`LoanService.cs`)
   ```csharp
   public async Task<Loan?> BorrowBookAsync(int bookId, string memberName, string memberEmail)
   ```
   - Implements business logic
   - Checks book availability
   - Creates loan entity
   - Calls Data Layer

3. **Business Layer** (`Loan.cs`, `Book.cs`)
   ```csharp
   public bool IsAvailable() { return AvailableCopies > 0 && Status == BookStatus.Available; }
   ```
   - Entities contain business rules
   - Validation logic

4. **Data Layer** (`BookRepository.cs`, `LoanRepository.cs`)
   ```csharp
   public async Task<Book> AddAsync(Book book)
   public async Task UpdateAsync(Book book)
   ```
   - Data access operations
   - No business logic
   - Calls Database Layer

5. **Database Layer** (`LibraryDbContext.cs`)
   ```csharp
   public DbSet<Book> Books { get; set; }
   public DbSet<Loan> Loans { get; set; }
   ```
   - Entity Framework context
   - Database schema configuration
   - Seed data

---

## 🧪 Testing Checklist

### Feature FE-02: Book Searching & Browsing
- [ ] View all books in catalog
- [ ] Search by book title
- [ ] Search by author name
- [ ] Search by ISBN
- [ ] Filter by category
- [ ] View book details page
- [ ] See availability status
- [ ] See copy counts (available/total)

### Feature FE-03: Borrowing & Returns
- [ ] Borrow an available book
- [ ] Cannot borrow unavailable book
- [ ] View active loans list
- [ ] View loan details
- [ ] Return a borrowed book
- [ ] Renew a loan (once)
- [ ] Renew a loan (twice)
- [ ] Cannot renew more than twice
- [ ] View member loan history
- [ ] See overdue status on late returns
- [ ] View overdue loans page

### Feature FE-04: Library Management
- [ ] Add new book to catalog
- [ ] Edit existing book information
- [ ] Delete book (no active loans)
- [ ] Cannot delete book with active loans
- [ ] Mark book as lost
- [ ] Update inventory (total/available copies)
- [ ] Status auto-updates (Available/OutOfStock)
- [ ] Available copies auto-decrease on borrow
- [ ] Available copies auto-increase on return

---

## 🗄️ Database Exploration

### View Database in Visual Studio
1. Open **SQL Server Object Explorer**
2. Expand `(localdb)\MSSQLLocalDB`
3. Find database: `LibraryManagementDB`
4. View tables:
   - `Books` (5 seed records)
   - `Loans` (empty initially)

### Query Examples
```sql
-- View all books
SELECT * FROM Books

-- View available books
SELECT * FROM Books WHERE Status = 0

-- View active loans
SELECT * FROM Loans WHERE Status = 0

-- View overdue loans
SELECT * FROM Loans WHERE Status = 0 AND DueDate < GETDATE()

-- Books borrowed count
SELECT BookId, COUNT(*) as BorrowCount
FROM Loans
GROUP BY BookId
ORDER BY BorrowCount DESC
```

---

## 🎯 Feature Highlights

### **Smart Business Logic**
- ✅ Automatic availability calculation
- ✅ Overdue detection and status updates
- ✅ Renewal eligibility checking
- ✅ Inventory integrity validation
- ✅ Cascade updates (borrow → availability)

### **User-Friendly Interface**
- ✅ Bootstrap 5 responsive design
- ✅ Card-based book display
- ✅ Color-coded status badges
- ✅ Alert notifications for actions
- ✅ Modal dialogs for complex actions
- ✅ Search and filter controls

### **Code Quality**
- ✅ Clean separation of concerns
- ✅ Dependency injection throughout
- ✅ Async/await for all I/O operations
- ✅ Interface-based design
- ✅ Repository pattern
- ✅ Service pattern
- ✅ Proper use of EF Core

---

## 🔧 Troubleshooting

### Issue: "Database does not exist"
**Solution:**
```powershell
dotnet ef database update
```

### Issue: "EF Core tools not found"
**Solution:**
```powershell
dotnet tool install --global dotnet-ef
```

### Issue: "Port already in use"
**Solution:**
Edit `Properties/launchSettings.json` and change port numbers

### Issue: "Cannot connect to LocalDB"
**Solution:**
1. Open SQL Server Object Explorer in Visual Studio
2. Connect to `(localdb)\MSSQLLocalDB`
3. Or install SQL Server Express

### Issue: "Migration already exists"
**Solution:**
```powershell
dotnet ef migrations remove
dotnet ef migrations add InitialCreate
dotnet ef database update
```

---

## 📚 Further Exploration

### Extend the Project
1. **Add Authentication** (FE-01)
   - Implement ASP.NET Identity
   - Add roles: Guest, Member, Librarian, Admin
   - Protect actions based on roles

2. **Add Email Notifications** (FE-06)
   - Integrate SendGrid or Gmail SMTP
   - Send borrow confirmations
   - Send due date reminders
   - Send overdue notifications

3. **Add Reports**
   - Most borrowed books
   - Member borrowing statistics
   - Overdue report by member
   - Inventory status report

4. **Enhance UI**
   - Add book cover images
   - Implement pagination
   - Add sorting options
   - Create dashboard with charts

---

## 📖 Documentation Links

- **ASP.NET Core MVC:** https://docs.microsoft.com/aspnet/core/mvc
- **Entity Framework Core:** https://docs.microsoft.com/ef/core
- **Bootstrap 5:** https://getbootstrap.com/docs/5.3
- **Repository Pattern:** https://martinfowler.com/eaaCatalog/repository.html
- **Layered Architecture:** https://herbertograca.com/2017/08/03/layered-architecture/

---

## ✅ Success Indicators

You've successfully set up the demo if you can:
- ✅ See 5 books on the Books page
- ✅ Search and find "Clean Code"
- ✅ Borrow a book and see it in Loans
- ✅ Return a borrowed book
- ✅ Add a new book as Librarian
- ✅ See all layers working together

---

**Happy Coding! 🎉**

*This demo is designed to showcase clean architecture principles in ASP.NET Core.*
*Feel free to extend and modify for your learning purposes.*
