# 🏗️ Architecture Overview

## Layered Architecture Diagram

```
╔═══════════════════════════════════════════════════════════════════════════╗
║                         PRESENTATION LAYER (Layer 1)                       ║
║                           Controllers + Views (MVC)                        ║
╠═══════════════════════════════════════════════════════════════════════════╣
║                                                                            ║
║  📂 Presentation/Controllers/                                              ║
║     ├── BooksController.cs        ► FE-02: Browse/Search Books            ║
║     │                              ► FE-04: Manage Books (CRUD)           ║
║     ├── LoansController.cs        ► FE-03: Borrow/Return/Renew            ║
║     └── HomeController.cs         ► Landing page                          ║
║                                                                            ║
║  📂 Presentation/Views/                                                    ║
║     ├── Books/                    ► Index, Details, Create, Edit, Delete  ║
║     ├── Loans/                    ► Index, Borrow, Details, Overdue       ║
║     ├── Home/                     ► Index (Home page)                     ║
║     └── Shared/                   ► _Layout, _ViewImports                 ║
║                                                                            ║
║  Responsibilities:                                                         ║
║  • Handle HTTP requests/responses                                         ║
║  • Validate user input                                                    ║
║  • Render views with data                                                 ║
║  • Manage UI state                                                        ║
║                                                                            ║
╚═══════════════════════════════════════════════════════════════════════════╝
                                     ▼ calls
╔═══════════════════════════════════════════════════════════════════════════╗
║                        APPLICATION LAYER (Layer 2)                         ║
║                          Services (Business Logic)                         ║
╠═══════════════════════════════════════════════════════════════════════════╣
║                                                                            ║
║  📂 Application/Services/                                                  ║
║     ├── IBookService.cs           ► Interface                             ║
║     ├── BookService.cs            ► FE-02: Search/Browse logic            ║
║     │                              ► FE-04: Management logic              ║
║     ├── ILoanService.cs           ► Interface                             ║
║     └── LoanService.cs            ► FE-03: Borrow/Return logic            ║
║                                                                            ║
║  Key Methods:                                                              ║
║  • BookService:                                                            ║
║    - SearchBooksAsync()           ► Smart search across fields            ║
║    - AddBookAsync()               ► Initialize book properly              ║
║    - UpdateBookAsync()            ► Maintain inventory integrity          ║
║    - MarkBookAsLostAsync()        ► Update counts correctly               ║
║                                                                            ║
║  • LoanService:                                                            ║
║    - BorrowBookAsync()            ► Check availability, create loan       ║
║    - ReturnBookAsync()            ► Update status, restore availability   ║
║    - RenewLoanAsync()             ► Validate renewal eligibility          ║
║    - ProcessLoanApprovalAsync()   ► Librarian approval workflow           ║
║                                                                            ║
║  Responsibilities:                                                         ║
║  • Implement business rules                                               ║
║  • Orchestrate data operations                                            ║
║  • Validate business constraints                                          ║
║  • Transaction management                                                 ║
║                                                                            ║
╚═══════════════════════════════════════════════════════════════════════════╝
                                     ▼ uses
╔═══════════════════════════════════════════════════════════════════════════╗
║                          BUSINESS LAYER (Layer 3)                          ║
║                          Entities (Domain Models)                          ║
╠═══════════════════════════════════════════════════════════════════════════╣
║                                                                            ║
║  📂 Business/Entities/                                                     ║
║     ├── Book.cs                   ► Core book entity                      ║
║     │   ├── Properties: Id, ISBN, Title, Author, Publisher, Year...       ║
║     │   ├── Status: Available, OutOfStock, Discontinued                   ║
║     │   └── Methods: IsAvailable()                                        ║
║     │                                                                      ║
║     └── Loan.cs                   ► Core loan entity                      ║
║         ├── Properties: Id, BookId, MemberName, BorrowDate, DueDate...    ║
║         ├── Status: Active, Returned, Overdue, Lost                       ║
║         └── Methods:                                                       ║
║             - IsOverdue()         ► Check if past due date                ║
║             - CanRenew()          ► Validate renewal eligibility          ║
║             - GetDaysOverdue()    ► Calculate overdue duration            ║
║                                                                            ║
║  Responsibilities:                                                         ║
║  • Define domain models                                                   ║
║  • Contain domain logic                                                   ║
║  • Enforce business rules at entity level                                 ║
║  • Provide validation methods                                             ║
║                                                                            ║
╚═══════════════════════════════════════════════════════════════════════════╝
                                     ▼ calls
╔═══════════════════════════════════════════════════════════════════════════╗
║                           DATA LAYER (Layer 4)                             ║
║                       Repositories (Data Access)                           ║
╠═══════════════════════════════════════════════════════════════════════════╣
║                                                                            ║
║  📂 Data/Repositories/                                                     ║
║     ├── IBookRepository.cs        ► Interface                             ║
║     ├── BookRepository.cs         ► Book data access                      ║
║     ├── ILoanRepository.cs        ► Interface                             ║
║     └── LoanRepository.cs         ► Loan data access                      ║
║                                                                            ║
║  CRUD Operations:                                                          ║
║  • BookRepository:                                                         ║
║    - GetAllAsync()                ► Retrieve all books                    ║
║    - GetByIdAsync(id)             ► Get single book                       ║
║    - SearchAsync(term)            ► Search across fields                  ║
║    - GetByCategoryAsync()         ► Filter by category                    ║
║    - AddAsync(book)               ► Insert new book                       ║
║    - UpdateAsync(book)            ► Update existing book                  ║
║    - DeleteAsync(id)              ► Remove book                           ║
║                                                                            ║
║  • LoanRepository:                                                         ║
║    - GetActiveLoansAsync()        ► Current loans                         ║
║    - GetOverdueLoansAsync()       ► Past due loans                        ║
║    - GetLoansByMemberEmailAsync() ► Member history                        ║
║    - GetLoansByBookIdAsync()      ► Book loan history                     ║
║    - AddAsync(loan)               ► Create loan record                    ║
║    - UpdateAsync(loan)            ► Update loan status                    ║
║                                                                            ║
║  Responsibilities:                                                         ║
║  • Abstract data access                                                   ║
║  • Execute database queries                                               ║
║  • Map database results to entities                                       ║
║  • NO business logic                                                      ║
║                                                                            ║
╚═══════════════════════════════════════════════════════════════════════════╝
                                     ▼ uses
╔═══════════════════════════════════════════════════════════════════════════╗
║                         DATABASE LAYER (Layer 5)                           ║
║                    Entity Framework Core + SQL Server                      ║
╠═══════════════════════════════════════════════════════════════════════════╣
║                                                                            ║
║  📂 Database/                                                              ║
║     └── LibraryDbContext.cs       ► EF Core DbContext                     ║
║                                                                            ║
║  Configuration:                                                            ║
║  • DbSet<Book> Books              ► Books table mapping                   ║
║  • DbSet<Loan> Loans              ► Loans table mapping                   ║
║  • OnModelCreating()              ► Entity configurations                 ║
║    - Table schemas                                                         ║
║    - Relationships (Book ←→ Loans)                                        ║
║    - Indexes (ISBN, Title, Email...)                                      ║
║    - Constraints                                                           ║
║                                                                            ║
║  Seed Data:                                                                ║
║  • 5 initial books                                                        ║
║    1. The Stand (Fiction)                                                 ║
║    2. 1984 (Fiction)                                                      ║
║    3. C# in Depth (Technology)                                            ║
║    4. Clean Code (Technology)                                             ║
║    5. To Kill a Mockingbird (Fiction)                                     ║
║                                                                            ║
║  Database: SQL Server LocalDB                                             ║
║  Connection String: appsettings.json                                      ║
║                                                                            ║
║  Responsibilities:                                                         ║
║  • Define database schema                                                 ║
║  • Configure entity mappings                                              ║
║  • Manage migrations                                                      ║
║  • Seed initial data                                                      ║
║                                                                            ║
╚═══════════════════════════════════════════════════════════════════════════╝
```

