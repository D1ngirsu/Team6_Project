namespace LibraryManagementSystem.Business.Entities
{
    /// <summary>
    /// Represents a book loan transaction
    /// Feature: FE-03 (Book borrowing, returning, and renewal management)
    /// </summary>
    public class Loan
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public string MemberName { get; set; } = string.Empty;
        public string MemberEmail { get; set; } = string.Empty;
        public DateTime BorrowDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public LoanStatus Status { get; set; }
        public int RenewalCount { get; set; }
        public int MaxRenewals { get; set; } = 2;
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        // Navigation property
        public Book Book { get; set; } = null!;

        public bool IsOverdue()
        {
            return Status == LoanStatus.Active && DateTime.Now > DueDate;
        }

        public bool CanRenew()
        {
            return Status == LoanStatus.Active && 
                   RenewalCount < MaxRenewals && 
                   !IsOverdue();
        }

        public int GetDaysOverdue()
        {
            if (!IsOverdue()) return 0;
            return (DateTime.Now - DueDate).Days;
        }
    }

    public enum LoanStatus
    {
        Active,      // Book is currently borrowed
        Returned,    // Book has been returned
        Overdue,     // Book is past due date
        Lost         // Book is marked as lost
    }
}
