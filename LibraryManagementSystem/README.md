# Library Management System - Layered Architecture Demo

## 🎯 Implemented Features

This project demonstrates **3 key features** from the requirements:

### **FE-02: Book Searching and Browsing** 📖
- Search books by title, author, ISBN, or category
- Browse all books in the catalog
- Filter books by category
- View detailed book information
- Check availability status and number of copies

### **FE-03: Book Borrowing, Returning, and Renewal Management** 📚
- Members can borrow available books
- Return borrowed books
- Request loan extensions/renewals (max 2 renewals)
- View active loans and borrowing history
- Track overdue loans with automatic status updates
- Librarians can approve/cancel loan requests

### **FE-04: Library Resource Management** 🔧
- Librarians can add new books to the catalog
- Update existing book information
- Delete books (with validation for active loans)
- Mark books as lost and update inventory
- Manage inventory status (total/available copies)
- Update book availability based on stock

---

## 🏗️ Layered Architecture

The project follows a **strict layered architecture** as shown in your diagram:

```
LibraryManagementSystem/
│
├── 📱 Presentation Layer (Layer 1)
│   ├── Controllers/          ← Handle HTTP requests
│   │   ├── BooksController.cs        (FE-02, FE-04)
│   │   ├── LoansController.cs        (FE-03)
│   │   └── HomeController.cs
│   └── Views/                ← UI Templates
│       ├── Books/            (Index, Details, Create, Edit)
│       ├── Loans/            (Index, Borrow, Details)
│       └── Shared/           (_Layout, _ViewImports)
│
├── 🔧 Application Layer (Layer 2)
│   └── Services/             ← Business Logic
│       ├── IBookService.cs
│       ├── BookService.cs           (FE-02, FE-04 logic)
│       ├── ILoanService.cs
│       └── LoanService.cs           (FE-03 logic)
│
├── 💼 Business Layer (Layer 3)
│   └── Entities/             ← Domain Models
│       ├── Book.cs           (Book entity with business rules)
│       └── Loan.cs           (Loan entity with validation)
│
├── 💾 Data Layer (Layer 4)
│   └── Repositories/         ← Data Access
│       ├── IBookRepository.cs
│       ├── BookRepository.cs
│       ├── ILoanRepository.cs
│       └── LoanRepository.cs
│
└── 🗄️ Database Layer (Layer 5)
    └── LibraryDbContext.cs   ← EF Core DbContext + Seed Data
```

### **Layer Communication Rules:**
- ✅ Presentation → Application → Business → Data → Database
- ❌ No layer skipping (e.g., Presentation cannot directly access Data)
- ❌ No reverse dependencies (e.g., Business cannot call Application)

---

## 🚀 How to Run

### **Prerequisites:**
- .NET 8.0 SDK
- SQL Server LocalDB (comes with Visual Studio)
- Visual Studio 2022 or VS Code

### **Step 1: Restore Dependencies**
```powershell
cd LibraryManagementSystem
dotnet restore
```

### **Step 2: Create Database**
```powershell
# Add Entity Framework Tools (if not installed)
dotnet tool install --global dotnet-ef

# Create migration
dotnet ef migrations add InitialCreate

# Update database
dotnet ef database update
```

### **Step 3: Run the Application**
```powershell
dotnet run
```

The application will start at `https://localhost:5001` or `http://localhost:5000`

---

## 📊 Database Schema

### **Books Table**
| Column | Type | Description |
|--------|------|-------------|
| Id | int | Primary Key |
| ISBN | string(50) | Book ISBN |
| Title | string(200) | Book title |
| Author | string(200) | Author name |
| Publisher | string(200) | Publisher name |
| PublicationYear | int | Year published |
| Category | string(100) | Book category |
| Description | string(1000) | Book description |
| TotalCopies | int | Total copies owned |
| AvailableCopies | int | Currently available |
| Status | enum | Available/OutOfStock/Discontinued |