---

## Dependency Injection Flow

```
Program.cs (Startup Configuration)
│
├─ Register DbContext
│  └─ services.AddDbContext<LibraryDbContext>(...)
│
├─ Register Repositories (Data Layer)
│  ├─ services.AddScoped<IBookRepository, BookRepository>()
│  └─ services.AddScoped<ILoanRepository, LoanRepository>()
│
└─ Register Services (Application Layer)
   ├─ services.AddScoped<IBookService, BookService>()
   └─ services.AddScoped<ILoanService, LoanService>()

Controllers automatically receive dependencies via constructor injection:

BooksController(IBookService bookService) ⟵ BookService injected
    └─ BookService(IBookRepository bookRepository) ⟵ BookRepository injected
        └─ BookRepository(LibraryDbContext context) ⟵ DbContext injected
```

---

## Request Flow Example: Search Books

```
1. USER ACTION
   Browser: GET /Books?searchTerm=Clean+Code
                           │
                           ▼
2. PRESENTATION LAYER
   BooksController.Index(searchTerm = "Clean Code")
   │
   ├─ Validate input
   └─ Call: _bookService.SearchBooksAsync("Clean Code")
                           │
                           ▼
3. APPLICATION LAYER
   BookService.SearchBooksAsync("Clean Code")
   │
   ├─ Business logic: Handle empty search
   └─ Call: _bookRepository.SearchAsync("Clean Code")
                           │
                           ▼
4. DATA LAYER
   BookRepository.SearchAsync("Clean Code")
   │
   ├─ Build LINQ query
   └─ Execute: _context.Books.Where(...).ToListAsync()
                           │
                           ▼
5. DATABASE LAYER
   LibraryDbContext
   │
   ├─ Translate LINQ to SQL
   ├─ Query: SELECT * FROM Books WHERE Title LIKE '%Clean Code%' ...
   └─ Return: List<Book>
                           │
                           ▼
6. RETURN PATH
   Database results → Repository → Service → Controller
                           │
                           ▼
7. VIEW RENDERING
   BooksController: return View(books)
   │
   └─ Razor engine renders Books/Index.cshtml
                           │
                           ▼
8. USER SEES
   HTML page with search results displayed
```

---

## Cross-Layer Data Flow: Borrow a Book

```
┌────────────────────────────────────────────────────────────────────┐
│ USER CLICKS: "Borrow" button for book ID 3                         │
└────────────────────────────────────────────────────────────────────┘
                                ↓
┌────────────────────────────────────────────────────────────────────┐
│ PRESENTATION: LoansController.Borrow()                             │
│ • GET /Loans/Borrow/3                                              │
│ • Fetch book details                                               │
│ • Display borrow form                                              │
└────────────────────────────────────────────────────────────────────┘
                                ↓
┌────────────────────────────────────────────────────────────────────┐
│ USER SUBMITS: Form with name="John Doe", email="john@example.com" │
└────────────────────────────────────────────────────────────────────┘
                                ↓
┌────────────────────────────────────────────────────────────────────┐
│ PRESENTATION: LoansController.Borrow(bookId, name, email)         │
│ • POST /Loans/Borrow                                               │
│ • Validate anti-forgery token                                      │
│ • Call service layer                                               │
└────────────────────────────────────────────────────────────────────┘
                                ↓
┌────────────────────────────────────────────────────────────────────┐
│ APPLICATION: LoanService.BorrowBookAsync(3, "John Doe",           │
│                                           "john@example.com")      │
│ Step 1: Get book from repository                                   │
│ Step 2: Check book.IsAvailable() [Business Layer]                 │
│ Step 3: Create new Loan entity [Business Layer]                   │
│ Step 4: Update book.AvailableCopies--                             │
│ Step 5: Save via repositories                                      │
└────────────────────────────────────────────────────────────────────┘
                                ↓
┌────────────────────────────────────────────────────────────────────┐
│ DATA LAYER:                                                         │
│ • BookRepository.GetByIdAsync(3)      ► Query Books table          │
│ • BookRepository.UpdateAsync(book)    ► Update Books table         │
│ • LoanRepository.AddAsync(loan)       ► Insert into Loans table    │
└────────────────────────────────────────────────────────────────────┘
                                ↓
┌────────────────────────────────────────────────────────────────────┐
│ DATABASE:                                                           │
│ • SELECT * FROM Books WHERE Id = 3                                 │
│ • UPDATE Books SET AvailableCopies = 3 WHERE Id = 3               │
│ • INSERT INTO Loans (BookId, MemberName, ...) VALUES (...)         │
└────────────────────────────────────────────────────────────────────┘
                                ↓
┌────────────────────────────────────────────────────────────────────┐
│ RETURN PATH: Loan object created and returned up the stack        │
│ Database → Repository → Service → Controller                       │
└────────────────────────────────────────────────────────────────────┘
                                ↓
┌────────────────────────────────────────────────────────────────────┐
│ PRESENTATION: RedirectToAction("Details", new { id = loan.Id })   │
│ • Set TempData success message                                     │
│ • Redirect to loan details page                                    │
└────────────────────────────────────────────────────────────────────┘
                                ↓
┌────────────────────────────────────────────────────────────────────┐
│ USER SEES: "Book borrowed successfully! Due date: March 23, 2026" │
└────────────────────────────────────────────────────────────────────┘
```

---

## Key Architectural Principles

### ✅ Separation of Concerns
- Each layer has ONE responsibility
- No mixing of concerns (e.g., no SQL in controllers)
- Clear boundaries between layers

### ✅ Dependency Inversion
- High-level modules don't depend on low-level modules
- Both depend on abstractions (interfaces)
- Controllers depend on IBookService, not BookService directly

### ✅ Single Responsibility
- Controllers: HTTP handling only
- Services: Business logic only
- Repositories: Data access only
- Entities: Domain models with validation