### **Loans Table**
| Column | Type | Description |
|--------|------|-------------|
| Id | int | Primary Key |
| BookId | int | Foreign Key to Books |
| MemberName | string(200) | Borrower name |
| MemberEmail | string(200) | Borrower email |
| BorrowDate | DateTime | When borrowed |
| DueDate | DateTime | Return deadline |
| ReturnDate | DateTime? | Actual return date |
| Status | enum | Active/Returned/Overdue/Lost |
| RenewalCount | int | Number of renewals |
| MaxRenewals | int | Max renewals allowed (2) |

---

## 🎨 User Interface

### **Home Page**
- Overview of all 3 implemented features
- Architecture diagram visualization
- Quick navigation to main features

### **Books Catalog (FE-02)**
- Card-based book display
- Search bar with real-time filtering
- Category dropdown filter
- Availability badges (Available/Out of Stock)
- "Borrow" button for available books

### **Book Details (FE-02, FE-04)**
- Complete book information
- Loan history
- Librarian action buttons:
  - Edit book
  - Delete book
  - Mark as lost
  - Update inventory

### **Active Loans (FE-03)**
- Table view of all active loans
- Overdue highlighting (red background)
- Action buttons for each loan:
  - Return book
  - Renew loan (if eligible)
- Link to overdue loans view
- Link to member history lookup

### **Borrow Book (FE-03)**
- Book information display
- Member information form (name + email)
- Loan terms information
- Confirm/Cancel actions

---

## 🧪 Testing the Features

### **Testing FE-02 (Book Browsing)**
1. Go to `/Books`
2. Use search box to find books
3. Filter by category
4. Click on any book to see details

### **Testing FE-03 (Borrowing)**
1. Find an available book
2. Click "Borrow" button
3. Enter member details
4. Confirm borrowing
5. View loan in `/Loans`
6. Try returning or renewing

### **Testing FE-04 (Management)**
1. Click "Add New Book"
2. Fill in book details
3. Save and verify in catalog
4. Edit existing book
5. Try marking a book as lost
6. Update inventory numbers

---

## 📦 Seed Data

The database comes with 5 sample books:
1. **The Stand** by Stephen King (Fiction) - 5 copies
2. **1984** by George Orwell (Fiction) - 3 copies
3. **C# in Depth** by Jon Skeet (Technology) - 4 copies
4. **Clean Code** by Robert C. Martin (Technology) - 6 copies
5. **To Kill a Mockingbird** by Harper Lee (Fiction) - 4 copies

---

## 🔍 Key Business Rules Implemented

### **Book Management:**
- Available copies cannot exceed total copies
- Status auto-updates based on availability
- Books with active loans cannot be deleted
- Lost books decrease both total and available counts

### **Loan Management:**
- Default loan period: 14 days
- Maximum renewals: 2 times
- Cannot renew overdue loans
- Returning updates book availability automatically
- Overdue status updates automatically

---

## 🎓 Learning Points

This demo showcases:
- ✅ **Separation of Concerns**: Each layer has a single responsibility
- ✅ **Dependency Injection**: Services and repositories injected via DI
- ✅ **Repository Pattern**: Data access abstraction
- ✅ **Service Pattern**: Business logic encapsulation
- ✅ **Entity Framework Core**: ORM with code-first approach
- ✅ **ASP.NET Core MVC**: Model-View-Controller pattern
- ✅ **SOLID Principles**: Especially Single Responsibility and Dependency Inversion

---

## 📝 Notes

- This is a **demo project** for educational purposes
- Authentication/Authorization not implemented (out of scope for FE-01)
- Email notifications not implemented (out of scope for FE-06)
- System administration not implemented (out of scope for FE-07)
- Focused on demonstrating **layered architecture** with 3 core features

---

## 👥 Project Structure by Feature

| Feature | Entities | Repositories | Services | Controllers | Views |
|---------|----------|--------------|----------|-------------|-------|
| FE-02 | Book | BookRepository | BookService | BooksController | Books/* |
| FE-03 | Loan | LoanRepository | LoanService | LoansController | Loans/* |
| FE-04 | Book | BookRepository | BookService | BooksController | Books/Create, Edit, Delete |

---

**Created:** March 2026  
**Architecture:** Layered (5 layers)  
**Framework:** ASP.NET Core 8.0 MVC  
**Database:** SQL Server LocalDB  
**ORM:** Entity Framework Core 8.0