### ✅ Interface Segregation
- Small, focused interfaces
- IBookRepository for book data operations
- ILoanRepository for loan data operations
- No "god interfaces"

### ✅ Open/Closed Principle
- Open for extension (new features)
- Closed for modification (existing code)
- Add new features by adding new services, not modifying existing ones

---

## Layer Dependencies

```
┌─────────────────────────────────────────────────────────────┐
│                     Allowed Dependencies                     │
├─────────────────────────────────────────────────────────────┤
│                                                              │
│  Presentation Layer                                          │
│       ↓ can use                                              │
│  Application Layer                                           │
│       ↓ can use                                              │
│  Business Layer                                              │
│       ↑ can use (Data Layer)                                 │
│  Data Layer                                                  │
│       ↓ can use                                              │
│  Database Layer                                              │
│                                                              │
└─────────────────────────────────────────────────────────────┘

❌ FORBIDDEN:
   • Business Layer → Application Layer (no upward calls)
   • Data Layer → Business Layer (should be via interfaces)
   • Presentation Layer → Data Layer (must go through Application)
   • Any layer → Presentation Layer (no reverse dependencies)
```

---

## Technology Stack

```
┌──────────────────────────────────────────────────────────────┐
│                       Technology Layers                       │
├──────────────────────────────────────────────────────────────┤
│                                                               │
│  PRESENTATION                                                 │
│  • ASP.NET Core MVC 8.0       ► Controllers & Razor Views    │
│  • Bootstrap 5                ► CSS Framework                │
│  • jQuery (minimal)           ► Client-side interactions     │
│                                                               │
│  APPLICATION                                                  │
│  • C# 12                      ► Business logic               │
│  • LINQ                       ► Query operations             │
│  • Async/Await                ► Asynchronous programming     │
│                                                               │
│  BUSINESS                                                     │
│  • C# Classes                 ► Entity definitions           │
│  • Enums                      ► Status types                 │
│                                                               │
│  DATA                                                         │
│  • Entity Framework Core 8.0  ► ORM                          │
│  • Repository Pattern         ► Data access abstraction      │
│                                                               │
│  DATABASE                                                     │
│  • SQL Server LocalDB         ► Development database         │
│  • Code-First Migrations      ► Schema management            │
│                                                               │
│  INFRASTRUCTURE                                               │
│  • Dependency Injection       ► Built-in DI container        │
│  • Configuration              ► appsettings.json             │
│  • Logging                    ► ILogger interface            │
│                                                               │
└──────────────────────────────────────────────────────────────┘
```

---

## Project File Structure

```
LibraryManagementSystem/
│
├── 📄 Program.cs                    ► Application entry point
├── 📄 appsettings.json              ► Configuration
├── 📄 LibraryManagementSystem.csproj ► Project file
│
├── 📂 Presentation/
│   ├── 📂 Controllers/              ► MVC Controllers
│   │   ├── BooksController.cs
│   │   ├── LoansController.cs
│   │   └── HomeController.cs
│   │
│   └── 📂 Views/                    ► Razor Views
│       ├── 📂 Books/
│       ├── 📂 Loans/
│       ├── 📂 Home/
│       ├── 📂 Shared/
│       ├── _ViewStart.cshtml
│       └── _ViewImports.cshtml
│
├── 📂 Application/
│   └── 📂 Services/                 ► Business Logic Services
│       ├── IBookService.cs
│       ├── BookService.cs
│       ├── ILoanService.cs
│       └── LoanService.cs
│
├── 📂 Business/
│   └── 📂 Entities/                 ► Domain Models
│       ├── Book.cs
│       └── Loan.cs
│
├── 📂 Data/
│   └── 📂 Repositories/             ► Data Access Layer
│       ├── IBookRepository.cs
│       ├── BookRepository.cs
│       ├── ILoanRepository.cs
│       └── LoanRepository.cs
│
├── 📂 Database/
│   └── LibraryDbContext.cs          ► EF Core Context
│
├── 📂 wwwroot/                      ► Static Files
│   ├── 📂 css/
│   │   └── site.css
│   └── 📂 js/
│       └── site.js
│
└── 📂 Documentation/
    ├── README.md                    ► Overview
    ├── DEMO_GUIDE.md                ► Step-by-step demo
    ├── FEATURES.md                  ► Feature documentation
    └── ARCHITECTURE.md              ► This file
```

---

**Architecture Pattern:** Layered (5-tier)  
**Architectural Style:** N-Tier, Repository Pattern, Service Pattern  
**Design Principles:** SOLID, Separation of Concerns, DRY  
**Created:** March 2026
